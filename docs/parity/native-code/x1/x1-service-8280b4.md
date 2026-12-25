# X1 — Actor view flags, six pointer queues and output capacity

X1 checks the actor origin before submitting its direct-page address. The standard gate accepts relative X in [-32, 288) and Y in [-16, 240). The separate $82:808F entry called by the restricted actor pass at $80:D534 accepts [-96, 352) and [-80, 304). Each queue can hold 32 pointers. Accepted actors keep $81 even if their selected queue is full. The output pass reads current actor fields, inserts three fixed records and the player between the queue groups, then applies separate per-item bounds and a shared capacity limit. The Shotgun Ice view helper models the standard margins for a 256 by 224 viewport and its sled uses the wider lifetime check at $82:806E. Automated static arithmetic checks covered all 65,536 word values for each of the eight axis comparisons, including lifetime, both submission gates and item clipping.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $E7 | 1 | Count of live pointers in $0920. Capacity is 32. The queue is consumed before the fixed records and player. | `82:80F6`, `82:8107`, `80:D5FC`, `80:D5EA` |
| Low WRAM | $0920 | 64 | List of 32 little-endian actor addresses. The live prefix uses count $E7. Each producer stores D and each consumer reads a word into X. | `82:8101`, `82:8102`, `80:D602`, `80:D605` |
| Low WRAM | $E8 | 1 | Count of live pointers in $0960. Capacity is 32. The queue is consumed before the fixed records and player. | `82:810B`, `82:811C`, `80:D613`, `80:D5EC` |
| Low WRAM | $0960 | 64 | List of 32 little-endian actor addresses. The live prefix uses count $E8. Each producer stores D and each consumer reads a word into X. | `82:8116`, `82:8117`, `80:D619`, `80:D61C` |
| Low WRAM | $E9 | 1 | Count of live pointers in $09A0. Capacity is 32. The queue is consumed before the fixed records and player. | `82:8120`, `82:8131`, `80:D62A`, `80:D5EC` |
| Low WRAM | $09A0 | 64 | List of 32 little-endian actor addresses. The live prefix uses count $E9. Each producer stores D and each consumer reads a word into X. | `82:812B`, `82:812C`, `80:D630`, `80:D633` |
| Low WRAM | $EA | 1 | Count of live pointers in $09E0. Capacity is 32. The queue is consumed after the fixed records and player. | `82:8135`, `82:8146`, `80:D642`, `80:D5EE` |
| Low WRAM | $09E0 | 64 | List of 32 little-endian actor addresses. The live prefix uses count $EA. Each producer stores D and each consumer reads a word into X. | `82:8140`, `82:8141`, `80:D648`, `80:D64B` |
| Low WRAM | $EB | 1 | Count of live pointers in $0A20. Capacity is 32. The queue is consumed after the fixed records and player. | `82:814A`, `82:815B`, `80:D659`, `80:D5EE` |
| Low WRAM | $0A20 | 64 | List of 32 little-endian actor addresses. The live prefix uses count $EB. Each producer stores D and each consumer reads a word into X. | `82:8155`, `82:8156`, `80:D65F`, `80:D662` |
| Low WRAM | $EC | 1 | Count of live pointers in $0A60. Capacity is 32. The queue is consumed after the fixed records and player. | `82:815F`, `82:8170`, `80:D670`, `80:D5F0` |
| Low WRAM | $0A60 | 64 | List of 32 little-endian actor addresses. The live prefix uses count $EC. Each producer stores D and each consumer reads a word into X. | `82:816A`, `82:816B`, `80:D676`, `80:D679` |
| Actor direct page | +$05 | 2 | Integer world X. The gate reads it before enqueue and the consumer reads the live value again through X. | `82:80B7`, `80:D6E3` |
| Actor direct page | +$08 | 2 | Integer world Y. The gate uses the unadjusted value. | `82:80C6`, `80:D6D9` |
| Actor direct page | +$0E | 1 | The rectangle writes zero on rejection and $81 on acceptance. No separate value indicates a full list or subsequent item clipping. | `82:80D6`, `82:80DD`, `83:936C` |
| Actor direct page | +$12 | 1 | Byte offset into six program-bank words. The first five even offsets select counts $E8 to $EC. Offset $0A and negative bytes select $E7. | `82:80E1`, `82:80E3`, `82:80E5`, `82:80E7` |
| Actor direct page | +$19 | 1 | Signed Y adjustment in pixels, sign-extended during output after the actor-origin gate. | `80:D6CF`, `80:D6D1`, `80:D6D3`, `80:D6DB` |
| Low WRAM | $1E4D | 2 | Camera X in integer pixels used independently by the actor check and output pass. | `82:80B9`, `80:D6E6` |
| Low WRAM | $1E50 | 2 | Camera Y in integer pixels used independently by both passes. | `82:80C8`, `80:D6DE` |
| Output scratch with D zero | $000E | 1 | Per-list read index, reset before each list and scaled by two. This scratch byte is separate from the actor view byte. | `80:D5F5`, `80:D5FA`, `80:D600`, `80:D608` |
| Output scratch with D zero | $00E3 | 1 | Previous output count used to hide stale trailing entries. | `80:D5BC`, `80:D5BF`, `80:D5E4` |
| Output scratch with D zero | $00E4 | 1 | Number of occupied output records, including any reserved prefix. An accepted item increments this count regardless of how many pointers were queued. | `80:DA2B`, `80:D71A`, `80:D755`, `80:D5E8` |
| Output scratch with D zero | $00E5 | 1 | Packed-group cursor. The test uses the old cursor after writing and incrementing it. Group $1F stops the entire pass. | `80:DA2F`, `80:D75E`, `80:D766`, `80:D768` |
| Output scratch with D zero | $00E6 | 1 | Partial group with two bits per accepted record. The word clear also clears count $E7. | `80:D74F`, `80:D753`, `80:D5AC`, `80:D5EA` |
| Low WRAM | $0700 | 512 | Four-byte output records indexed by four times the masked entry counter. Position writes are provisional until the item comparison returns carry clear. | `80:D7B8`, `80:D7D9`, `80:D739`, `80:D745` |
| Low WRAM | $0900 | 32 | Packed auxiliary bytes, one per group of four accepted output entries. | `80:D763`, `80:D5B9`, `80:D768` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:A433` | `6E 80 82` | encoded | `82:806E` | `83:A432` | Charged sled lifetime test. Its padded rectangle accepts integer X in [-64, 320) and Y in [-64, 288). |
| `83:A439` | `B4 80 82` | encoded | `82:80B4` | `83:A438` | Tail call from the surviving sled path to the standard presentation test. |
| `83:9369` | `B4 80 82` | encoded | `82:80B4` | `83:9368` | Rolling Shield checks the actor result after this long call. |
| `82:80F4` | `F6 80` | `82` | `82:80F6` | `82:80E7` | Offset $0A selects the $E7 count and $0920 pointer list. This is also the negative-selector fallback. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | Offset $00 selects the $E8 count and $0960 pointer list. |
| `82:80EC` | `20 81` | `82` | `82:8120` | `82:80E7` | Offset $02 selects the $E9 count and $09A0 pointer list. |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | Offset $04 selects the $EA count and $09E0 pointer list. |
| `82:80F0` | `4A 81` | `82` | `82:814A` | `82:80E7` | Offset $06 selects the $EB count and $0A20 pointer list. |
| `82:80F2` | `5F 81` | `82` | `82:815F` | `82:80E7` | Offset $08 selects the $EC count and $0A60 pointer list. |
| `80:D1F7` | `85 D5` | `80` | `80:D585` | `80:D1F6` | Long-call wrapper enters the local output pass after selecting D zero. |
| `80:D599` | `F5 D5` | `80` | `80:D5F5` | `80:D598` | Read the first three lists. |
| `80:D59C` | `81 D6` | `80` | `80:D681` | `80:D59B` | Check fixed records between groups. |
| `80:D59F` | `B2 D6` | `80` | `80:D6B2` | `80:D59E` | Check the player after the fixed records. |
| `80:D5A2` | `3B D6` | `80` | `80:D63B` | `80:D5A1` | Read the last three lists. |
| `80:D592` | `24 DA` | `80` | `80:DA24` | `80:D591` | Preload counters when the fixed reservation is active. |
| `80:D606` | `BD D6` | `80` | `80:D6BD` | `80:D605` | Send one pointer from $0920 to the shared consumer. |
| `80:D61D` | `BD D6` | `80` | `80:D6BD` | `80:D61C` | Send one pointer from $0960 to the shared consumer. |
| `80:D634` | `BD D6` | `80` | `80:D6BD` | `80:D633` | Send one pointer from $09A0 to the shared consumer. |
| `80:D64C` | `BD D6` | `80` | `80:D6BD` | `80:D64B` | Send one pointer from $09E0 to the shared consumer. |
| `80:D663` | `BD D6` | `80` | `80:D6BD` | `80:D662` | Send one pointer from $0A20 to the shared consumer. |
| `80:D67A` | `BD D6` | `80` | `80:D6BD` | `80:D679` | Send one pointer from $0A60 to the shared consumer. |
| `80:D68F` | `BD D6` | `80` | `80:D6BD` | `80:D68E` | Fixed address $0C38 enters the same per-record path as queued pointers. |
| `80:D69F` | `BD D6` | `80` | `80:D6BD` | `80:D69E` | Fixed address $0C58 enters the same per-record path as queued pointers. |
| `80:D6AF` | `BD D6` | `80` | `80:D6BD` | `80:D6AE` | Fixed address $0C78 enters the same per-record path as queued pointers. |
| `80:D6BA` | `BD D6` | `80` | `80:D6BD` | `80:D6B9` | Fixed address $0BA8 enters the same per-record path as queued pointers. |
| `80:D72C` | `80 D7` | `80` | `80:D780` | `80:D72B` | Check the item offset against the output bounds, returning a 16-bit accumulator. |
| `80:D77E` | `E2 D5` | `80` | `80:D5E2` | `80:D77D` | Shared cleanup resumes in the output driver after unwinding two JSR return words. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:A432

Distinguish a charged sled lifetime test from the standard presentation test.

```asm
; Source    M   X   Instruction       Interpretation
83:A432   8   8   JSL $82806E       ; The retained sled path calls the wider lifetime helper first. It returns the offscreen decision in carry and leaves the actor view byte alone.
83:A436   8   8   BCS $83:A43C      ; Carry set enters caller-specific retirement at $83:A43C.
83:A438   8   8   JML $8280B4       ; Otherwise tail-call the standard test. The sled can survive even when this second test clears +$0E.
```

### 83:9368

Observe the view byte in the ordinary Rolling Shield caller.

```asm
; Source    M   X   Instruction       Interpretation
83:9368   8   8   JSL $8280B4       ; Call the standard test after the slot occupancy check.
83:936C   8   8   LDA $0E           ; Read the stored result instead of assuming a particular carry value.
83:936E   8   8   BNE $83:9378      ; Any nonzero view byte skips this state change, including an accepted position with a full queue.
83:9370   8   8   LDA #$04
83:9372   8   8   STA $02           ; On a rejected position write $04 to +$02.
83:9374   8   8   STA $03           ; Propagate $04 to +$03.
83:9376   8   8   STA $30           ; Also write $04 to +$30 before the common continuation.
```

### 82:80B4

Test the standard actor origin before any downstream display offsets.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20          ; Both selected projectile callers use byte A and byte indices. REP makes the two subtractions and comparisons word operations.
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05           ; Read integer world X at the current direct page.
82:80B9  16   8   SBC $1E4D         ; Subtract foreground camera X.
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020        ; Apply a 32-pixel bias after clearing carry.
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject unsigned biased X of $0140 or greater. This accepts -32 through 287 inclusive.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08           ; Read integer world Y.
82:80C8  16   8   SBC $1E50         ; Subtract foreground camera Y.
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010        ; Apply a 16-pixel bias.
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept unsigned biased Y below $0100, corresponding to -16 through 239 inclusive.
82:80D4  16   8   SEP #$20          ; The rejection path restores byte A and leaves the index width untouched.
82:80D6   8   8   STZ $0E           ; Clear the entire view byte. No queue count, slot owner or placement flag is cleared here.
82:80D8   8   8   RTL
```

