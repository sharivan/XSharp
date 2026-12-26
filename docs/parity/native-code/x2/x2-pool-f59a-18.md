# X2 — Stage 05 completion count and ordered slot requests

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Stage 05 event 4 is the sole type 0 ID $18 placement in the default set, subtype zero at (128,896). It counts bit 6 in eight stage entries. Exactly two select $12, all other counts select $11. The parent first requests short-slot ID $2A, then up to three ID $10 companions in the same pool. Companion requests stop on the first failed allocation. A later parent call polls shared bit 7 of $1F3F. It does not wait on individual child addresses. The absolute tables assume the ordinary data bank $06. The program-bank bridges use the $80 mirror.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 1 | Zero initiates the requests. Any nonzero value skips directly to the later gate. The increment precedes every allocation. | `2A:F104`, `2A:F106`, `2A:F108` |
| Actor direct page | +$0A | 1 | Parent ID $18 indexes the family-zero table. The constructed slots use a different table and independent local IDs. | `80:D001`, `80:D003`, `80:D005` |
| Low WRAM mirror | $1FBB | 15 | Eight sampled bytes at offsets 0, 2, 4, 6, 8, 10, 12 and 14. Only bit 6 contributes. Offsets are visited in descending order. | `00:A114`, `00:A118`, `00:A11B`, `00:A123`, `00:A125` |
| Low WRAM mirror | $0000 | 2 | The low byte holds a packed flag mask. The next byte is a count in the range 0 through 8. Only count two chooses $12. The parameter helper overwrites scratch zero after selection. | `00:A110`, `00:A112`, `00:A11F`, `00:A121`, `2A:F121`, `2A:F124`, `2A:F126`, `2A:F4D3` |
| Low WRAM mirror | $00A1 | 2 | A word increment after the setup buffer fill. The high byte changes only if the low byte overflows. | `2A:F118`, `2A:F11B` |
| Low WRAM mirror | $1F3F | 1 | Busy bit 7 is set by successful ID $2A allocation. The parent checks this shared bit on every later update, without retaining a child address. | `02:E7EA`, `2A:F177`, `2A:F17A` |
| Low WRAM mirror | $1F36 | 1 | Completion byte overwritten with $80 whenever the gate's sign bit is clear on a later update. | `2A:F17A`, `2A:F17E` |
| Low WRAM mirror | $09E6 | 1 | One byte is cleared on each same completion path. No word store or timer decrement appears here. | `2A:F17A`, `2A:F181` |
| Low WRAM mirror | $1818 | 1280 | Forty $20-byte slots through base $1CF8. The first request and the three later attempts compete in this pool. Successful allocation returns word X and sets Z. Exhaustion clears Z. | `00:DA99`, `00:DA9F`, `00:DAA3`, `00:DAA7`, `00:DAFF`, `2A:F137`, `02:E7CB` |
| Allocated ID $2A | +$04 | 5 | For controller ID $2A, the first two bytes come from scratch zero and two, +$06 receives the selected $11 or $12, then the last two come from scratch four and six. | `02:E7F0`, `02:E7F6`, `02:E808`, `02:E7FC`, `02:E802` |
| Allocated ID $10 | +$02 | 1 | The parent sets action two in all successful companion slots. | `2A:F145`, `2A:F147` |
| Allocated ID $10 | +$0B | 1 | Subtype $3A plus ordinal. In request order this produces $3C, $3B and $3A. | `2A:F156`, `2A:F158`, `2A:F15A` |
| Allocated ID $10 | +$11 | 1 | Parent attributes are $30 on the first two requests and $70 on the last request. | `2A:F14A`, `2A:F14C`, `2A:F14F`, `2A:F151`, `2A:F153` |
| LoROM DBR $06 | $E6AE | 12 | Three records, each a little-endian integer X then Y pair. Descending requests use (192,920), (128,926) and (48,916). They do not add the authored parent coordinates. | `2A:F134`, `2A:F161`, `2A:F162`, `2A:F164`, `2A:F167`, `2A:F16A`, `2A:F16D` |
| Low WRAM mirror | $1518 | 768 | The normal parent scan covers sixteen $30-byte slots from $1518 through base $17E8. Its upper bound is also the base of the independent $20-byte pool used by its children. | `80:CFA3`, `80:CFB8`, `80:CFBB`, `80:D00A` |
| LoROM DBR $06 | $E8D7 | 12 | Three consecutive four-byte setup records. The child reads this table after converting its subtype to a byte displacement into the full table at $E7EF. | `03:EAC9`, `03:EACD`, `03:EACE`, `03:EAD0`, `03:EAF2`, `03:EAF7`, `03:EAFC` |
| Allocated ID $2A | +$1A | 2 | Two separate one-byte counters for controller phase four. The branch compares the number that were nonzero before decrementing them. | `02:E64A`, `02:E651`, `02:E653`, `02:E65A`, `02:E65F`, `02:E661` |
| Low WRAM mirror | $1F38 | 1 | An additional busy flag prevents clearing bit 7 when nonzero on the reviewed phase-four path. | `02:E663`, `02:E666`, `02:E66E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5CA` | `44 F6` | `80` | `80:F644` | `80:D005` | Type 0 index $18 points at the local bridge in bank $80. |
| `80:F645` | `04 F1 2A` | encoded | `2A:F104` | `80:F644` | The bridge operand contains the full address $2A:F104. |
| `2A:F11E` | `06 A1 00` | encoded | `00:A106` | `2A:F11D` | Resolve the two scratch outputs before the branch. |
| `2A:F12F` | `CE F4 2A` | encoded | `2A:F4CE` | `2A:F12E` | Prepare the shared request parameters. |
| `2A:F138` | `97 DA 00` | encoded | `00:DA97` | `2A:F137` | First-free allocation in the $1818 effect pool. |
| `00:A10C` | `10 A1` | `00` | `00:A110` | `00:A10B` | The program bank remains zero during the counting call. |
| `2A:F4E6` | `CB E7 02` | encoded | `02:E7CB` | `2A:F4E5` | Common request handler using the scratch parameters. |
| `02:E7CC` | `97 DA 00` | encoded | `00:DA97` | `02:E7CB` | Search for the first request before trying any ID $10 slots. |
| `80:F673` | `2B F7` | `80` | `80:F72B` | `80:D01C` | Short-slot ID $10 at table base $F653 plus $20. |
| `80:F72C` | `C3 EA 03` | encoded | `03:EAC3` | `80:F72B` | Child initialization consumes the subtype that the parent set. |
| `80:CFAE` | `F1 CF` | `80` | `80:CFF1` | `80:CFAD` | Call the parent slot dispatcher within bank $80. |
| `80:F6A7` | `A9 F7` | `80` | `80:F7A9` | `80:D01C` | Local ID $2A selects the controller bridge at table offset $54. |
| `80:F7AA` | `0F E5 02` | encoded | `02:E50F` | `80:F7A9` | Short-slot controller entry. This is independent of the type-zero parent. |
| `03:EB0A` | `38 EB` | `03` | `03:EB38` | `03:EB05` | Companion action two. The subtype no longer selects a handler because setup consumed it. |
| `02:E608` | `42 E6` | `02` | `02:E642` | `02:E601` | Controller phase $04 can release $1F3F bit 7 independently of the ID $10 slots. |
| `02:E643` | `13 E8` | `02` | `02:E813` | `02:E642` | Stage 05 checkpoint 6 takes the special timing branch if the controller reaches phase four. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D001

