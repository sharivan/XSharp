# X2 — Crystal Snail shell rotation and six-record transfer queue

The attached shell of event $1D uses $07:BDC6. Each pass stages a source list, invokes the Cx4 wrapper copied from $00:CCF2 to $7E:2680, then copies one 512-byte result into work RAM. Part 2 alone queues six $C0-byte transfers with source stride $100 and subtracts the full word at +$3E from the angle modulo 512. The three part buffers hold 1536 bytes but only 1152 bytes are referenced by those six records. A triple call preserves the starting part index and advances the angle once. When starting in part 1 or 2, later calls in the same triple can rewrite queued source addresses before a subsequent reader observes them. CrystalSnailControl.Rotate matches the counter and angular step on the reviewed even-high-byte rates. Actual transfer visibility is unresolved. All evidence is static for the local headerless X2 USA revision.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Crystal Snail body direct page | +$03 | 1 | Current action phase. For the slow special, $00 selects setup, $02 ramp, $04 hold and $06 exposure. | `07:BAB0`, `07:B895`, `07:BAD3`, `07:BAF3` |
| Crystal Snail body direct page | +$10 | 1 | Source group byte, initialized to $87 here. The source helper reads a word at $7F:8000 plus twice this byte. | `07:B43D`, `08:CAD5`, `08:CADC` |
| Crystal Snail body direct page | +$17 | 1 | Low seven bits select a relative source-list word. The reader clears bit 7 in the slot itself before using it. | `08:CAC9`, `08:CACD`, `08:CAE3` |
| Crystal Snail body direct page | +$31 | 2 | Base address for relative words in bank $05. The shell setup sets $A49C. The list starts at base plus the word indexed by twice the masked selector. | `07:BE7E`, `08:CAEB`, `08:CAED` |
| Crystal Snail body direct page | +$33 | 1 | Countdown in hold calls. The slow hold takes 60 to 123 calls, with a triple pass on the final call. | `07:BAE8`, `07:BAED`, `07:BAEF` |
| Crystal Snail body direct page | +$3B | 2 | Little-endian angle in 1/512 turn units. Used unchanged for each submitted part until a commit, then stepped by modular subtraction. Slow hold expiration clears both bytes first. | `07:B453`, `07:BAF5`, `07:BAF7`, `07:BDCA`, `07:BDCF`, `07:BE52`, `07:BE5D` |
| Crystal Snail body direct page | +$3D | 1 | Part number from zero through two. Initialization clears it. Only an increment to exactly three resets it and runs the queue and angle update. | `07:B44D`, `07:BE25`, `07:BE37`, `07:BE40`, `07:BE48` |
| Crystal Snail body direct page | +$3E | 2 | Angular step word. Only bits 0 to 8 influence the nine-bit result. Duplicated high and low bytes $2020, $1818 and $4040 therefore step by 32, 24 and 64 respectively. | `07:B8BB`, `07:B8E7`, `07:B8E9`, `07:B8FC`, `07:B8FE`, `07:BADB`, `07:BADD`, `07:BE58` |
| ROM bank $06 | $C62C | 3 | Byte offsets zero, sixteen and thirty-two, indexed by part with unit stride. The first byte is also within the armor tuple documented in the symbol catalog. | `07:BE27` |
| Data bank $06 | $7F80 | 24 | Eight consecutive three-byte parameter slots. Values are the zero-extended angle, 24, 24, 48, 48, $001000, $001000 and $001000 plus the part offset. These are CPU writes only. | `07:BDCC`, `07:BDD9`, `07:BDE4`, `07:BDEF`, `07:BDFA`, `07:BE05`, `07:BE12`, `07:BE2A` |
| Work RAM bank $7E | $2680 | 335 | Boot copy of $00:CCF2 through $00:CE40. The first three-byte BRL runs at $7E:2680 and jumps to the copied wrapper at $7E:2695. | `07:BE33`, `00:CCF2` |
| Bank $00 | $7F5E | 1 | Status bit 6 is polled before submission, after the X write, and after the Y write. The number of visits to each loop is data dependent. | `00:CD08`, `00:CD2A`, `00:CD37` |
| Bank $00 | $00C3 | 1 | Interrupt-control shadow. The wrapper writes the masked low bit and later restores the full byte from a separate read. | `00:CD10`, `00:CD16`, `00:CD3F`, `00:CD43` |
| ROM bank $06 | $B1B8 | 24 | Three eight-byte records from $B1A0 plus selector times eight. Selectors 3, 4 and 5 pair source offsets $6000, $6200 and $6400 with destination offsets $C040, $C240 and $C440. The third word is always $01FF. | `07:BE3A`, `08:E3A5`, `08:E3A9`, `08:E3AC` |
| Work RAM bank $7F | $C040 | 1536 | Three contiguous 512-byte parts. Queue sources reference the first 192 bytes of each 256-byte half, skipping 64 bytes per half. | `08:E3B0`, `08:E357`, `08:E35D`, `08:E363`, `08:E382` |
| ROM bank $06 | $B158 | 8 | Queue template at $B150 plus eight. Bytes give count 6, three-byte source $7FC040, size word $00C0 and stride word $0100 in little-endian order. | `07:BE4A`, `08:E303`, `08:E309`, `08:E31C`, `08:E322`, `08:E328`, `08:E32E`, `08:E334`, `08:E33A` |
| Absolute low memory | $00A4 | 1 | Byte cursor into the queue at $0500. Six records advance it by 48 bytes modulo 256. There is no capacity test inside the helper. | `08:E30F`, `08:E38F`, `08:E397` |
| Absolute low memory | $0500 + Y | 8 | Record layout. Offset zero holds $80, offset one the destination word, offset three the byte count word, offset five the three-byte source. Six destinations are $7000 through $7500 in steps of $0100. | `08:E351`, `08:E375`, `08:E37B`, `08:E357`, `08:E35D`, `08:E363` |
| Absolute low memory | $1F38 | 1 | Byte accumulator incremented by the low byte of size shifted right five per record. Adds $24 overall for this template. | `08:E34A`, `08:E366`, `08:E36A`, `08:E36D` |
| Descriptor in ROM bank $05 | +$00 | 6 | Byte count in units of sixteen, source word at offset one relative to the bank-$7F base, unused byte at three, then destination word at four. The high bit of that word terminates the list. A zero count at the initial record skips the whole list. | `08:CAF2`, `08:CAF5`, `08:CB05`, `08:CB09`, `08:CB13`, `08:CB16`, `08:CB28`, `08:CB2E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:BAB5` | `93 B8` | `07` | `07:B893` | `07:BAB2` | Entry zero starts the shared spin setup. |
| `07:BAB7` | `C1 BA` | `07` | `07:BAC1` | `07:BAB2` | Entry two ramps the special speed. |
| `07:BAB9` | `ED BA` | `07` | `07:BAED` | `07:BAB2` | Entry four counts down and ends with a triple pass. |
| `07:B8C0` | `79 BE` | `07` | `07:BE79` | `07:B8BF` | Install the shell source base. |
| `07:B8F0` | `C6 BD` | `07` | `07:BDC6` | `07:B8EF` | Ordinary dive ramp pass. |
| `07:B909` | `C6 BD` | `07` | `07:BDC6` | `07:B908` | Ordinary dive hold pass. |
| `07:BAEB` | `C6 BD` | `07` | `07:BDC6` | `07:BAEA` | Slow ramp pass. |
| `07:BAFA` | `C6 BD` | `07` | `07:BDC6` | `07:BAF9` | First pass of the expiration batch. |
| `07:BAFD` | `C6 BD` | `07` | `07:BDC6` | `07:BAFC` | Second pass of the expiration batch. |
| `07:BB00` | `C6 BD` | `07` | `07:BDC6` | `07:BAFF` | Common final pass. |
| `07:BDC7` | `C6 CA 08` | encoded | `08:CAC6` | `07:BDC6` | Source staging helper with fixed DBR $06 on return. |
| `07:BE34` | `80 26 7E` | encoded | `7E:2680` | `07:BE33` | Runtime entry of the copied Cx4 wrapper. The ROM source is $00:CCF2. |
| `07:BE3D` | `9B E3 08` | encoded | `08:E39B` | `07:BE3C` | Copy one of the three 512-byte results. |
| `07:BE4D` | `03 E3 08` | encoded | `08:E303` | `07:BE4C` | Build records after the third part. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B43B