### 82:80D9

Publish the accepted status before testing the selected queue capacity.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20          ; Both $82:80D2 and $82:80AD reach this entry with A wide. Narrow it before writing the view byte.
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Publish $81 even when the subsequent enqueue returns early due to saturation.
82:80DF   8   8   SEP #$30          ; Force byte A and indices for table selection.
82:80E1   8   8   LDX $12           ; Read the queue selector as an existing byte displacement.
82:80E3   8   8   BPL $82:80E7      ; Nonnegative selectors go directly to the indexed jump. No parity or range check appears here.
82:80E5   8   8   LDX #$0A          ; Map every selector with bit 7 set to offset $0A, the first queue consumed.
82:80E7   8   8   JMP ($80EA,X)     ; Use a program-bank word without doubling X. Observed code layout gives six entries at offsets $00 through $0A in steps of two.
```

### 82:80F6

Append the current direct page to $0920 if $E7 is below 32.

```asm
; Source    M   X   Instruction       Interpretation
82:80F6   8   8   LDA $00E7         ; Read the absolute byte count $E7, independent of the actor direct page.
82:80F9   8   8   CMP #$20
82:80FB   8   8   BCS $82:810A      ; A full or larger count returns immediately with the earlier $81 view byte intact.
82:80FD   8   8   ASL A             ; Multiply the accepted count by two. The largest byte index is $3E.
82:80FE   8   8   TAX
82:80FF   8   8   REP #$20          ; Widen only the accumulator for the pointer store.
82:8101  16   8   TDC               ; Transfer the current direct-page register into A as a 16-bit record address.
82:8102  16   8   STA $0920,X       ; Store the record pointer at $0920 plus twice the old count. No actor coordinates are copied.
82:8105  16   8   SEP #$20
82:8107   8   8   INC $00E7         ; Increment $E7 once in byte mode after storing the pointer.
82:810A   8   8   RTL
```

### 82:810B

Append the current direct page to $0960 if $E8 is below 32.

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8         ; Read the absolute byte count $E8, independent of the actor direct page.
82:810E   8   8   CMP #$20
82:8110   8   8   BCS $82:811F      ; A full or larger count returns immediately with the earlier $81 view byte intact.
82:8112   8   8   ASL A             ; Multiply the accepted count by two. The largest byte index is $3E.
82:8113   8   8   TAX
82:8114   8   8   REP #$20          ; Widen only the accumulator for the pointer store.
82:8116  16   8   TDC               ; Transfer the current direct-page register into A as a 16-bit record address.
82:8117  16   8   STA $0960,X       ; Store the record pointer at $0960 plus twice the old count. No actor coordinates are copied.
82:811A  16   8   SEP #$20
82:811C   8   8   INC $00E8         ; Increment $E8 once in byte mode after storing the pointer.
82:811F   8   8   RTL
```