Read the occupied type 0 slot in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
80:D001   8   8   LDA $0A           ; Load local ID $18 from +$0A.
80:D003   8   8   ASL A             ; Convert the ID to a byte displacement of $30.
80:D004   8   8   TAX
80:D005   8   8   JMP ($F59A,X)     ; Read the program-bank word at $80:F5CA using table $F59A.
```

### 80:F644

Long-call the stage 05 object handler.

```asm
; Source    M   X   Instruction       Interpretation
80:F644   8   8   JSL $2AF104       ; Switch program bank to $2A for the body.
80:F648   8   8   RTS               ; Return to the slot loop. The bridge itself has no width-dependent operands.
```

### 2A:F104

Run setup once and choose between two requests from a flag count.

```asm
; Source    M   X   Instruction       Interpretation
2A:F104   8   8   LDX $01           ; Read the local initialization byte.
2A:F106   8   8   BNE $2A:F177      ; Any nonzero value skips setup and all three slot attempts.
2A:F108   8   8   INC $01           ; Increment before any fallible allocations, preventing retries on later turns.
2A:F10A   8   8   REP #$20          ; Widen A only. X remains a byte for the descending loop.
2A:F10C  16   8   LDX #$5E          ; Start at byte displacement $5E.
2A:F10E  16   8   LDA #$1CE7
2A:F111  16   8   STA $0480,X       ; Fill a 96-byte staging range with a single repeated word.
2A:F114  16   8   DEX               ; Two decrements step to the preceding word.
2A:F115  16   8   DEX
2A:F116  16   8   BPL $2A:F111      ; Include index zero and stop on the negative byte index.
2A:F118  16   8   INC $00A1         ; Increment the full word at $00A1 while A is wide. Carry out of its low byte can affect $00A2.
2A:F11B  16   8   SEP #$20          ; Restore byte A.
2A:F11D   8   8   JSL $00A106       ; Count eight flags using the helper that temporarily selects direct page zero.
2A:F121   8   8   LDA $0001         ; Read the count at absolute $0001 after the original direct page has been restored.
2A:F124   8   8   CMP #$02
2A:F126   8   8   BNE $2A:F12C      ; Only an exact count of two takes the following load.
2A:F128   8   8   LDA #$12
2A:F12A   8   8   BRA $2A:F12E      ; Skip the alternate selection.
```

### 2A:F12C

Choose the alternate request when needed, then attempt three children in descending order.

```asm
; Source    M   X   Instruction       Interpretation
2A:F12C   8   8   LDA #$11          ; All counts except two choose $11.
2A:F12E   8   8   JSL $2AF4CE       ; Both paths submit their selector through the same helper.
2A:F132   8   8   REP #$10          ; Widen both index registers before initializing the child ordinal.
2A:F134   8  16   LDY #$0002        ; Start with ordinal two.
2A:F137   8  16   JSL $00DA97       ; Scan for the first free short slot, preserving Y.
2A:F13B   8  16   BNE $2A:F176      ; Failure ends the loop without rolling back earlier successes.
2A:F13D   8  16   INC $0000,X       ; Set the free slot occupancy byte to one.
2A:F140   8  16   LDA #$10
2A:F142   8  16   STA $000A,X       ; Set the child ID to $10 in this pool.
2A:F145   8  16   LDA #$02
2A:F147   8  16   STA $0002,X       ; Set child +$02 to two.
2A:F14A   8  16   LDA #$30
2A:F14C   8  16   CPY #$0000
2A:F14F   8  16   BNE $2A:F153      ; Ordinals two and one keep $30.
2A:F151   8  16   LDA #$70          ; Ordinal zero substitutes $70.
2A:F153   8  16   STA $0011,X       ; Store child attributes.
2A:F156   8  16   TYA
2A:F157   8  16   CLC
2A:F158   8  16   ADC #$3A          ; Add the ordinal to $3A.
2A:F15A   8  16   STA $000B,X       ; Write child subtypes $3C, $3B and $3A in that order.
2A:F15D   8  16   PHY               ; Preserve the word ordinal on the stack.
2A:F15E   8  16   REP #$21          ; Select word A and clear carry.
2A:F160  16  16   TYA
2A:F161  16  16   ASL A
2A:F162  16  16   ASL A
2A:F163  16  16   TAY               ; Convert the ordinal to a four-byte record offset by doubling twice.
2A:F164  16  16   LDA $E6AE,Y       ; Read a world X word using DBR $06.
2A:F167  16  16   STA $0005,X       ; Set integer X in the new slot.
2A:F16A  16  16   LDA $E6B0,Y       ; Read Y from the adjacent word.
2A:F16D  16  16   STA $0008,X       ; Set integer Y.
2A:F170  16  16   SEP #$20          ; Restore byte A only.
2A:F172   8  16   PLY               ; Restore word Y.
2A:F173   8  16   DEY
2A:F174   8  16   BPL $2A:F137      ; Continue through ordinal zero. Decrement from zero leaves $FFFF.
2A:F176   8  16   RTL               ; Return with byte A and word indexes on either allocation outcome.
```

### 2A:F177

Poll the high bit on every later update.

```asm
; Source    M   X   Instruction       Interpretation
2A:F177   8   8   LDA $1F3F         ; Read the shared flag byte.
2A:F17A   8   8   BMI $2A:F184      ; If bit 7 is set, leave both outputs unchanged.
2A:F17C   8   8   LDA #$80
2A:F17E   8   8   STA $1F36         ; Otherwise overwrite $1F36 with $80.
2A:F181   8   8   STZ $09E6         ; Clear $09E6 as a byte.
2A:F184   8   8   RTL               ; Return without clearing this actor's occupancy or checking the new slots.
```

### 00:A106

Run the counting subroutine against global scratch.

```asm
; Source    M   X   Instruction       Interpretation
00:A106   8   8   PHD               ; Preserve the caller's slot direct page.
00:A107   8   8   PEA $0000
00:A10A   8   8   PLD               ; Set D to zero.
00:A10B   8   8   JSR $A110         ; Accumulate a mask and a count separately.
00:A10E   8   8   PLD               ; Restore the previous D.
00:A10F   8   8   RTL
```

### 2A:F4CE

Package the request without decoding its content.

```asm
; Source    M   X   Instruction       Interpretation
2A:F4CE   8   8   STA $0008         ; Store the selected value in the low byte of scratch $0008.
2A:F4D1   8   8   LDA #$7F
2A:F4D3   8   8   STA $0000         ; Set parameter byte zero.
2A:F4D6   8   8   LDA #$C4
2A:F4D8   8   8   STA $0002         ; Set parameter byte two.
2A:F4DB   8   8   LDA #$80
2A:F4DD   8   8   STA $0004         ; Set parameter byte four.
2A:F4E0   8   8   LDA #$1C
2A:F4E2   8   8   STA $0006         ; Set parameter byte six.
2A:F4E5   8   8   JML $02E7CB       ; Transfer control to the common request service.
```

### 00:DA97

Look for an unused short slot without changing the ordinal in Y.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30          ; Select wide A and indexes.
00:DA99  16  16   LDX #$1818        ; First candidate at $1818.
00:DA9C  16  16   LDA $0000,X       ; Test the first word, not just the occupancy byte.
00:DA9F  16  16   BEQ $00:DAFF      ; Zero enters the shared success exit.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Add the $20-byte slot stride.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; The upper bound $1D18 is exclusive.
00:DAAA  16  16   BCC $00:DA9C      ; Continue through the final base $1CF8.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Return a nonzero flag on exhaustion.
00:DAB0   8  16   RTL
```