Initialize the body selector and rotation state during admission.

```asm
; Source    M   X   Instruction       Interpretation
07:B43B   8   8   LDA #$87
07:B43D   8   8   STA $10           ; Store source group index $87, later doubled to index a word table.
07:B43F   8   8   LDA #$04
07:B441   8   8   STA $26
07:B443   8   8   STA $2F
07:B445   8   8   STZ $27
07:B447   8   8   STZ $38
07:B449   8   8   STZ $2C
07:B44B   8   8   STZ $39
07:B44D   8   8   STZ $3D           ; Start at rotation part zero.
07:B44F   8   8   STZ $3A
07:B451   8   8   REP #$20          ; Widen A before clearing both angle bytes.
07:B453  16   8   STZ $3B           ; Zero the angle word. Subsequent unrelated admission work is omitted.
```

### 07:BAB0

Dispatch the slow special by even phase offsets.

```asm
; Source    M   X   Instruction       Interpretation
07:BAB0   8   8   LDX $03           ; Load byte phase from the body slot. The regular event loop enters with A and indexes eight-bit.
07:BAB2   8   8   JMP ($BAB5,X)     ; The first three bank-$07 words target setup, ramp and timed hold.
```

### 07:B893

Enter shared setup from the slow special.

```asm
; Source    M   X   Instruction       Interpretation
07:B893   8   8   LDA #$02
07:B895   8   8   STA $03           ; Select ramp phase $02.
07:B897   8   8   BRA $07:B89D      ; Skip the alternative phase store and join at $B89D.
```