### 82:8120

Append the current direct page to $09A0 if $E9 is below 32.

```asm
; Source    M   X   Instruction       Interpretation
82:8120   8   8   LDA $00E9         ; Read the absolute byte count $E9, independent of the actor direct page.
82:8123   8   8   CMP #$20
82:8125   8   8   BCS $82:8134      ; A full or larger count returns immediately with the earlier $81 view byte intact.
82:8127   8   8   ASL A             ; Multiply the accepted count by two. The largest byte index is $3E.
82:8128   8   8   TAX
82:8129   8   8   REP #$20          ; Widen only the accumulator for the pointer store.
82:812B  16   8   TDC               ; Transfer the current direct-page register into A as a 16-bit record address.
82:812C  16   8   STA $09A0,X       ; Store the record pointer at $09A0 plus twice the old count. No actor coordinates are copied.
82:812F  16   8   SEP #$20
82:8131   8   8   INC $00E9         ; Increment $E9 once in byte mode after storing the pointer.
82:8134   8   8   RTL
```

### 82:8135

Append the current direct page to $09E0 if $EA is below 32.

```asm
; Source    M   X   Instruction       Interpretation
82:8135   8   8   LDA $00EA         ; Read the absolute byte count $EA, independent of the actor direct page.
82:8138   8   8   CMP #$20
82:813A   8   8   BCS $82:8149      ; A full or larger count returns immediately with the earlier $81 view byte intact.
82:813C   8   8   ASL A             ; Multiply the accepted count by two. The largest byte index is $3E.
82:813D   8   8   TAX
82:813E   8   8   REP #$20          ; Widen only the accumulator for the pointer store.
82:8140  16   8   TDC               ; Transfer the current direct-page register into A as a 16-bit record address.
82:8141  16   8   STA $09E0,X       ; Store the record pointer at $09E0 plus twice the old count. No actor coordinates are copied.
82:8144  16   8   SEP #$20
82:8146   8   8   INC $00EA         ; Increment $EA once in byte mode after storing the pointer.
82:8149   8   8   RTL
```

