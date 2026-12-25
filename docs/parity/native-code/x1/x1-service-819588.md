# X1 — Helmet-dependent pose selectors and three armor records

On X1 revision $00, $81:9588 writes player +$16 as $00 or $18 according to helmet bit $01 of $1F99. The paired $81:95AA chooses $66 or $A4. Both reset +$01 in all three $20-byte armor records and write +$10 as $5D or $A5 respectively, regardless of equipment. A separate initializer at $81:9D7E only increments the active bytes for bits $02, $04 and $08. At $AF:A000 + 3 times player +$16, the two standard selectors both point to $AF:A210 and both alternate selectors point to $AF:CF96. Their four corresponding entries at $8D:8000 are distinct. A common sequence does not identify a unique assembly. The draw pass tests +$00 and +$0E before submitting each armor record, then tests player +$0E independently.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F99 | 1 | Equipment bits. Bit 0 chooses the helmet selector. Bits 1, 2 and 3 select armor slots in increasing address order. Higher bits are unused by this three-step loop. | `81:958A`, `81:95AC`, `81:9D82`, `81:9D85`, `81:9D95` |
| Low WRAM | $0000 | 1 | Unsigned working mask in the initializer. The first shift takes place in A and three follow in memory. | `81:9D86`, `81:9D95` |
| Player direct page $0BA8 | +$03 | 1 | Byte offset in the $8E8B dispatch table or a zero/nonzero latch at $81:8F29. Incrementing it by one is specific to the latter path. | `81:8E86`, `81:8E93`, `81:8ED1`, `81:8F29`, `81:8F2D` |
| Player direct page $0BA8 | +$0F | 1 | Flag byte in the conditional transition. Bit 7 permits the alternate family if +$5E bit 2 also passes. Bits 6 and 0 affect the continuation. | `81:8EBF`, `81:8EC1`, `81:8F10`, `81:8F1E`, `81:8F20` |
| Player direct page $0BA8 | +$16 | 1 | Unsigned family selector. Standard values $00/$18 and alternate values $66/$A4 index both packed directories. Distinct from the sequence requested through A. | `81:9593`, `81:95B5`, `81:9D80`, `81:9D8D`, `80:D6EC` |
| Player direct page $0BA8 | +$17 | 1 | Frame selector at draw time. Only bits 0 through 6 index the second long-pointer directory. | `80:D705`, `80:D707`, `80:D70E` |
| Player direct page $0BA8 | +$31 | 2 | Little-endian word $A597 in the reviewed standard entries and $A886 in the alternate entries. Its consumer is outside this note. | `81:8C17`, `81:8EAD`, `81:8EB1`, `81:8EE0`, `81:8EE4`, `81:8F34`, `81:8F38`, `81:8F66`, `81:8FCC` |
| Player direct page $0BA8 | +$5E | 1 | Bit $04 is required together with the sign bit of +$0F for the pose family change at $81:8EDB. | `81:8EC3`, `81:8EC5`, `81:8EC7`, `81:8EF1` |
| Player direct page $0BA8 | +$6F | 1 | Unsigned contribution to the ground dash sequence argument $13 + this byte, separate from the equipment-dependent family. | `81:8922` |
| Armor slots at $0C38, $0C58 and $0C78, stride $20 | +$00 | 1 | Active byte incremented only for a selected mask bit. The draw pass requires a nonzero byte. Neither family switch activates a record. | `81:9D9A`, `80:D681`, `80:D691`, `80:D6A1` |
| Armor slots at $0C38, $0C58 and $0C78, stride $20 | +$01 | 1 | Per-record phase cleared in all three slots by both family switches and only in selected slots by initialization. | `81:95A0`, `81:95A3`, `81:95A6`, `81:95C2`, `81:95C5`, `81:95C8`, `81:9DA0` |
| Armor slots at $0C38, $0C58 and $0C78, stride $20 | +$0A | 1 | Cleared only on the selected initialization branch. Meaning after initialization is unresolved here. | `81:9D9D` |
| Armor slots at $0C38, $0C58 and $0C78, stride $20 | +$0B | 1 | Record ordinal 0, 1 or 2 stored from Y on activation. A skipped record still consumes an ordinal. | `81:9DA3`, `81:9DA4`, `81:9DB5` |
| Armor slots at $0C38, $0C58 and $0C78, stride $20 | +$0E | 1 | Second nonzero gate required for each armor submission after the active-byte test. | `80:D686`, `80:D696`, `80:D6A6` |
| Armor slots at $0C38, $0C58 and $0C78, stride $20 | +$10 | 1 | Family byte $5D or $A5. It is separate from the actor +$16 read by the shared draw lookup. | `81:9597`, `81:959A`, `81:959D`, `81:95B9`, `81:95BC`, `81:95BF`, `81:9DA9` |
| Draw scratch, D = 0 | $001C | 3 | Little-endian directory pointer. A fourth byte written to $1F is outside the long-indirect operand. | `80:D6FC`, `80:D702`, `80:D711`, `80:D716` |
| Draw scratch, D = 0 | $0018 | 3 | Reused after the signed position correction. Overlapping word stores form the selected 24-bit frame pointer. | `80:D6D5`, `80:D713`, `80:D718` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:8256` | `7E 9D` | `81` | `81:9D7E` | `81:8255` | Equipment initialization tail jump. |
| `81:891D` | `88 95` | `81` | `81:9588` | `81:891C` | Ground dash initializes the standard family. |
| `81:8925` | `07 8F 84` | encoded | `84:8F07` | `81:8924` | Dash passes its sequence request to the common selector lookup. |
| `81:8C1C` | `88 95` | `81` | `81:9588` | `81:8C1B` | Standard family before request $2B. |
| `81:8EB4` | `88 95` | `81` | `81:9588` | `81:8EB3` | Standard setup for the two-phase transition. |
| `81:8EDC` | `AA 95` | `81` | `81:95AA` | `81:8EDB` | Switch after both player flags pass. |
| `81:8F30` | `AA 95` | `81` | `81:95AA` | `81:8F2F` | One-time alternate setup. |
| `81:8F6F` | `88 95` | `81` | `81:9588` | `81:8F6E` | Standard selector before sequence $4E. |
| `81:8FD5` | `88 95` | `81` | `81:9588` | `81:8FD4` | Standard selector before sequence $22. |
| `80:D59C` | `81 D6` | `80` | `80:D681` | `80:D59B` | Check armor slots before the player. |
| `80:D59F` | `B2 D6` | `80` | `80:D6B2` | `80:D59E` | Separate fixed player check. |
| `80:D68F` | `BD D6` | `80` | `80:D6BD` | `80:D68E` | Submit $0C38 after the two local gates. |
| `80:D69F` | `BD D6` | `80` | `80:D6BD` | `80:D69E` | Submit $0C58 after the two local gates. |
| `80:D6AF` | `BD D6` | `80` | `80:D6BD` | `80:D6AE` | Submit $0C78 after the two local gates. |
| `80:D6BA` | `BD D6` | `80` | `80:D6BD` | `80:D6B9` | Resolve the player assembly from its own record. |
| `81:8E8B` | `91 8E` | `81` | `81:8E91` | `81:8E88` | Substate zero, first of three little-endian words in bank $81. |
| `81:8E8D` | `BF 8E` | `81` | `81:8EBF` | `81:8E88` | Byte offset $02 tests whether to change families. |
| `81:8E8F` | `28 8F` | `81` | `81:8F28` | `81:8E88` | Byte offset $04 returns immediately. |
| `81:8F53` | `5B 8F` | `81` | `81:8F5B` | `81:8F50` | Offset zero initializes sequence $4E. Other words are outside the review. |
| `81:8FB9` | `BF 8F` | `81` | `81:8FBF` | `81:8FB6` | Offset zero initializes sequence $22. Other words are outside the review. |
| `8D:8000` | `10 82 8D` | encoded | `8D:8210` | `80:D6F8` | Assembly directory for +$16 = $00. The word at $80:D6F8 and the low byte of the read at $80:D6FE form the long pointer. |
| `8D:8048` | `EF 87 8D` | encoded | `8D:87EF` | `80:D6F8` | Assembly directory for +$16 = $18. The word at $80:D6F8 and the low byte of the read at $80:D6FE form the long pointer. |
| `8D:8132` | `47 9C 8D` | encoded | `8D:9C47` | `80:D6F8` | Assembly directory for +$16 = $66. The word at $80:D6F8 and the low byte of the read at $80:D6FE form the long pointer. |
| `8D:81EC` | `CB A8 8D` | encoded | `8D:A8CB` | `80:D6F8` | Assembly directory for +$16 = $A4. The word at $80:D6F8 and the low byte of the read at $80:D6FE form the long pointer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:9588

Standard family. Callers use 8-bit A and X. The two immediate LDX operands and byte-aligned BIT confirm this width.

```asm
; Source    M   X   Instruction       Interpretation
81:9588   8   8   LDX #$00          ; Default to selector $00.
81:958A   8   8   LDA $1F99         ; Read the X1 equipment byte.
81:958D   8   8   BIT #$01
81:958F   8   8   BEQ $81:9593      ; If mask $01 is absent, keep X at zero.
81:9591   8   8   LDX #$18          ; Helmet present selects $18.
81:9593   8   8   STX $16           ; Write the byte to player +$16, absolute $0BBE when D = $0BA8.
81:9595   8   8   LDA #$5D
81:9597   8   8   STA $0C48         ; Write $5D to +$10 in the first armor record at $0C38.
81:959A   8   8   STA $0C68         ; Repeat for the record at $0C58.
81:959D   8   8   STA $0C88         ; Repeat for the record at $0C78.
81:95A0   8   8   STZ $0C39         ; Restart the first record at +$01 = 0.
81:95A3   8   8   STZ $0C59         ; Reset the same byte in the middle record.
81:95A6   8   8   STZ $0C79         ; Reset the final record even if it is inactive.
81:95A9   8   8   RTS               ; Return with A = $5D and X still holding the chosen selector.
```

### 81:95AA

Alternate family. The same byte widths and fixed destinations apply. Only the selector pair and the value for +$10 change.

```asm
; Source    M   X   Instruction       Interpretation
81:95AA   8   8   LDX #$66          ; Start at $66 for the no-helmet case.
81:95AC   8   8   LDA $1F99         ; Test the same X1 equipment byte.
81:95AF   8   8   BIT #$01
81:95B1   8   8   BEQ $81:95B5      ; Leave X unchanged for a clear helmet bit.
81:95B3   8   8   LDX #$A4          ; Helmet present chooses $A4.
81:95B5   8   8   STX $16           ; Store the alternate player selector.
81:95B7   8   8   LDA #$A5
81:95B9   8   8   STA $0C48         ; Write $A5 into record zero at +$10.
81:95BC   8   8   STA $0C68         ; Repeat at stride $20.
81:95BF   8   8   STA $0C88         ; Write +$10 in the last record.
81:95C2   8   8   STZ $0C39         ; Reset the first record phase.
81:95C5   8   8   STZ $0C59         ; Reset the second record phase.
81:95C8   8   8   STZ $0C79         ; Reset the third record phase.
81:95CB   8   8   RTS               ; Return without changing any +$00 active byte.
```

### 81:824F

Player initialization tail. The pose call saves and restores status. The jump enters the armor loop with byte A.

```asm
; Source    M   X   Instruction       Interpretation
81:824F   8   8   LDA #$47
81:8251   8   8   JSL $848F07       ; Issue pose request $47 through the shared sequence routine.
81:8255   8   8   JMP $9D7E         ; Tail jump into the separate equipment initializer.
```

### 81:9D7E

Index setup and conditional activation. A starts at 8 bits. REP widens X and Y before loading the base address and ordinal.

```asm
; Source    M   X   Instruction       Interpretation
81:9D7E   8   8   REP #$10          ; Use word indexes for absolute WRAM record bases.
81:9D80   8  16   STZ $16           ; Start player +$16 at zero.
81:9D82   8  16   LDA $1F99
81:9D85   8  16   LSR A             ; Move bit 0 into carry, leaving equipment bits 1 through 7 in the shifted byte.
81:9D86   8  16   STA $0000         ; Save the remaining mask at absolute $0000, outside the player direct page.
81:9D89   8  16   BCC $81:9D8F      ; Carry clear keeps selector zero.
81:9D8B   8  16   LDA #$18
81:9D8D   8  16   STA $16           ; Set selector $18 for the helmet case.
81:9D8F   8  16   LDX #$0C38        ; Begin with absolute record address $0C38.
81:9D92   8  16   LDY #$0000        ; Number the three records from zero.
81:9D95   8  16   LSR $0000         ; Shift the working byte. Successive carries correspond to original masks $02, $04 and $08.
81:9D98   8  16   BCC $81:9DAC      ; Clear carry skips all writes to the current record, including its active byte.
81:9D9A   8  16   INC $0000,X       ; Increment +$00 modulo 256. This is not a fixed store of one.
81:9D9D   8  16   STZ $000A,X       ; Clear +$0A only in selected records.
81:9DA0   8  16   STZ $0001,X       ; Initialize +$01 to zero in selected records.
81:9DA3   8  16   TYA
81:9DA4   8  16   STA $000B,X       ; Store the zero-based ordinal at +$0B.
81:9DA7   8  16   LDA #$5D
81:9DA9   8  16   STA $0010,X       ; Use the same $5D default at +$10 as $81:9588.
81:9DAC   8  16   REP #$21          ; Clear carry and widen A for pointer arithmetic.
81:9DAE  16  16   TXA
81:9DAF  16  16   ADC #$0020        ; Step by $0020 bytes even on the skipped path.
81:9DB2  16  16   TAX
81:9DB3  16  16   SEP #$20          ; Restore byte A for the next mask shift.
81:9DB5   8  16   INY
81:9DB6   8  16   CPY #$0003        ; Stop after three records. The remaining shifted bits do not create records here.
81:9DB9   8  16   BNE $81:9D95      ; Repeat for another equipment bit while Y differs from three.
81:9DBB   8  16   SEP #$30          ; Return to byte A and indexes.
81:9DBD   8   8   RTS
```

### 81:891C

Ground dash call site in state $14. This short excerpt links the previously reviewed caller to the two independent selector inputs.

```asm
; Source    M   X   Instruction       Interpretation
81:891C   8   8   JSR $9588         ; Select the standard family before constructing a sequence number.
81:891F   8   8   LDA #$13          ; Start the request at $13.
81:8921   8   8   CLC
81:8922   8   8   ADC $6F           ; With carry clear, add player +$6F modulo 256.
81:8924   8   8   JSL $848F07       ; Pass the request in A. The player selector is already at +$16.
```

### 81:8BF1

A second standard-family caller uses a screen-relative X comparison and an explicit word store to +$31. Index width stays at one byte.

```asm
; Source    M   X   Instruction       Interpretation
81:8BF1   8   8   LDA #$04
81:8BF3   8   8   STA $03           ; Select substate $04.
81:8BF5   8   8   REP #$20          ; Widen A for the position and velocity words.
81:8BF7  16   8   LDX #$00
81:8BF9  16   8   LDA $05
81:8BFB  16   8   SEC
81:8BFC  16   8   SBC $1E4D         ; Subtract the camera coordinate from the player integer X word.
81:8BFF  16   8   CMP #$0080
81:8C02  16   8   BPL $81:8C06      ; If the sign after comparison with $0080 is clear, retain X = 0.
81:8C04  16   8   LDX #$40
81:8C06  16   8   STX $69           ; Write $00 or $40 to player +$69.
81:8C08  16   8   LDA #$0178
81:8C0B  16   8   BIT $68           ; The word BIT at +$68 exposes bit 6 of +$69 in V.
81:8C0D  16   8   BVS $81:8C12      ; When V is set keep $0178, otherwise replace it with $FE88.
81:8C0F  16   8   LDA #$FE88
81:8C12  16   8   STA $1A           ; Store a signed horizontal velocity of +376 or -376 in 8.8 units.
81:8C14  16   8   LDA #$A597
81:8C17  16   8   STA $31           ; Write the word $A597 to +$31.
81:8C19  16   8   SEP #$20          ; Restore byte A before the pose helper.
81:8C1B   8   8   JSR $9588         ; Choose $00 or $18 from the equipment byte.
81:8C1E   8   8   LDA #$2B
81:8C20   8   8   JSL $848F07       ; Submit sequence $2B for that selector.
81:8C24   8   8   RTS
```

### 81:8E86

The player substate at +$03 is an unscaled byte offset into a three-word program-bank table.

```asm
; Source    M   X   Instruction       Interpretation
81:8E86   8   8   LDX $03           ; Read the substate with an 8-bit index.
81:8E88   8   8   JMP ($8E8B,X)     ; Offsets $00, $02 and $04 select setup, conditional change and a return respectively.
```

### 81:8E91

First entry into the paired pose transition. The $81:9E85 helper ends with SEP #$30, leaving subsequent stores byte-sized.

```asm
; Source    M   X   Instruction       Interpretation
81:8E91   8   8   LDA #$02
81:8E93   8   8   STA $03           ; Next dispatch uses offset $02.
81:8E95   8   8   LDA #$08
81:8E97   8   8   STA $2F           ; Store $08 at player +$2F.
81:8E99   8   8   LDA $1F7A
81:8E9C   8   8   CMP #$09
81:8E9E   8   8   BNE $81:8EA4      ; Only $1F7A = $09 writes the facing byte here.
81:8EA0   8   8   LDA #$40
81:8EA2   8   8   STA $69           ; Set player +$69 to $40.
81:8EA4   8   8   STZ $5B           ; Clear +$5B and +$58.
81:8EA6   8   8   STZ $58
81:8EA8   8   8   JSR $9E85         ; Call the helper which widens registers internally and returns with both widths short.
81:8EAB   8   8   LDA #$97
81:8EAD   8   8   STA $31           ; Write the low byte of $A597.
81:8EAF   8   8   LDA #$A5
81:8EB1   8   8   STA $32           ; Complete the word at +$31 with high byte $A5.
81:8EB3   8   8   JSR $9588         ; Apply standard selectors and reset all three armor phases.
81:8EB6   8   8   LDA #$44
81:8EB8   8   8   JSL $848F07       ; Request sequence $44.
81:8EBC   8   8   JMP $992A         ; Tail transfer to the motion helper.
```

### 81:8EBF

The next substate changes families only if both player flags pass. No word operations occur in the caller.

```asm
; Source    M   X   Instruction       Interpretation
81:8EBF   8   8   LDA $0F
81:8EC1   8   8   BPL $81:8EED      ; Without +$0F bit 7, continue the current family at $81:8EED.
81:8EC3   8   8   LDA $5E
81:8EC5   8   8   BIT #$04
81:8EC7   8   8   BEQ $81:8EED      ; Without +$5E bit 2, take the same continuation.
81:8EC9   8   8   LDA #$07
81:8ECB   8   8   JSL $8088CD       ; Call a separate command service before the state change.
81:8ECF   8   8   LDA #$04
81:8ED1   8   8   STA $03           ; Advance to offset $04, whose table word leads to RTS.
81:8ED3   8   8   LDA #$02
81:8ED5   8   8   TSB $11           ; Set bit $02 in player +$11.
81:8ED7   8   8   LDA #$80
81:8ED9   8   8   TSB $7E           ; Set bit $80 in player +$7E.
81:8EDB   8   8   JSR $95AA         ; Switch to selectors $66 or $A4 and write $A5 to each armor +$10.
81:8EDE   8   8   LDA #$86
81:8EE0   8   8   STA $31           ; Install low byte $86 at +$31.
81:8EE2   8   8   LDA #$A8
81:8EE4   8   8   STA $32           ; Complete the word $A886.
81:8EE6   8   8   LDA #$00
81:8EE8   8   8   JSL $848F07       ; Request sequence zero under the alternate selector.
81:8EEC   8   8   RTS               ; Return immediately after the family change.
```

### 81:8EED

The deferred transition updates the ongoing pose and movement. The velocity comparison explicitly widens A and restores it before flags are examined.

```asm
; Source    M   X   Instruction       Interpretation
81:8EED   8   8   JSL $848EEA       ; Advance the current sequence without performing either family reset.
81:8EF1   8   8   LDA $5E
81:8EF3   8   8   BIT #$04
81:8EF5   8   8   BEQ $81:8EFD      ; If bit 2 is clear, skip the three local clear operations.
81:8EF7   8   8   STZ $2F           ; Clear +$2F and both bytes of vertical velocity.
81:8EF9   8   8   STZ $1C
81:8EFB   8   8   STZ $1D
81:8EFD   8   8   JSL $828174       ; Call the movement routine before the word comparison.
81:8F01   8   8   REP #$20
81:8F03  16   8   LDA #$FA80
81:8F06  16   8   CMP $1C           ; Compare $FA80 with the current vertical velocity word.
81:8F08  16   8   BMI $81:8F0C      ; Skip replacement when the comparison result has its sign bit set.
81:8F0A  16   8   STA $1C           ; Otherwise write $FA80 to +$1C.
81:8F0C  16   8   SEP #$20
81:8F0E   8   8   LDA #$02
81:8F10   8   8   BIT $0F
81:8F12   8   8   BVC $81:8F16      ; When +$0F bit 6 is clear, retain $02 in A. Otherwise use zero.
81:8F14   8   8   LDA #$00
81:8F16   8   8   LDX $1F7A
81:8F19   8   8   ORA $BAC2,X       ; OR in a byte indexed by $1F7A from $BAC2 in the current data bank.
81:8F1C   8   8   STA $11           ; Publish the resulting flag byte at +$11.
81:8F1E   8   8   LDA $0F
81:8F20   8   8   LSR A
81:8F21   8   8   BCC $81:8F28      ; If +$0F bit 0 was clear, return through the shared RTS.
81:8F23   8   8   LDA #$00
81:8F25   8   8   JMP $9C66         ; Otherwise tail jump with A = 0.
```

### 81:8F28

Shared return for an unchanged pose and the third table entry.

```asm
; Source    M   X   Instruction       Interpretation
81:8F28   8   8   RTS               ; Offset $04 of the $8E8B table performs no local pose writes.
```

### 81:8F29

Standalone entry to the alternate family. Unlike the table-driven case, its substate is a one-time latch.

```asm
; Source    M   X   Instruction       Interpretation
81:8F29   8   8   LDX $03
81:8F2B   8   8   BNE $81:8F40      ; Any nonzero substate returns without issuing another request.
81:8F2D   8   8   INC $03           ; Increment the zero byte to one.
81:8F2F   8   8   JSR $95AA         ; Apply the alternate selector and reset all three armor phases.
81:8F32   8   8   LDA #$86
81:8F34   8   8   STA $31           ; Write the low byte of $A886.
81:8F36   8   8   LDA #$A8
81:8F38   8   8   STA $32           ; Write the high byte.
81:8F3A   8   8   LDA #$00
81:8F3C   8   8   JSL $848F07       ; Issue sequence zero for this family.
81:8F40   8   8   RTS               ; Both the initial and later calls return here.
```

### 81:8F4E

One additional caller dispatches by an 8-bit byte offset. Only the entry word is followed here.

```asm
; Source    M   X   Instruction       Interpretation
81:8F4E   8   8   LDX $03           ; Read +$03.
81:8F50   8   8   JMP ($8F53,X)     ; Offset zero reaches the $4E sequence setup.
```

### 81:8F5B

Standard family with a five-count initial byte at +$8B.

```asm
; Source    M   X   Instruction       Interpretation
81:8F5B   8   8   LDA #$02
81:8F5D   8   8   STA $03           ; Advance to offset $02.
81:8F5F   8   8   STZ $30           ; Clear +$30.
81:8F61   8   8   REP #$20
81:8F63  16   8   LDA #$A597
81:8F66  16   8   STA $31           ; Write word $A597 after REP #$20.
81:8F68  16   8   SEP #$20          ; Restore byte A.
81:8F6A   8   8   LDA #$05
81:8F6C   8   8   STA $8B           ; Initialize +$8B to five.
81:8F6E   8   8   JSR $9588         ; Select the standard family.
81:8F71   8   8   LDA #$4E
81:8F73   8   8   JSL $848F07       ; Submit sequence $4E.
81:8F77   8   8   RTS
```

### 81:8FB4

Second entry table indexed by player +$03. Only the setup word is followed.

```asm
; Source    M   X   Instruction       Interpretation
81:8FB4   8   8   LDX $03           ; Read the byte offset.
81:8FB6   8   8   JMP ($8FB9,X)     ; Offset zero selects the $22 request setup.
```

### 81:8FBF

Standard family with initial value $C8 at +$8B.

```asm
; Source    M   X   Instruction       Interpretation
81:8FBF   8   8   LDA #$02
81:8FC1   8   8   STA $03           ; Advance to offset $02.
81:8FC3   8   8   STZ $30           ; Clear +$30 and +$6E.
81:8FC5   8   8   STZ $6E
81:8FC7   8   8   REP #$20
81:8FC9  16   8   LDA #$A597
81:8FCC  16   8   STA $31           ; Write word $A597 while A is wide.
81:8FCE  16   8   SEP #$20          ; Restore byte A.
81:8FD0   8   8   LDA #$C8
81:8FD2   8   8   STA $8B           ; Initialize +$8B to $C8.
81:8FD4   8   8   JSR $9588         ; Choose a standard-family selector.
81:8FD7   8   8   LDA #$22
81:8FD9   8   8   JSL $848F07       ; Submit sequence $22.
81:8FDD   8   8   RTS
```

### 80:D585

Draw-pass prefix. SEP and REP fix byte A and word indexes before the calls. This prefix establishes call ordering and DB for the record tests.

```asm
; Source    M   X   Instruction       Interpretation
80:D585   8   8   PHP               ; Save caller flags and data bank.
80:D586   8   8   PHB
80:D587   8   8   SEP #$20          ; Use 8-bit A.
80:D589   8   8   REP #$10          ; Select 16-bit indexes before the draw passes.
80:D58B   8  16   JSR $D7E4         ; First preparation call.
80:D58E   8  16   JSR $D90B         ; Second preparation call.
80:D591   8  16   JSR $DA24         ; Third preparation call.
80:D594   8  16   LDA #$8D
80:D596   8  16   PHA
80:D597   8  16   PLB               ; Set DB to $8D. The low WRAM mirror is reachable there.
80:D598   8  16   JSR $D5F5         ; Process earlier queues.
80:D59B   8  16   JSR $D681         ; Visit the three armor records in ascending address order.
80:D59E   8  16   JSR $D6B2         ; Then visit the player record separately.
80:D5A1   8  16   JSR $D63B         ; Continue with the later queues.
```

### 80:D681

The three records have independent eligibility gates, evaluated with byte A and word X.

```asm
; Source    M   X   Instruction       Interpretation
80:D681   8  16   LDA $0C38         ; Test +$00 of the $0C38 record.
80:D684   8  16   BEQ $80:D691      ; An inactive first record skips both the second test and submission.
80:D686   8  16   LDA $0C46         ; Read +$0E of this record.
80:D689   8  16   BEQ $80:D691      ; Skip when it is zero.
80:D68B   8  16   LDX #$0C38        ; Pass the full base address in X.
80:D68E   8  16   JSR $D6BD         ; Process the first eligible record.
80:D691   8  16   LDA $0C58
80:D694   8  16   BEQ $80:D6A1      ; Skip the inactive $0C58 record.
80:D696   8  16   LDA $0C66
80:D699   8  16   BEQ $80:D6A1      ; Also require its +$0E byte.
80:D69B   8  16   LDX #$0C58
80:D69E   8  16   JSR $D6BD         ; Process the second eligible record.
80:D6A1   8  16   LDA $0C78
80:D6A4   8  16   BEQ $80:D6B1      ; Skip the inactive $0C78 record.
80:D6A6   8  16   LDA $0C86
80:D6A9   8  16   BEQ $80:D6B1      ; Also require its +$0E byte.
80:D6AB   8  16   LDX #$0C78
80:D6AE   8  16   JSR $D6BD         ; Process the third eligible record.
80:D6B1   8  16   RTS               ; Return even if all three records were skipped.
```

### 80:D6B2

The adjacent player pass starts from the fixed player record base. Indexed direct-page reads assume D = 0 in this draw context.

```asm
; Source    M   X   Instruction       Interpretation
80:D6B2   8  16   LDX #$0BA8        ; Load player address $0BA8 into word X.
80:D6B5   8  16   LDA $0E,X         ; Test player +$0E.
80:D6B7   8  16   BEQ $80:D6BC      ; Return if it is zero. This short pass omits the armor +$00 check.
80:D6B9   8  16   JSR $D6BD         ; Use the same assembly lookup as the armor records.
80:D6BC   8  16   RTS
```

### 80:D6BD

Shared record lookup through construction of the selected frame pointer. A is initially a byte and X a word. REP #$21 switches to word arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
80:D6BD   8  16   LDA $11,X         ; Extract bit $40 from +$11 into scratch $0B.
80:D6BF   8  16   AND #$40
80:D6C1   8  16   STA $0B
80:D6C3   8  16   LDA $11,X
80:D6C5   8  16   AND #$3F          ; Mask the low six bits separately.
80:D6C7   8  16   STA $0F
80:D6C9   8  16   LDA $18,X
80:D6CB   8  16   STA $10           ; Copy +$18 to scratch $10.
80:D6CD   8  16   STZ $19           ; Initialize the high byte for sign extension.
80:D6CF   8  16   LDA $19,X
80:D6D1   8  16   BPL $80:D6D5      ; Skip the high byte decrement when +$19 is nonnegative.
80:D6D3   8  16   DEC $19           ; Choose high byte $FF for a negative offset.
80:D6D5   8  16   STA $18           ; Complete the signed offset at scratch $18.
80:D6D7   8  16   REP #$21          ; Select word A and clear carry.
80:D6D9  16  16   LDA $08,X
80:D6DB  16  16   ADC $18
80:D6DD  16  16   SEC
80:D6DE  16  16   SBC $1E50         ; Subtract the camera Y word after adding the signed correction to actor Y.
80:D6E1  16  16   STA $02           ; Save camera-relative Y.
80:D6E3  16  16   LDA $05,X
80:D6E5  16  16   SEC
80:D6E6  16  16   SBC $1E4D         ; Subtract the camera X word from actor X.
80:D6E9  16  16   STA $00           ; Save camera-relative X.
80:D6EB  16  16   PHX               ; Preserve the record base before X becomes a directory offset.
80:D6EC  16  16   LDA $16,X         ; Read actor +$16 and +$17 as a word.
80:D6EE  16  16   AND #$00FF        ; Keep the unsigned selector byte at +$16.
80:D6F1  16  16   STA $14
80:D6F3  16  16   ASL A
80:D6F4  16  16   CLC
80:D6F5  16  16   ADC $14           ; Compute 3 times the selector for a packed long-pointer table.
80:D6F7  16  16   TAX
80:D6F8  16  16   LDA $8D8000,X     ; Load the address word from $8D:8000 + 3 * selector.
80:D6FC  16  16   STA $1C           ; Store the low word of the scratch pointer at $1C.
80:D6FE  16  16   LDA $8D8002,X     ; A word load at entry +2 includes the bank byte and one extra byte.
80:D702  16  16   STA $1E           ; Store both bytes. Long-indirect reads from $1C consume only $1C..$1E.
80:D704  16  16   PLX               ; Recover the actor record base.
80:D705  16  16   LDA $17,X         ; Read the frame index at +$17.
80:D707  16  16   AND #$007F        ; Discard bit 7 and all of the neighboring byte.
80:D70A  16  16   STA $14
80:D70C  16  16   ASL A
80:D70D  16  16   CLC
80:D70E  16  16   ADC $14           ; Multiply the masked index by three for the next packed directory.
80:D710  16  16   TAY
80:D711  16  16   LDA [$1C],Y       ; Load the selected address word via the first 24-bit pointer.
80:D713  16  16   STA $18           ; Write it to scratch $18..$19.
80:D715  16  16   INY               ; Step only one byte for the overlapping second word read.
80:D716  16  16   LDA [$1C],Y       ; Read the address high byte and bank together.
80:D718  16  16   STA $19           ; Complete scratch pointer $18..$1A. This review ends before reading frame content.
```