### 07:B8B0

Tail of the shared spin setup after the animation helpers.

```asm
; Source    M   X   Instruction       Interpretation
07:B8B0   8   8   STZ $0B
07:B8B2   8   8   STZ $3F           ; Clear the upper rate byte.
07:B8B4   8   8   REP #$20          ; Select word A.
07:B8B6  16   8   STZ $3B           ; Reset the angle, leaving the part cursor untouched at this site.
07:B8B8  16   8   LDA #$0001
07:B8BB  16   8   STA $3E           ; Initialize rate to one.
07:B8BD  16   8   SEP #$20
07:B8BF   8   8   JMP $BE79         ; Set the source descriptor base with a tail jump.
```

### 07:BE79

Select the shell source table.

```asm
; Source    M   X   Instruction       Interpretation
07:BE79   8   8   REP #$20
07:BE7B  16   8   LDA #$A49C        ; The word is an offset in the bank later selected by $08:CAC6.
07:BE7E  16   8   STA $31           ; Store $A49C at +$31. The reader sets DBR to $05.
07:BE80  16   8   SEP #$20          ; Restore byte accumulator.
07:BE82   8   8   RTS
```

### 07:B8D1

Ordinary dive ramp supplies another caller.

```asm
; Source    M   X   Instruction       Interpretation
07:B8D1   8   8   REP #$21          ; Widen A and clear carry.
07:B8D3  16   8   LDA $3E
07:B8D5  16   8   ADC #$0002
07:B8D8  16   8   STA $3E           ; Store the rate incremented by two.
07:B8DA  16   8   CMP #$0020
07:B8DD  16   8   SEP #$20
07:B8DF   8   8   BCC $07:B8EF      ; Below 32, continue directly to the rotation pass.
07:B8E1   8   8   LDA #$04
07:B8E3   8   8   STA $03           ; Switch to the hold.
07:B8E5   8   8   LDA #$20
07:B8E7   8   8   STA $3E           ; Duplicate $20 into both bytes of the step word.
07:B8E9   8   8   STA $3F           ; $2020 modulo 512 is $20.
07:B8EB   8   8   LDA #$3C
07:B8ED   8   8   STA $33           ; Seed a 60-count hold.
07:B8EF   8   8   JMP $BDC6         ; Tail jump to one rotation pass.
```

### 07:B8F2

Reduce the dive rate after the hold.

```asm
; Source    M   X   Instruction       Interpretation
07:B8F2   8   8   DEC $33
07:B8F4   8   8   BNE $07:B908      ; A positive remaining count bypasses the aim setup. The actual test is nonzero.
07:B8F6   8   8   LDA #$06
07:B8F8   8   8   STA $03           ; Advance to phase $06.
07:B8FA   8   8   LDA #$18
07:B8FC   8   8   STA $3E           ; Set rate low to $18.
07:B8FE   8   8   STA $3F           ; Rate high also becomes $18. Effective step is 24.
07:B900   8   8   JSL $08CB42       ; The random byte helper saves and restores processor flags with PHP and PLP.
07:B904   8   8   AND #$03
07:B906   8   8   STA $35           ; Retain the low two bits.
07:B908   8   8   JMP $BDC6         ; Tail jump to the common pass.
```