### 82:814A

Append the current direct page to $0A20 if $EB is below 32.

```asm
; Source    M   X   Instruction       Interpretation
82:814A   8   8   LDA $00EB         ; Read the absolute byte count $EB, independent of the actor direct page.
82:814D   8   8   CMP #$20
82:814F   8   8   BCS $82:815E      ; A full or larger count returns immediately with the earlier $81 view byte intact.
82:8151   8   8   ASL A             ; Multiply the accepted count by two. The largest byte index is $3E.
82:8152   8   8   TAX
82:8153   8   8   REP #$20          ; Widen only the accumulator for the pointer store.
82:8155  16   8   TDC               ; Transfer the current direct-page register into A as a 16-bit record address.
82:8156  16   8   STA $0A20,X       ; Store the record pointer at $0A20 plus twice the old count. No actor coordinates are copied.
82:8159  16   8   SEP #$20
82:815B   8   8   INC $00EB         ; Increment $EB once in byte mode after storing the pointer.
82:815E   8   8   RTL
```

### 82:815F

Append the current direct page to $0A60 if $EC is below 32.

```asm
; Source    M   X   Instruction       Interpretation
82:815F   8   8   LDA $00EC         ; Read the absolute byte count $EC, independent of the actor direct page.
82:8162   8   8   CMP #$20
82:8164   8   8   BCS $82:8173      ; A full or larger count returns immediately with the earlier $81 view byte intact.
82:8166   8   8   ASL A             ; Multiply the accepted count by two. The largest byte index is $3E.
82:8167   8   8   TAX
82:8168   8   8   REP #$20          ; Widen only the accumulator for the pointer store.
82:816A  16   8   TDC               ; Transfer the current direct-page register into A as a 16-bit record address.
82:816B  16   8   STA $0A60,X       ; Store the record pointer at $0A60 plus twice the old count. No actor coordinates are copied.
82:816E  16   8   SEP #$20
82:8170   8   8   INC $00EC         ; Increment $EC once in byte mode after storing the pointer.
82:8173   8   8   RTL
```

### 80:D1F1

Establish a zero direct page for the queue consumer.

```asm
; Source    M   X   Instruction       Interpretation
80:D1F1   8   8   PHD               ; Save D for the outer caller. The page setup is independent of register widths. Byte mode is shown as one possible entry convention.
80:D1F2   8   8   PEA $0000         ; Push zero as a word.
80:D1F5   8   8   PLD               ; Select absolute low-RAM scratch for the following service.
80:D1F6   8   8   JSR $D585         ; Run the shared output pass with D zero.
80:D1F9   8   8   PLD               ; Restore the original direct page before returning.
80:D1FA   8   8   RTL
```

### 80:D585

Process three queues, fixed slots, the player and three more queues before clearing the counts.

```asm
; Source    M   X   Instruction       Interpretation
80:D585   8   8   PHP               ; Save caller flags. The byte-mode call at $80:9E9E follows $80:9EC3, which ends with SEP #$30 and a bank restore. This driver forces its own working widths.
80:D586   8   8   PHB               ; Preserve the incoming data bank.
80:D587   8   8   SEP #$20
80:D589   8   8   REP #$10          ; Use word indices with a byte accumulator.
80:D58B   8  16   JSR $D7E4         ; Run the first state-dependent preparation pass.
80:D58E   8  16   JSR $D90B         ; Run the second preparation pass.
80:D591   8  16   JSR $DA24         ; The third pass can start the output counters at $18 and $06 when $1F0E is nonzero.
80:D594   8  16   LDA #$8D
80:D596   8  16   PHA
80:D597   8  16   PLB               ; Select DBR $8D. Addresses below $2000 still access the low-RAM mirror.
80:D598   8  16   JSR $D5F5         ; Walk counts $E7, $E8 and $E9 in this order.
80:D59B   8  16   JSR $D681         ; Test three fixed records between the queue groups.
80:D59E   8  16   JSR $D6B2         ; Test the player record separately.
80:D5A1   8  16   JSR $D63B         ; Walk counts $EA, $EB and $EC in this order.
80:D5A4   8  16   SEP #$30          ; Normal completion reaches byte-mode packing. Capacity exhaustion jumps directly to $80:D5E2.
80:D5A6   8   8   LDA $E4
80:D5A8   8   8   AND #$03
80:D5AA   8   8   BEQ $80:D5BC      ; Skip the partial group when the output count is divisible by four.
80:D5AC   8   8   LSR $E6           ; Shift the pending packed byte by two per unused position.
80:D5AE   8   8   LSR $E6
80:D5B0   8   8   INC A
80:D5B1   8   8   AND #$03
80:D5B3   8   8   BNE $80:D5AC      ; Repeat until the group reaches its next multiple of four.
80:D5B5   8   8   LDX $E5
80:D5B7   8   8   LDA $E6
80:D5B9   8   8   STA $0900,X       ; Store the pending group at the current high-table cursor.
80:D5BC   8   8   LDA $E3
80:D5BE   8   8   SEC
80:D5BF   8   8   SBC $E4           ; Subtract current output count from the prior count.
80:D5C1   8   8   BEQ $80:D5C5      ; Equal counts still perform one trailing hide write.
80:D5C3   8   8   BCS $80:D5C7      ; A positive unsigned remainder becomes the number of old entries to hide. A borrow falls through to one.
80:D5C5   8   8   LDA #$01
80:D5C7   8   8   STA $00           ; Save the selected byte count at scratch $00.
80:D5C9   8   8   REP #$30
80:D5CB  16  16   LDA $E4
80:D5CD  16  16   AND #$007F        ; Mask to seven bits before scaling by four bytes per output record.
80:D5D0  16  16   ASL A
80:D5D1  16  16   ASL A
80:D5D2  16  16   TAX
80:D5D3  16  16   SEP #$20
80:D5D5   8  16   LDA #$E0
80:D5D7   8  16   STA $0701,X       ; Write $E0 to the trailing Y byte, beginning with the first unused position.
80:D5DA   8  16   INX
80:D5DB   8  16   INX
80:D5DC   8  16   INX
80:D5DD   8  16   INX
80:D5DE   8  16   DEC $00
80:D5E0   8  16   BNE $80:D5D7      ; Continue in four-byte steps until the hide count expires.
80:D5E2   8  16   LDA $E4           ; This is also the capacity exit after two local return addresses have been discarded.
80:D5E4   8  16   STA $E3           ; Keep the current count for the next pass.
80:D5E6   8  16   REP #$20
80:D5E8  16  16   STZ $E4           ; Clear $E4 and $E5 with a word store.
80:D5EA  16  16   STZ $E6           ; Clear the packing scratch and first count at $E6 and $E7.
80:D5EC  16  16   STZ $E8           ; Clear counts $E8 and $E9.
80:D5EE  16  16   STZ $EA           ; Clear counts $EA and $EB.
80:D5F0  16  16   STZ $EB           ; Clear $EB again and $EC. Pointer storage is untouched by this cleanup.
80:D5F2  16  16   PLB               ; Restore DBR.
80:D5F3  16  16   PLP               ; Restore caller modes before returning.
```