### 00:DAFF

Preserve the free slot in X with Z set.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z together. Return byte A and word indices.
00:DB01   8  16   RTL
```

### 00:A110

Derive two separate results from the eight stage flags.

```asm
; Source    M   X   Instruction       Interpretation
00:A110   8   8   STZ $00           ; Clear the packed mask.
00:A112   8   8   STZ $01           ; Clear the count.
00:A114   8   8   LDX #$0E          ; Start at byte offset $0E.
00:A116   8   8   ASL $00           ; Shift once per stage, including missing flags.
00:A118   8   8   BIT $1FBB,X       ; BIT copies the sampled byte's bit 6 into overflow.
00:A11B   8   8   BVC $00:A123      ; A clear bit skips the count and mask updates.
00:A11D   8   8   LDA #$01
00:A11F   8   8   TSB $00           ; Insert one in the low bit.
00:A121   8   8   INC $01           ; Increment the count once for a set bit.
00:A123   8   8   DEX               ; Two decrements skip the intervening byte.
00:A124   8   8   DEX
00:A125   8   8   BPL $00:A116      ; Continue through index zero.
00:A127   8   8   LDA $00
00:A129   8   8   CMP #$FF          ; Compare the packed result with $FF. The object reads the count instead of using this comparison.
00:A12B   8   8   RTS
```

### 02:E7CB

Attempt the controlling short slot before the three companion requests.

```asm
; Source    M   X   Instruction       Interpretation
02:E7CB   8   8   JSL $00DA97       ; Search the same pool used later for ID $10.
02:E7CF   8   8   BNE $02:E80B      ; Allocation failure skips the success-only flag and parameter writes.
02:E7D1   8   8   INC $0000,X       ; Claim the free slot.
02:E7D4   8   8   LDA #$2A
02:E7D6   8   8   STA $000A,X       ; Set local ID $2A.
02:E7D9   8   8   STA $1F4F         ; Publish that ID to $1F4F.
02:E7DC   8   8   LDA $00C1
02:E7DF   8   8   STA $7FCD4B       ; Save the screen-enable mirror.
02:E7E3   8   8   LDA #$04
02:E7E5   8   8   TRB $00C1         ; Clear its bit 2.
02:E7E8   8   8   LDA #$80
02:E7EA   8   8   TSB $1F3F         ; Set bit 7 of the shared gate polled by the parent.
02:E7ED   8   8   LDA $0000
02:E7F0   8   8   STA $0004,X       ; Copy scratch zero to child +$04.
02:E7F3   8   8   LDA $0002
02:E7F6   8   8   STA $0005,X       ; Copy scratch two to +$05.
02:E7F9   8   8   LDA $0004
02:E7FC   8   8   STA $0007,X       ; Copy scratch four to +$07.
02:E7FF   8   8   LDA $0006
02:E802   8   8   STA $0008,X       ; Copy scratch six to +$08.
02:E805   8   8   LDA $0008
02:E808   8   8   STA $0006,X       ; Copy the selected value to +$06.
```

### 80:D008

Dispatch occupied short slots through the family-one word table.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20          ; Select word A before loading the first base.
80:D00A  16   8   LDA #$1818
80:D00D  16   8   TCD               ; Install a slot as the direct page.
80:D00E  16   8   SEP #$30          ; Select byte operands.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip empty entries.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear the previous presentation bit.
80:D018   8   8   LDA $0A           ; Use the local child ID.
80:D01A   8   8   ASL A             ; Double it for word indexing.
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Select one of the family-one bridges.
80:D01F   8   8   REP #$21          ; Prepare address arithmetic.
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020        ; Step by $20 bytes.
80:D025  16   8   CMP #$1D18        ; Bound the scan below $1D18.
80:D028  16   8   BCC $80:D00D      ; Continue if a slot remains.
80:D02A  16   8   SEP #$30          ; Restore byte registers.
80:D02C   8   8   RTS
```