### 07:BAC1

Slow ramp and rate clamping.

```asm
; Source    M   X   Instruction       Interpretation
07:BAC1   8   8   REP #$21          ; Use 16-bit A and clear carry.
07:BAC3  16   8   LDA $3E
07:BAC5  16   8   ADC #$0002
07:BAC8  16   8   STA $3E           ; Store the incremented word.
07:BACA  16   8   CMP #$0040
07:BACD  16   8   SEP #$20
07:BACF   8   8   BCC $07:BAEA      ; Continue with one part while the rate is below 64.
07:BAD1   8   8   LDA #$04
07:BAD3   8   8   STA $03           ; Select the timed hold.
07:BAD5   8   8   LDA #$01
07:BAD7   8   8   TRB $3A           ; Clear the override bit.
07:BAD9   8   8   LDA #$40
07:BADB   8   8   STA $3E           ; Write $40 to the low byte.
07:BADD   8   8   STA $3F           ; Separate byte store yields $4040, equivalent to a step of 64 after masking.
07:BADF   8   8   JSL $08CB42       ; Request the random byte, preserving the eight-bit caller widths.
07:BAE3   8   8   AND #$3F
07:BAE5   8   8   CLC
07:BAE6   8   8   ADC #$3C
07:BAE8   8   8   STA $33           ; Store 60 through 123 calls.
07:BAEA   8   8   JMP $BDC6         ; Tail jump for one part.
```

### 07:BAED

Slow hold and three-pass exit.

```asm
; Source    M   X   Instruction       Interpretation
07:BAED   8   8   DEC $33
07:BAEF   8   8   BNE $07:BAFF      ; While the decremented timer is nonzero only the last pass runs.
07:BAF1   8   8   LDA #$06
07:BAF3   8   8   STA $03           ; Advance the action before the three-pass batch.
07:BAF5   8   8   STZ $3B           ; Clear angle low.
07:BAF7   8   8   STZ $3C           ; Clear angle high without changing +$3D.
07:BAF9   8   8   JSR $BDC6         ; First pass. If entering at part 2 this already queues the six records.
07:BAFC   8   8   JSR $BDC6         ; Second pass. Entry part 1 queues here.
07:BAFF   8   8   JMP $BDC6         ; Final pass. Entry part 0 queues here. Any initial part returns unchanged after all three calls.
```

### 07:BDC6

Stage the source and populate the Cx4 parameter bytes.

```asm
; Source    M   X   Instruction       Interpretation
07:BDC6   8   8   JSL $08CAC6       ; The long helper restores caller register widths and leaves DBR at $06.
07:BDCA   8   8   LDA $3B
07:BDCC   8   8   STA $7F80         ; Write the current angle low byte before updating it.
07:BDCF   8   8   LDA $3C
07:BDD1   8   8   STA $7F81         ; Write angle high. The third byte is explicitly zero.
07:BDD4   8   8   STZ $7F82
07:BDD7   8   8   LDA #$18
07:BDD9   8   8   STA $7F83         ; First three-byte parameter is $000018.
07:BDDC   8   8   STZ $7F84
07:BDDF   8   8   STZ $7F85
07:BDE2   8   8   LDA #$18
07:BDE4   8   8   STA $7F86         ; Repeat $000018 in the next slot.
07:BDE7   8   8   STZ $7F87
07:BDEA   8   8   STZ $7F88
07:BDED   8   8   LDA #$30
07:BDEF   8   8   STA $7F89         ; Next pair of three-byte values is $000030 each.
07:BDF2   8   8   STZ $7F8A
07:BDF5   8   8   STZ $7F8B
07:BDF8   8   8   LDA #$30
07:BDFA   8   8   STA $7F8C         ; Store the second $30 low byte.
07:BDFD   8   8   STZ $7F8D
07:BE00   8   8   STZ $7F8E
07:BE03   8   8   LDA #$00
07:BE05   8   8   STA $7F8F         ; Begin the first $001000 triplet at $7F8F.
07:BE08   8   8   LDA #$10
07:BE0A   8   8   STA $7F90         ; The middle byte is $10.
07:BE0D   8   8   STZ $7F91
07:BE10   8   8   LDA #$00
07:BE12   8   8   STA $7F92         ; Begin the second $001000 triplet at $7F92.
07:BE15   8   8   LDA #$10
07:BE17   8   8   STA $7F93         ; Set its middle byte.
07:BE1A   8   8   STZ $7F94
07:BE1D   8   8   LDA #$10
07:BE1F   8   8   STA $7F96         ; Set the middle byte of the last triplet before filling its variable low byte.
07:BE22   8   8   STZ $7F97         ; Clear the final high byte.
```