### 80:D5F4

Return from the local pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D5F4   8   8   RTS               ; RTS is width-independent. The listed modes represent a byte-mode caller.
```

### 80:DA24

Observe the alternate initial output counters.

```asm
; Source    M   X   Instruction       Interpretation
80:DA24   8  16   LDX $1F0E         ; Load a word from $1F0E with a 16-bit index.
80:DA27   8  16   BEQ $80:DA23      ; A zero word returns through $80:DA23 without these writes.
80:DA29   8  16   LDA #$18
80:DA2B   8  16   STA $E4           ; Start the output entry count at 24 on this branch.
80:DA2D   8  16   LDA #$06
80:DA2F   8  16   STA $E5           ; Start the packed group cursor at six before subsequent setup.
```

### 80:D5F5

Consume $E7 records from $0920 in ascending index order.

```asm
; Source    M   X   Instruction       Interpretation
80:D5F5   8  16   STZ $0E           ; Reset the byte cursor on entry to this list. Scratch $0E uses D zero, separate from actor +$0E.
80:D5F7   8  16   LDA #$00
80:D5F9   8  16   XBA               ; Move zero into the hidden high accumulator byte so TAY can safely form a 16-bit offset.
80:D5FA   8  16   LDA $0E
80:D5FC   8  16   CMP $E7           ; Compare the cursor with $E7. The consumer relies on the producer limit.
80:D5FE   8  16   BCS $80:D60C      ; When the cursor reaches the count, leave this list.
80:D600   8  16   ASL A             ; Scale the byte cursor by the two-byte pointer stride.
80:D601   8  16   TAY
80:D602   8  16   LDX $0920,Y       ; Read the actor address at $0920 plus Y into 16-bit X.
80:D605   8  16   JSR $D6BD         ; Process the referenced record without repeating the actor-origin test.
80:D608   8  16   INC $0E           ; Advance the cursor on normal return.
80:D60A   8  16   BRA $80:D5F7      ; Recheck the count with the high byte cleared again.
```

### 80:D60C

Consume $E8 records from $0960 in ascending index order.

```asm
; Source    M   X   Instruction       Interpretation
80:D60C   8  16   STZ $0E           ; Reset the byte cursor on entry to this list. Scratch $0E uses D zero, separate from actor +$0E.
80:D60E   8  16   LDA #$00
80:D610   8  16   XBA               ; Move zero into the hidden high accumulator byte so TAY can safely form a 16-bit offset.
80:D611   8  16   LDA $0E
80:D613   8  16   CMP $E8           ; Compare the cursor with $E8. The consumer relies on the producer limit.
80:D615   8  16   BCS $80:D623      ; When the cursor reaches the count, leave this list.
80:D617   8  16   ASL A             ; Scale the byte cursor by the two-byte pointer stride.
80:D618   8  16   TAY
80:D619   8  16   LDX $0960,Y       ; Read the actor address at $0960 plus Y into 16-bit X.
80:D61C   8  16   JSR $D6BD         ; Process the referenced record without repeating the actor-origin test.
80:D61F   8  16   INC $0E           ; Advance the cursor on normal return.
80:D621   8  16   BRA $80:D60E      ; Recheck the count with the high byte cleared again.
```

### 80:D623

Consume $E9 records from $09A0 in ascending index order.

```asm
; Source    M   X   Instruction       Interpretation
80:D623   8  16   STZ $0E           ; Reset the byte cursor on entry to this list. Scratch $0E uses D zero, separate from actor +$0E.
80:D625   8  16   LDA #$00
80:D627   8  16   XBA               ; Move zero into the hidden high accumulator byte so TAY can safely form a 16-bit offset.
80:D628   8  16   LDA $0E
80:D62A   8  16   CMP $E9           ; Compare the cursor with $E9. The consumer relies on the producer limit.
80:D62C   8  16   BCS $80:D63A      ; When the cursor reaches the count, leave this list.
80:D62E   8  16   ASL A             ; Scale the byte cursor by the two-byte pointer stride.
80:D62F   8  16   TAY
80:D630   8  16   LDX $09A0,Y       ; Read the actor address at $09A0 plus Y into 16-bit X.
80:D633   8  16   JSR $D6BD         ; Process the referenced record without repeating the actor-origin test.
80:D636   8  16   INC $0E           ; Advance the cursor on normal return.
80:D638   8  16   BRA $80:D625      ; Recheck the count with the high byte cleared again.
```

### 80:D63A

Return after all three lists in this group.

```asm
; Source    M   X   Instruction       Interpretation
80:D63A   8  16   RTS               ; Reached from the last count comparison, including for an empty last list.
```

### 80:D63B

Consume $EA records from $09E0 in ascending index order.

```asm
; Source    M   X   Instruction       Interpretation
80:D63B   8  16   STZ $0E           ; Reset the byte cursor on entry to this list. Scratch $0E uses D zero, separate from actor +$0E.
80:D63D   8  16   LDA #$00
80:D63F   8  16   XBA               ; Move zero into the hidden high accumulator byte so TAY can safely form a 16-bit offset.
80:D640   8  16   LDA $0E
80:D642   8  16   CMP $EA           ; Compare the cursor with $EA. The consumer relies on the producer limit.
80:D644   8  16   BCS $80:D652      ; When the cursor reaches the count, leave this list.
80:D646   8  16   ASL A             ; Scale the byte cursor by the two-byte pointer stride.
80:D647   8  16   TAY
80:D648   8  16   LDX $09E0,Y       ; Read the actor address at $09E0 plus Y into 16-bit X.
80:D64B   8  16   JSR $D6BD         ; Process the referenced record without repeating the actor-origin test.
80:D64E   8  16   INC $0E           ; Advance the cursor on normal return.
80:D650   8  16   BRA $80:D63D      ; Recheck the count with the high byte cleared again.
```

### 80:D652

Consume $EB records from $0A20 in ascending index order.

```asm
; Source    M   X   Instruction       Interpretation
80:D652   8  16   STZ $0E           ; Reset the byte cursor on entry to this list. Scratch $0E uses D zero, separate from actor +$0E.
80:D654   8  16   LDA #$00
80:D656   8  16   XBA               ; Move zero into the hidden high accumulator byte so TAY can safely form a 16-bit offset.
80:D657   8  16   LDA $0E
80:D659   8  16   CMP $EB           ; Compare the cursor with $EB. The consumer relies on the producer limit.
80:D65B   8  16   BCS $80:D669      ; When the cursor reaches the count, leave this list.
80:D65D   8  16   ASL A             ; Scale the byte cursor by the two-byte pointer stride.
80:D65E   8  16   TAY
80:D65F   8  16   LDX $0A20,Y       ; Read the actor address at $0A20 plus Y into 16-bit X.
80:D662   8  16   JSR $D6BD         ; Process the referenced record without repeating the actor-origin test.
80:D665   8  16   INC $0E           ; Advance the cursor on normal return.
80:D667   8  16   BRA $80:D654      ; Recheck the count with the high byte cleared again.
```

### 80:D669

Consume $EC records from $0A60 in ascending index order.

```asm
; Source    M   X   Instruction       Interpretation
80:D669   8  16   STZ $0E           ; Reset the byte cursor on entry to this list. Scratch $0E uses D zero, separate from actor +$0E.
80:D66B   8  16   LDA #$00
80:D66D   8  16   XBA               ; Move zero into the hidden high accumulator byte so TAY can safely form a 16-bit offset.
80:D66E   8  16   LDA $0E
80:D670   8  16   CMP $EC           ; Compare the cursor with $EC. The consumer relies on the producer limit.
80:D672   8  16   BCS $80:D680      ; When the cursor reaches the count, leave this list.
80:D674   8  16   ASL A             ; Scale the byte cursor by the two-byte pointer stride.
80:D675   8  16   TAY
80:D676   8  16   LDX $0A60,Y       ; Read the actor address at $0A60 plus Y into 16-bit X.
80:D679   8  16   JSR $D6BD         ; Process the referenced record without repeating the actor-origin test.
80:D67C   8  16   INC $0E           ; Advance the cursor on normal return.
80:D67E   8  16   BRA $80:D66B      ; Recheck the count with the high byte cleared again.
```

### 80:D680

Return after all three lists in this group.

```asm
; Source    M   X   Instruction       Interpretation
80:D680   8  16   RTS               ; Reached from the last count comparison, including for an empty last list.
```

### 80:D681

Check fixed records in ascending $20-byte steps between the two list groups.

```asm
; Source    M   X   Instruction       Interpretation
80:D681   8  16   LDA $0C38
80:D684   8  16   BEQ $80:D691      ; Skip record $0C38 if its first byte is zero.
80:D686   8  16   LDA $0C46
80:D689   8  16   BEQ $80:D691      ; Skip it also if +$0E is zero.
80:D68B   8  16   LDX #$0C38
80:D68E   8  16   JSR $D6BD         ; Process $0C38 directly without requiring a queue pointer.
80:D691   8  16   LDA $0C58
80:D694   8  16   BEQ $80:D6A1      ; Test the next header at $0C58.
80:D696   8  16   LDA $0C66
80:D699   8  16   BEQ $80:D6A1      ; Require its view byte.
80:D69B   8  16   LDX #$0C58
80:D69E   8  16   JSR $D6BD         ; Process $0C58 directly.
80:D6A1   8  16   LDA $0C78
80:D6A4   8  16   BEQ $80:D6B1      ; Test the third header at $0C78.
80:D6A6   8  16   LDA $0C86
80:D6A9   8  16   BEQ $80:D6B1      ; Require its view byte.
80:D6AB   8  16   LDX #$0C78
80:D6AE   8  16   JSR $D6BD         ; Process $0C78 directly.
80:D6B1   8  16   RTS
```

### 80:D6B2

Check the player independently of the three fixed slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D6B2   8  16   LDX #$0BA8        ; Load the fixed player base.
80:D6B5   8  16   LDA $0E,X         ; Read the player view byte at $0BB6 using D zero.
80:D6B7   8  16   BEQ $80:D6BC      ; A zero byte bypasses the call. This short path has no separate header test.
80:D6B9   8  16   JSR $D6BD         ; Pass the player address to the same consumer.
80:D6BC   8  16   RTS
```