## Sources

- `docs/parity/player-armor-source.json`
- `tools/parity/extract_armor_source.py`
- `docs/parity/player-armor-poses.md`
- `docs/parity/x1-intro/highway-graphics.md`
- `docs/parity/native-code/x1/x1-dash-command.md`
- `docs/parity/native-code/x1/x1-boss-door.md`

## Open questions

- The $84:8F07 sequence helper is documented separately. Its $84:8F1C word read and $84:8F24 bank read were checked for these selectors. The $AF:A000 directory data is not decoded as CPU instructions.
- Static control and pointer metadata only. The four verified entries do not establish frame contents, final OAM, layer alignment, color, update latency or parity with XSharp.
- The $AF:A000 and $8D:8000 directory lookups mask the selector to a byte without a visible table-length check. Only the four selectors used by the paired helpers were resolved here.
- The two flag tests in the conditional transition are proved at their byte offsets. The meanings of every caller state and of the +$31 word are not established by these paths.
- The draw review assumes D = 0 and follows the pointer setup only. The intermediate armor update that consumes +$10 and produces its own +$16 is outside these blocks. The equipment initializer does not clear inactive records, so their prior state matters.
- The historical highway graphics notes use different code offsets. This note follows the header revision $00 entry at $80:D6BD and its indexed table read at $80:D6F8.