### 07:BE25

Submit one pass and copy a 512-byte result.

```asm
; Source    M   X   Instruction       Interpretation
07:BE25   8   8   LDX $3D           ; The cursor is an unscaled byte index into three entries.
07:BE27   8   8   LDA $C62C,X       ; DBR $06 selects $06:C62C. Offsets are $00, $10, $20.
07:BE2A   8   8   STA $7F95         ; Only this low byte of the last triplet depends on the part.
07:BE2D   8   8   LDA #$07          ; Set the first argument to seven.
07:BE2F   8   8   LDX #$01          ; X supplies one and Y supplies zero to the RAM wrapper.
07:BE31   8   8   LDY #$00
07:BE33   8   8   JSL $7E2680       ; Call $7E:2680, whose original ROM bytes begin at $00:CCF2. The wrapper keeps byte widths.
07:BE37   8   8   LDA $3D
07:BE39   8   8   CLC
07:BE3A   8   8   ADC #$03          ; Convert part 0, 1, 2 to transfer selectors 3, 4, 5.
07:BE3C   8   8   JSL $08E39B       ; Perform the selected block copy and return with byte A/X.
07:BE40   8   8   INC $3D           ; Increment the part after the result copy.
07:BE42   8   8   LDA $3D
07:BE44   8   8   CMP #$03
07:BE46   8   8   BNE $07:BE6E      ; If the incremented byte differs from three, return without queuing or changing the angle.
```

### 07:BE48

Commit three parts and step the angle.

```asm
; Source    M   X   Instruction       Interpretation
07:BE48   8   8   STZ $3D           ; Reset the part before publication.
07:BE4A   8   8   LDX #$08          ; Byte offset eight selects the second queue template.
07:BE4C   8   8   JSL $08E303       ; Append six records whose source addresses point into the three work buffers.
07:BE50   8   8   REP #$20          ; Widen only A for 16-bit subtraction.
07:BE52  16   8   LDA $3B
07:BE54  16   8   STA $0000         ; Retain the old angle for comparison.
07:BE57  16   8   SEC
07:BE58  16   8   SBC $3E           ; Subtract the whole rate word with carry initially set.
07:BE5A  16   8   AND #$01FF        ; Mask to nine bits, including for underflow.
07:BE5D  16   8   STA $3B           ; Store the new angle.
07:BE5F  16   8   SEP #$20          ; Return to byte width.
07:BE61   8   8   LDA $3C
07:BE63   8   8   CMP $0001         ; Compare only old and new high bytes. For valid nine-bit angles this compares bit 8.
07:BE66   8   8   BEQ $07:BE6E      ; A matching high byte skips the optional notification.
07:BE68   8   8   LDA #$71
07:BE6A   8   8   JSL $00851E       ; Call the spatial notification producer on a transition. The downstream service is outside this review.
07:BE6E   8   8   RTS               ; All three part paths converge at this return.
```

### 08:CAC6

Select a bank-$05 source list and establish transfer scratch.

```asm
; Source    M   X   Instruction       Interpretation
08:CAC6   8   8   PHP               ; Save status, including caller widths.
08:CAC7   8   8   SEP #$30
08:CAC9   8   8   LDA $17
08:CACB   8   8   AND #$7F
08:CACD   8   8   STA $17           ; Store the selector with bit 7 removed.
08:CACF   8   8   PEA $0605         ; Push $0605, placing $05 at the top and $06 below it.
08:CAD2   8   8   PLB               ; Use DBR $05 for the indirect table and list reads.
08:CAD3   8   8   REP #$30          ; Widen A, X and Y.
08:CAD5  16  16   LDA $10
08:CAD7  16  16   AND #$00FF
08:CADA  16  16   ASL A
08:CADB  16  16   TAX
08:CADC  16  16   LDA $7F8000,X     ; Read a bank-$7F source offset using 2 times the unsigned byte at +$10.
08:CAE0  16  16   STA $0000         ; Preserve the base source offset in scratch.
08:CAE3  16  16   LDA $17
08:CAE5  16  16   AND #$00FF
08:CAE8  16  16   ASL A
08:CAE9  16  16   TAY               ; Y is twice the seven-bit selector.
08:CAEA  16  16   CLC
08:CAEB  16  16   LDA ($31),Y       ; Read the relative word through the direct-page pointer at +$31.
08:CAED  16  16   ADC $31           ; Add the same pointer to get the list address in bank $05.
08:CAEF  16  16   TAX
08:CAF0  16  16   SEP #$20          ; Use byte A while keeping indexes wide.
08:CAF2   8  16   LDA $0000,X
08:CAF5   8  16   BEQ $08:CB3F      ; A zero first byte skips the entire list. This branch reaches $CB3F with M8 and X16.
```