### 80:F72B

Resolve the three companion slots to their shared handler.

```asm
; Source    M   X   Instruction       Interpretation
80:F72B   8   8   JSL $03EAC3       ; The program switches to bank $03 for these three local IDs.
80:F72F   8   8   RTS
```

### 02:E80B

Complete the controller request on either allocation result.

```asm
; Source    M   X   Instruction       Interpretation
02:E80B   8  16   SEP #$10          ; Restore byte indices.
02:E80D   8   8   LDA #$01
02:E80F   8   8   TRB $1F3F         ; Clear only bit zero of $1F3F. Failure does not actively clear bit 7.
02:E812   8   8   RTL
```

### 80:CFA1

Scan the normal type-zero range at $30-byte spacing.

```asm
; Source    M   X   Instruction       Interpretation
80:CFA1   8   8   REP #$20          ; Widen A for the starting direct-page address.
80:CFA3  16   8   LDA #$1518
80:CFA6  16   8   TCD               ; Set D to the current slot.
80:CFA7  16   8   SEP #$30          ; Use byte A and indexes.
80:CFA9   8   8   LDA $00
80:CFAB   8   8   BEQ $80:CFB0      ; Skip an unoccupied entry.
80:CFAD   8   8   JSR $CFF1         ; Save position and dispatch the populated slot.
80:CFB0   8   8   LDA $1F28
80:CFB3   8   8   BNE $80:CFDE      ; A nonzero mode byte changes the remaining scan path.
80:CFB5   8   8   REP #$21          ; Clear carry and widen only A, allowing the previous child loop to have returned word indices.
80:CFB7  16   8   TDC
80:CFB8  16   8   ADC #$0030        ; Step to the next $30-byte slot.
80:CFBB  16   8   CMP #$1818        ; Bound the scan below $1818.
80:CFBE  16   8   BCC $80:CFA6      ; Loop and restore byte widths before the next occupancy test.
80:CFC0  16   8   SEP #$30          ; Restore byte widths at the end.
80:CFC2   8   8   RTS
```