### 80:D6BD

Read live actor fields after dequeue and form the output origin.

```asm
; Source    M   X   Instruction       Interpretation
80:D6BD   8  16   LDA $11,X         ; X holds the actor address, with D zero. The body immediately reads record fields.
80:D6BF   8  16   AND #$40
80:D6C1   8  16   STA $0B           ; Keep bit 6 in the high byte of the word used by the later orientation test.
80:D6C3   8  16   LDA $11,X
80:D6C5   8  16   AND #$3F
80:D6C7   8  16   STA $0F           ; Save the low six bits separately.
80:D6C9   8  16   LDA $18,X
80:D6CB   8  16   STA $10           ; Save the byte at actor +$18 for subsequent output arithmetic.
80:D6CD   8  16   STZ $19           ; Initialize the high byte of the signed Y adjustment to zero.
80:D6CF   8  16   LDA $19,X
80:D6D1   8  16   BPL $80:D6D5      ; A nonnegative +$19 skips sign extension.
80:D6D3   8  16   DEC $19           ; Negative offsets require high byte $FF.
80:D6D5   8  16   STA $18           ; Store the adjustment low byte.
80:D6D7   8  16   REP #$21          ; Widen A and clear carry.
80:D6D9  16  16   LDA $08,X
80:D6DB  16  16   ADC $18           ; Add the signed adjustment to the current actor Y.
80:D6DD  16  16   SEC
80:D6DE  16  16   SBC $1E50         ; Subtract current camera Y.
80:D6E1  16  16   STA $02           ; Store the adjusted relative Y for the later item test.
80:D6E3  16  16   LDA $05,X
80:D6E5  16  16   SEC
80:D6E6  16  16   SBC $1E4D         ; Subtract current camera X from actor X.
80:D6E9  16  16   STA $00           ; Store relative X. Resource lookup lies between this point and the output loop.
```