### 08:CAF7

Decode one six-byte input descriptor.

```asm
; Source    M   X   Instruction       Interpretation
08:CAF7   8  16   SEP #$20          ; The first visit already has byte A. A loop-back arrives with A16 and this instruction normalizes it.
08:CAF9   8  16   LDA $0000,X
08:CAFC   8  16   REP #$21          ; Widen A and clear carry, then zero-extend the count.
08:CAFE  16  16   AND #$00FF
08:CB01  16  16   ASL A
08:CB02  16  16   ASL A
08:CB03  16  16   ASL A
08:CB04  16  16   ASL A
08:CB05  16  16   DEC A             ; Four shifts and a decrement yield the MVN count of 16 times the byte minus one.
08:CB06  16  16   STA $0002         ; Save the inclusive count.
08:CB09  16  16   LDA $0001,X       ; Read the word at record offset one. The byte at offset three is unused by this routine.
08:CB0C  16  16   CLC
08:CB0D  16  16   ADC $0000         ; Apply the source base.
08:CB10  16  16   STA $0004         ; Save the low 16 bits of the bank-$7F source address.
08:CB13  16  16   LDA $0004,X       ; Load the destination and terminal flag.
08:CB16  16  16   BMI $08:CB2E      ; Bit 15 marks the last descriptor.
```

### 08:CB18

Execute a nonterminal source copy.

```asm
; Source    M   X   Instruction       Interpretation
08:CB18  16  16   TAY               ; Y takes the destination offset.
08:CB19  16  16   PHB               ; Preserve DBR and the descriptor index before MVN.
08:CB1A  16  16   PHX
08:CB1B  16  16   LDX $0004
08:CB1E  16  16   LDA $0002
08:CB21  16  16   MVN $7F,$00       ; Move count plus one bytes from $7F:X to $00:Y. The encoded operands name destination first.
08:CB24  16  16   PLX
08:CB25  16  16   PLB               ; Restore DBR $05 after the move.
08:CB26  16  16   TXA
08:CB27  16  16   CLC
08:CB28  16  16   ADC #$0006        ; Advance by six bytes per descriptor.
08:CB2B  16  16   TAX
08:CB2C  16  16   BRA $08:CAF7      ; Decode the next record with A and indexes wide.
```

### 08:CB2E

Copy the terminal descriptor.

```asm
; Source    M   X   Instruction       Interpretation
08:CB2E  16  16   AND #$7FFF        ; Strip the terminal bit from the destination.
08:CB31  16  16   TAY
08:CB32  16  16   PHB
08:CB33  16  16   PHX
08:CB34  16  16   LDX $0004         ; Use the computed 16-bit source offset.
08:CB37  16  16   LDA $0002
08:CB3A  16  16   MVN $7F,$00       ; Copy from bank $7F into bank $00 for the final record.
08:CB3D  16  16   PLX
08:CB3E  16  16   PLB               ; Restore the saved list bank.
```

### 08:CB3F

Restore the fixed data bank and caller flags.

```asm
; Source    M   X   Instruction       Interpretation
08:CB3F  16  16   PLB               ; Pop $06 from the original PEA. The zero-list edge enters with M8 while the terminal move enters with M16. PLB has fixed length.
08:CB40  16  16   PLP               ; Restore the incoming status. The rotation caller passed byte A and indexes.
```

### 08:CB41

Return to the parameter writes.

```asm
; Source    M   X   Instruction       Interpretation
08:CB41   8   8   RTL               ; After PLP this site resumes in the widths supplied by $07:BDC6.
```

### 00:CCF2

Relocated Cx4 entry, executed at $7E:2680.