### 80:CFF1

Save integer position and drop the old submission bit before parent dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:CFF1   8   8   REP #$20          ; Widen A for two word copies.
80:CFF3  16   8   LDA $05
80:CFF5  16   8   STA $22           ; Save X.
80:CFF7  16   8   LDA $08
80:CFF9  16   8   STA $24           ; Save Y.
80:CFFB  16   8   SEP #$20          ; Narrow A again.
80:CFFD   8   8   LDA #$80
80:CFFF   8   8   TRB $0E           ; Clear the preceding submission bit.
```

### 80:F7A9

Resolve the first allocated actor.

```asm
; Source    M   X   Instruction       Interpretation
80:F7A9   8   8   JSL $02E50F       ; Call the routine that processes ID $2A.
80:F7AD   8   8   RTS
```

### 02:E50F

Separate initialization from a continuing request.

```asm
; Source    M   X   Instruction       Interpretation
02:E50F   8   8   LDX $01           ; Load the short-slot initialization state.
02:E511   8   8   BEQ $02:E516      ; Zero enters setup.
02:E513   8   8   JMP $E5FF         ; Otherwise jump to the active handler.
```

### 03:EAC3

ID $10 consumes the subtype only on setup.

```asm
; Source    M   X   Instruction       Interpretation
03:EAC3   8   8   LDA $01
03:EAC5   8   8   BNE $03:EB03      ; A nonzero lifetime goes to the action table.
03:EAC7   8   8   INC $01           ; Initialize once.
03:EAC9   8   8   LDA $0B           ; Read the subtype that the parent supplied.
03:EACB   8   8   STZ $0B           ; Clear the slot byte after reading it.
03:EACD   8   8   ASL A             ; Two byte shifts multiply the ordinal by four.
03:EACE   8   8   ASL A
03:EACF   8   8   TAY
03:EAD0   8   8   LDA $E7EF,Y       ; With $3C, $3B and $3A this selects four-byte records at $06:E8DF, $06:E8DB and $06:E8D7 respectively.
03:EAD3   8   8   TAX
03:EAD4   8   8   LDA #$02
03:EAD6   8   8   STA $7F82FE       ; Set the shared status byte.
03:EADA   8   8   LDA $7F8200,X
03:EADE   8   8   STA $18           ; Store the resolved slot attribute.
03:EAE0   8   8   LDA $11
03:EAE2   8   8   BIT #$0E
03:EAE4   8   8   BNE $03:EAF2      ; Parent values $30 and $70 have bits 1 through 3 clear. These requests use the merge path.
03:EAE6   8   8   AND #$70
03:EAE8   8   8   STA $11           ; Preserve the upper attribute bits.
03:EAEA   8   8   LDA $7F8300,X
03:EAEE   8   8   AND #$0F
03:EAF0   8   8   TSB $11           ; Merge the selected low bits.
03:EAF2   8   8   LDA $E7F2,Y
03:EAF5   8   8   STA $12           ; Copy the last record byte.
03:EAF7   8   8   LDA $E7F0,Y
03:EAFA   8   8   STA $16           ; Copy the second record byte.
03:EAFC   8   8   LDA $E7F1,Y
03:EAFF   8   8   JML $08C690       ; Tail-call the common initialization helper.
```

### 03:EB03

Resolve the action assigned to each companion.

```asm
; Source    M   X   Instruction       Interpretation
03:EB03   8   8   LDX $02           ; Reuse the action byte set by the parent.
03:EB05   8   8   JMP ($EB08,X)     ; Byte offset two selects the second word in program bank $03.
```

### 03:EB38

Companions wait on a local marker, independently of the parent gate.

```asm
; Source    M   X   Instruction       Interpretation
03:EB38   8   8   LDA $0F
03:EB3A   8   8   BMI $03:EB40      ; A set sign bit bypasses animation advance.
03:EB3C   8   8   JSL $08C673       ; Otherwise run one advance.
03:EB40   8   8   JML $00D859       ; Both branches submit the slot.
```

### 02:E5FF

The active ID $2A controller indexes a phase table.

```asm
; Source    M   X   Instruction       Interpretation
02:E5FF   8   8   LDX $02           ; Read the controller's phase.
02:E601   8   8   JMP ($E604,X)     ; Offset four selects a path that can clear the parent's gate.
```

### 02:E642

Test the controller's release conditions in phase four.

```asm
; Source    M   X   Instruction       Interpretation
02:E642   8   8   JSR $E813         ; Check the stage and checkpoint special cases.
02:E645   8   8   BEQ $02:E663      ; A match bypasses the pair of local countdowns.
02:E647   8   8   STZ $0000         ; Count nonzero counters at entry.
02:E64A   8   8   LDA $1A
02:E64C   8   8   BEQ $02:E653      ; Skip counter A if already zero.
02:E64E   8   8   INC $0000         ; Count the active counter before decrementing it.
02:E651   8   8   DEC $1A           ; Decrement +$1A.
02:E653   8   8   LDA $1B
02:E655   8   8   BEQ $02:E65C      ; Skip counter B when zero.
02:E657   8   8   INC $0000         ; Count B before the decrement.
02:E65A   8   8   DEC $1B           ; Decrement +$1B.
02:E65C   8   8   LDA $0000
02:E65F   8   8   CMP #$01
02:E661   8   8   BNE $02:E6B2      ; Outside the special cases only a pre-decrement count of one falls through.
02:E663   8   8   LDA $1F38
02:E666   8   8   BNE $02:E6B5      ; Nonzero $1F38 prevents release on this path.
02:E668   8   8   LDA #$06
02:E66A   8   8   STA $02           ; Select phase six.
02:E66C   8   8   LDA #$80
02:E66E   8   8   TRB $1F3F         ; Clear bit 7 of the parent's polled byte.
```

### 02:E813

Return Z for the controller's special-case test.

```asm
; Source    M   X   Instruction       Interpretation
02:E813   8   8   LDA $1FAD         ; Read stage number.
02:E816   8   8   BEQ $02:E821      ; Zero returns with Z set.
02:E818   8   8   CMP #$05
02:E81A   8   8   BNE $02:E821      ; Stages other than zero and five return with Z clear.
02:E81C   8   8   LDA $1FB4         ; Read the checkpoint only for stage 05.
02:E81F   8   8   CMP #$06          ; Only checkpoint six sets Z here.
02:E821   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel`
- `docs/parity/native-code/x2/x2-actor-barrier-attacker.md`
- `docs/parity/native-code/x2/x2-actor-installer.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`

## Open questions

- The native event survives in the package. The two exported entities found at its coordinates are palette triggers matching separate type 1 events 2 and 3. No dedicated binding for type 0 event 4 was established.
- No activation or scene trace was run. The controller's phase-four release branch is confirmed, but its entire progression and the scene that reaches the placement are not established by the placement itself. Other writers can change the shared gate. The request payloads and visible output were not examined.
- If the initial ID $2A reservation fails, its success-only set of bit 7 is skipped. The request epilogue clears only bit zero. A stale high bit could still keep the parent waiting. No retry is present in the parent.