### 80:D71A

Select the next four-byte output location and call the item check.

```asm
; Source    M   X   Instruction       Interpretation
80:D71A  16  16   LDA $E4
80:D71C  16  16   AND #$007F        ; Use the low seven bits of the output counter.
80:D71F  16  16   ASL A
80:D720  16  16   ASL A
80:D721  16  16   TAX               ; Two shifts give a four-byte output stride.
80:D722  16  16   SEP #$20
80:D724   8  16   LDY #$0000        ; Initialize the input cursor.
80:D727   8  16   LDA [$18],Y
80:D729   8  16   STA $0C           ; Store the remaining item count.
80:D72B   8  16   JSR $D780         ; The local position check returns carry set to skip this item. It returns with A wide.
```

### 80:D72E

Advance the output counters only for accepted items.

```asm
; Source    M   X   Instruction       Interpretation
80:D72E  16  16   SEP #$20          ; Restore byte A without changing the carry returned by $D780.
80:D730   8  16   BCS $80:D76E      ; Skip output accounting on carry set. The input cursor still advances.
80:D732   8  16   LDY #$0003
80:D735   8  16   LDA [$18],Y
80:D737   8  16   ADC $10
80:D739   8  16   STA $0702,X       ; Write the third output byte after the coordinate check.
80:D73C   8  16   INY
80:D73D   8  16   LDA [$18],Y
80:D73F   8  16   AND #$CE
80:D741   8  16   ORA $0F
80:D743   8  16   EOR $0B
80:D745   8  16   STA $0703,X       ; Complete the current four-byte record.
80:D748   8  16   INX               ; Advance X by four before packing the two extra bits.
80:D749   8  16   INX
80:D74A   8  16   INX
80:D74B   8  16   INX
80:D74C   8  16   LDA $05
80:D74E   8  16   LSR A
80:D74F   8  16   ROR $E6           ; Rotate one extra bit into the packed byte.
80:D751   8  16   ASL $0D
80:D753   8  16   ROR $E6           ; Rotate the second bit into the same byte.
80:D755   8  16   INC $E4           ; Count one accepted item. This does not increment a pointer-list count.
80:D757   8  16   LDA $E4
80:D759   8  16   AND #$03
80:D75B   8  16   BNE $80:D76E      ; Only each fourth accepted item completes the current packed group.
80:D75D   8  16   PHX               ; Preserve the output cursor while testing group capacity.
80:D75E   8  16   LDA $E5
80:D760   8  16   TAX               ; Use the current group index. The accepted Y comparison left the hidden accumulator byte zero.
80:D761   8  16   LDA $E6
80:D763   8  16   STA $0900,X       ; Store the completed group.
80:D766   8  16   INC $E5           ; Advance the group cursor.
80:D768   8  16   CPX #$001F        ; Test the pre-increment group index against 31.
80:D76B   8  16   PLX               ; Restore the output cursor without altering carry.
80:D76C   8  16   BCS $80:D77B      ; Group index 31 or higher takes the early capacity exit.
80:D76E   8  16   LDY $18
80:D770   8  16   INY
80:D771   8  16   INY
80:D772   8  16   INY
80:D773   8  16   INY
80:D774   8  16   STY $18           ; Advance the input pointer low word by four, including on a skipped item.
80:D776   8  16   DEC $0C           ; Consume one input item.
80:D778   8  16   BNE $80:D72B      ; Process the next item if the remaining count is nonzero.
80:D77A   8  16   RTS
```