Executed from `7E:2680` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CCF2  7E:2680   8   8   BRL $00:CD07      ; The relative displacement $0012 reaches $7E:2695 at runtime. The displayed ROM target $00:CD07 is the original source. Skip the other six BRL entries.
```

### 00:CD07

Run the relocated wrapper at $7E:2695 through $7E:26D4.

Executed from `7E:2695` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CD07  7E:2695   8   8   PHA               ; Save the original byte A for the command.
00:CD08  7E:2696   8   8   LDA $007F5E
00:CD0C  7E:269A   8   8   AND #$40
00:CD0E  7E:269C   8   8   BNE $00:CD08      ; Poll bit 6 of $00:7F5E at $7E:2696 until clear.
00:CD10  7E:269E   8   8   LDA $0000C3       ; Read the interrupt-control shadow byte.
00:CD14  7E:26A2   8   8   AND #$01
00:CD16  7E:26A4   8   8   STA $004200       ; Temporarily write only its bit 0 to $00:4200.
00:CD1A  7E:26A8   8   8   PLA
00:CD1B  7E:26A9   8   8   STA $007F4D       ; Store the original A, here $07, at $00:7F4D.
00:CD1F  7E:26AD   8   8   LDA #$00
00:CD21  7E:26AF   8   8   STA $007F4E       ; Clear $00:7F4E.
00:CD25  7E:26B3   8   8   TXA
00:CD26  7E:26B4   8   8   STA $007F48       ; Write X, here one, to $00:7F48.
00:CD2A  7E:26B8   8   8   LDA $007F5E
00:CD2E  7E:26BC   8   8   AND #$40
00:CD30  7E:26BE   8   8   BNE $00:CD2A      ; Repeat the second status poll at $7E:26B8 while bit 6 remains set.
00:CD32  7E:26C0   8   8   TYA
00:CD33  7E:26C1   8   8   STA $007F4F       ; Write Y, here zero, to $00:7F4F.
00:CD37  7E:26C5   8   8   LDA $007F5E
00:CD3B  7E:26C9   8   8   AND #$40
00:CD3D  7E:26CB   8   8   BNE $00:CD37      ; Poll a third time at $7E:26C5 before continuing.
00:CD3F  7E:26CD   8   8   LDA $0000C3       ; Read the shadow again, without an AND mask.
00:CD43  7E:26D1   8   8   STA $4200         ; This final store uses absolute $4200 through DBR $06. It restores the full shadow byte to the register mirror.
00:CD46  7E:26D4   8   8   RTL               ; No width-changing instruction was used in this wrapper.
```

### 08:E39B

Move one result from bank $00 to the selected buffer in bank $7F.

```asm
; Source    M   X   Instruction       Interpretation
08:E39B   8   8   PHB               ; Save the parameter table bank $06.
08:E39C   8   8   REP #$30          ; Use 16-bit A and indexes.
08:E39E  16  16   AND #$00FF        ; Isolate the eight-bit selector.
08:E3A1  16  16   ASL A
08:E3A2  16  16   ASL A
08:E3A3  16  16   ASL A
08:E3A4  16  16   TAX               ; X becomes the selector times eight.
08:E3A5  16  16   LDA $B1A0,X       ; Read source offset from the selected record.
08:E3A8  16  16   PHA               ; Temporarily stack the source while X still indexes the record.
08:E3A9  16  16   LDY $B1A2,X       ; Read the bank-$7F destination offset.
08:E3AC  16  16   LDA $B1A4,X       ; Read the length minus one. The last two bytes of the record are unused here.
08:E3AF  16  16   PLX               ; Recover the source as X.
08:E3B0  16  16   MVN $00,$7F       ; MVN encodes destination $7F before source $00. The selected count $01FF moves exactly 512 bytes.
08:E3B3  16  16   SEP #$30          ; Restore byte accumulator and indexes.
08:E3B5   8   8   PLB               ; Recover DBR $06 after the move.
08:E3B6   8   8   RTL
```

### 08:E303

Decode the eight-byte queue template at X = $08.

```asm
; Source    M   X   Instruction       Interpretation
08:E303   8   8   LDA $B156,X       ; Read source stride low from $06:B15E.
08:E306   8   8   STA $0006
08:E309   8   8   LDA $B157,X
08:E30C   8   8   STA $0007         ; Complete the little-endian stride in scratch $0006.
08:E30F   8   8   LDY $00A4         ; Read the current queue byte cursor into eight-bit Y.
08:E312   8   8   LDA #$00
08:E314   8   8   STA $0000         ; Set the destination low byte to zero.
08:E317   8   8   LDA #$70
08:E319   8   8   STA $0001         ; Initialize the high byte to $70.
08:E31C   8   8   LDA $B150,X
08:E31F   8   8   STA $0002         ; Store the record count, six.
08:E322   8   8   LDA $B151,X
08:E325   8   8   STA $0010         ; Source low byte is $40.
08:E328   8   8   LDA $B152,X
08:E32B   8   8   STA $0011         ; Source middle byte is $C0.
08:E32E   8   8   LDA $B153,X
08:E331   8   8   STA $0012         ; Source bank is $7F.
08:E334   8   8   LDA $B154,X
08:E337   8   8   STA $0004         ; Size low byte is $C0.
08:E33A   8   8   LDA $B155,X
08:E33D   8   8   STA $0005         ; Size high byte is zero.
08:E340   8   8   REP #$20          ; Use 16-bit A for the logical shifts.
08:E342  16   8   LDA $0004
08:E345  16   8   LSR A
08:E346  16   8   LSR A
08:E347  16   8   LSR A
08:E348  16   8   LSR A
08:E349  16   8   LSR A
08:E34A  16   8   STA $0008         ; The size divided by 32 is six. Only its low byte is added per record.
08:E34D  16   8   SEP #$20          ; Return to eight-bit A for record setup.
```

### 08:E34F

Append the six queue records.

```asm
; Source    M   X   Instruction       Interpretation
08:E34F   8   8   LDA #$80
08:E351   8   8   STA $0500,Y       ; Write record byte zero as $80 at the current cursor.
08:E354   8   8   LDA $0010
08:E357   8   8   STA $0505,Y       ; Store the three-byte source in bytes five through seven.
08:E35A   8   8   LDA $0011
08:E35D   8   8   STA $0506,Y       ; Copy the current source high offset.
08:E360   8   8   LDA $0012
08:E363   8   8   STA $0507,Y       ; Copy the fixed bank.
08:E366   8   8   LDA $1F38
08:E369   8   8   CLC
08:E36A   8   8   ADC $0008
08:E36D   8   8   STA $1F38         ; Add six modulo 256 for each record. The six records contribute 36 in all.
08:E370   8   8   REP #$20          ; Use word A for destination, size and source updates. Y remains byte width.
08:E372  16   8   LDA $0000
08:E375  16   8   STA $0501,Y       ; Write the destination word at record offset one.
08:E378  16   8   LDA $0004
08:E37B  16   8   STA $0503,Y       ; Write size $00C0 at offset three.
08:E37E  16   8   CLC
08:E37F  16   8   LDA $0010
08:E382  16   8   ADC $0006         ; Advance the 16-bit source offset by $0100 without propagating carry into the bank.
08:E385  16   8   STA $0010
08:E388  16   8   SEP #$20
08:E38A   8   8   INC $0001         ; Increment only the high byte of the destination, producing $7000 through $7500.
08:E38D   8   8   TYA
08:E38E   8   8   CLC
08:E38F   8   8   ADC #$08          ; Increment the byte cursor by eight with wrap.
08:E391   8   8   TAY
08:E392   8   8   DEC $0002         ; Decrement the record count after writing each record.
08:E395   8   8   BNE $08:E34F      ; Repeat until the sixth record has been written.
08:E397   8   8   STY $00A4         ; Publish the final cursor at the initial cursor plus $30 modulo 256.
08:E39A   8   8   RTL               ; Return in the caller byte widths.
```

## Sources

- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/bosses/review/crystal-snail/Timing.md`
- `docs/bosses/review/crystal-snail/Art.md`
- `MegaEDXCore/Research/mmx2-crystal-snail.json`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `XSharp.Tests/X2CrystalSnailControlTests.cs`

## Open questions

- This is the attached shell of the body, separate from the ejected projectile. No controller trace, Cx4 output, video timing, or complete scene parity was measured.
- CrystalSnail.cs sets rotation from the controller angle. That alone cannot identify which queued source rows are visible. For the slow hold exit compare starting parts 0, 1 and 2, the six queued addresses and the times at which each is read. Remaining calls after a part-2 commit can overwrite one or two source buffers. The CPU code alone does not identify when the consumer sees those writes.
- No bounds checks here enforce a part below three, queue capacity, a valid source selector or a terminal transfer descriptor. The arithmetic described assumes valid initialized state. The high byte of +$3E also serves other actions. An odd high byte would affect bit 8 of the subtraction. No such merge is assumed for the reviewed spin paths.