### 80:D77B

Abandon the rest of the pass on capacity exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
80:D77B   8  16   PLX               ; Discard the 16-bit return address into the current list or fixed-slot handler.
80:D77C   8  16   PLX               ; Discard its 16-bit return address into the output pass.
80:D77D   8  16   JMP $D5E2         ; Jump to counter cleanup. Remaining calls and the normal trailing hide loop are bypassed.
```

### 80:D780

Derive the correction used by the signed horizontal item offset.

```asm
; Source    M   X   Instruction       Interpretation
80:D780   8  16   LDY #$0004
80:D783   8  16   LDA [$18],Y
80:D785   8  16   AND #$20
80:D787   8  16   ASL A
80:D788   8  16   ASL A
80:D789   8  16   STA $0D           ; Save the shifted size flag for later packing.
80:D78B   8  16   REP #$20          ; Widen A while retaining the zero flag.
80:D78D  16  16   BNE $80:D794      ; A nonzero size flag selects minus sixteen.
80:D78F  16  16   LDA #$FFF8
80:D792  16  16   BRA $80:D797      ; The other path uses minus eight.
```

### 80:D794

Read the signed horizontal offset.

```asm
; Source    M   X   Instruction       Interpretation
80:D794  16  16   LDA #$FFF0        ; Choose minus sixteen on the nonzero-size branch.
80:D797  16  16   STA $08           ; Save the selected correction.
80:D799  16  16   LDY #$0001
80:D79C  16  16   LDA [$18],Y
80:D79E  16  16   BIT #$0080        ; Check the sign of the low byte.
80:D7A1  16  16   BNE $80:D7A8      ; Negative values require an all-ones high byte.
80:D7A3  16  16   AND #$00FF
80:D7A6  16  16   BRA $80:D7AB      ; Nonnegative values retain only the low byte.
```

### 80:D7A8

Apply the horizontal origin and reject out-of-range X before processing Y.

```asm
; Source    M   X   Instruction       Interpretation
80:D7A8  16  16   ORA #$FF00        ; Extend negative horizontal bytes into a signed word.
80:D7AB  16  16   BIT $0A           ; BIT in 16-bit mode reads V from bit 6 of scratch $0B.
80:D7AD  16  16   BVC $80:D7B5      ; Skip reflection when V is clear.
80:D7AF  16  16   SEC
80:D7B0  16  16   EOR #$FFFF
80:D7B3  16  16   ADC $08           ; The complement plus carry subtracts the signed offset from the chosen correction.
80:D7B5  16  16   CLC
80:D7B6  16  16   ADC $00           ; Add the actor X relative to the camera.
80:D7B8  16  16   STA $0700,X       ; Write provisional X before the clipping test.
80:D7BB  16  16   STA $04           ; Keep the full word for the packing stage.
80:D7BD  16  16   CLC
80:D7BE  16  16   ADC #$0010
80:D7C1  16  16   CMP #$010F
80:D7C4  16  16   BCS $80:D7E3      ; Return carry set if X plus 16 is at least $010F. Accepted X is -16 through 254 inclusive.
80:D7C6  16  16   INY
80:D7C7  16  16   LDA [$18],Y
80:D7C9  16  16   BIT #$0080
80:D7CC  16  16   BNE $80:D7D3      ; Sign-extend a negative vertical byte.
80:D7CE  16  16   AND #$00FF
80:D7D1  16  16   BRA $80:D7D6      ; Otherwise use the zero-extended value.
```

### 80:D7D3

Test the final item Y and return carry.

```asm
; Source    M   X   Instruction       Interpretation
80:D7D3  16  16   ORA #$FF00        ; Complete sign extension on the negative path.
80:D7D6  16  16   CLC
80:D7D7  16  16   ADC $02           ; Add the adjusted relative Y.
80:D7D9  16  16   STA $0701,X       ; Write provisional Y before testing the bounds.
80:D7DC  16  16   CLC
80:D7DD  16  16   ADC #$000F
80:D7E0  16  16   CMP #$00EF        ; Carry clear accepts Y plus 15 below $00EF, or -15 through 223 inclusive.
80:D7E3  16  16   RTS               ; Return with wide A and either the early X carry or the final Y carry.
```

## Sources

- `docs/parity/native-code/x1/x1-shotgun-ice.md`
- `docs/parity/native-code/x1/x1-rolling-shield.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `XSharp/Engine/Players/X1ShotgunIceControl.cs`
- `XSharp/Engine/Entities/Weapons/X1RollingShieldWeapon.cs`
- `docs/parity/x1-shotgun-ice/README.md`
- `docs/parity/x1-intro/README.md`

## Open questions

- Static analysis of the pinned X1 revision. Neither queue saturation nor actual frame timing was captured. The signed ranges describe 16-bit wrapped differences in binary arithmetic. Managed arithmetic can differ on wraparound or a resized viewport.
- The six even selector offsets are supported by the table. Producers of odd or out-of-range positive offsets were not surveyed. Duplicate submissions are not filtered in these append routines.
- The scope ends at CPU output accounting. State-dependent preparation, resource selection between $80:D6EB and $80:D71A, downstream hardware transfers and actual visibility were not validated. The capacity jump assumes the reviewed two-level local call chain.
- Shotgun Ice and Rolling Shield provide examples of caller-specific lifetime behavior. No full managed queue model or all-actor parity comparison was performed.
- The Intro notes describe USA Rev 1 at $80:D715 and $80:D76A. In this pinned revision the equivalent call and position check are $80:D72B and $80:D780. The same two item inequalities hold. No replay measurements were transferred across revisions.
