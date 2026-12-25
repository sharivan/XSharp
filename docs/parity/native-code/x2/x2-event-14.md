# X2 — Unplaced Wire Sponge constructor and enemy pool reset

X2 USA, headerless SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The only type 2 directory entry for $01:FCF4 is ID $14. No such marker occurs among the 529 type 2 records parsed from all 13 ROM streams and checked against the packages. The first dispatch of a zero-state slot advances its state and clears selected words in all 15 enemy records. A later nonzero-state dispatch requests the first free enemy slot, activates ID $23, copies the entire event parameter and writes integer Y=$04A0 only when that parameter is nonzero. The event retires immediately without releasing a linked camera claim. Enemy $23 resolves to Wire Sponge. The two actual type 3 placements in stages 2 and 12 are independent of this unplaced constructor.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 directory | $80:F838 | 70 | 35 little-endian program-bank words. Index $14 uses byte offset $28 at $80:F860. Bank $00 mirrors the directory and veneer. | `00:D06E`, `00:D08F`, `80:F8DA` |
| Low WRAM | $1F2A | 1 | Zero selects ordinary type 2 processing. Nonzero selects the restricted pass. | `00:CF3C`, `00:CF3F` |
| Low WRAM | $1D18 | 256 | 16 event records at stride $10. Their possible bases run through $1E08. | `00:DACD`, `00:DAD7`, `00:DADB`, `00:D074`, `00:D077` |
| Type 2 direct page | +$00 | 1 | Ordinary pass requires a nonzero byte. Restricted pass requires bit 7. Camera admission sets one on an empty slot. | `00:DD8B`, `00:D066`, `00:D087`, `00:DB5E` |
| Type 2 direct page | +$01 | 1 | Zero requests enemy reset. Every nonzero value requests construction on that dispatch. The zero-state path increments this byte once. | `01:FCF4`, `01:FCF6`, `01:FCF8`, `00:DB5E` |
| Type 2 direct page | +$0A | 1 | Source selector byte. Value $14 selects the constructor. | `00:DD75`, `00:D06A`, `00:D08B` |
| Type 2 direct page | +$0B | 1 | Unmasked source parameter. All eight bits pass to enemy +$0B. Any nonzero value also requests the same integer Y store. | `00:DD7B`, `01:FD0A`, `01:FD0C`, `01:FD0F` |
| Type 2 direct page | +$0C | 2 | Little-endian pointer into the five-byte row array in bank $7E. The direct cleanup omits the linked-row clear. | `00:DD92`, `01:FD1B` |
| Camera row in bank $7E | +$00 | 1 | A nonzero byte skips allocation. Successful admission claims this row with one. | `00:DD34`, `00:DD39`, `00:DD60` |
| Camera row in bank $7E | +$03 | 2 | Little-endian address of a seven-byte source record in bank $29. | `00:DD3D`, `00:DD3F`, `00:DD47` |
| Source record in bank $29 | +$03 | 2 | ID followed by parameter. Type is separately selected from the low nibble at source offset zero. | `00:DD4C`, `00:DD72`, `00:DD78` |
| Low WRAM | $0D18 | 960 | 15 enemy records at stride $40. Last base $1098. Exclusive end $10D8 is also the failure index. | `08:DDF8`, `08:DE09`, `08:DE0D`, `00:DAE7`, `00:DAF5` |
| Enemy record | +$00 | 2 | Status and routine are a combined free-word test. Reset clears both. On allocation the constructor increments only status. | `08:DDFB`, `00:DAEA`, `01:FD02`, `04:9A29` |
| Enemy record | +$02 | 2 | Initial body state and adjacent state byte, both cleared on the reset pass. | `08:DDFE`, `04:9A35`, `04:9A50` |
| Enemy record | +$08 | 2 | Integer Y. Source parameter zero leaves this word alone. Other values initially select $04A0. Later boss initialization can overwrite it. | `01:FD16`, `00:D217`, `04:9AE1` |
| Enemy record | +$0A | 1 | Native child ID $23 dispatches through the enemy word at $00:FBD4. | `01:FD07`, `00:D221`, `00:D225` |
| Enemy record | +$0B | 1 | Exact copy of the event argument. The demonstrated stage comparison uses the global stage instead. | `01:FD0C`, `08:E2DF` |
| Enemy record | +$0E | 2 | Cleared as a word by the reset. Dispatch separately clears the high submission bit of its first byte. | `08:DE04`, `00:D21F` |
| Enemy record | +$27 | 2 | Unaligned reset spans bytes $27 and $28 of every enemy record. | `08:DE01` |
| Low WRAM | $1F27 | 1 | Selects the normal or restricted enemy pass independently from $1F2A. | `00:D1D0`, `00:D1FE` |
| Low WRAM | $1FAD | 1 | Stage ID. Equality to $0C selects the rematch branch and later the 192-pixel horizontal offset. | `08:E2DF`, `08:E2E2`, `04:9AC2` |
| Low WRAM | $1FC5 | 1 | Bit 6 controls the ordinary cleared-stage branch for enemy $23. | `04:9A46`, `04:9A49` |
| Low WRAM | $1E5D | 2 | Integer camera X. Page bits $1F00 are used before adding the 208 or 192 pixel boss offset. | `04:9ACF`, `04:9AD2`, `04:9AD9` |
| Low WRAM | $1E60 | 2 | Integer camera Y. The boss copies page bits $1F00 into its integer Y word. | `04:9ADB`, `04:9ADE`, `04:9AE1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CF42` | `7F D0` | `00` | `00:D07F` | `00:CF41` | Restricted event pass. |
| `00:CF47` | `5E D0` | `00` | `00:D05E` | `00:CF46` | Ordinary event pass. |
| `00:F860` | `DA F8` | `00` | `00:F8DA` | `00:D06E` | Type 2 ID $14 indexed by the ordinary pass. The inventory mirror at $80:F860 contains the same word and selects $80:F8DA. |
| `00:F860` | `DA F8` | `00` | `00:F8DA` | `00:D08F` | The restricted pass reads the identical program-bank word. |
| `80:F8DB` | `F4 FC 01` | encoded | `01:FCF4` | `80:F8DA` | The sole directory veneer for this constructor. |
| `01:FCFB` | `F6 DD 08` | encoded | `08:DDF6` | `01:FCFA` | First dispatch tail-call to the enemy reset. |
| `01:FCFF` | `E5 DA 00` | encoded | `00:DAE5` | `01:FCFE` | Second dispatch requests the first free enemy record. |
| `01:FD1C` | `5C DB 00` | encoded | `00:DB5C` | `01:FD1B` | Bypass linked-row release and clear the local event record. |
| `00:DD1F` | `B3 DD` | `00` | `00:DDB3` | `00:DD1E` | Leave the scan when the row pointers match. |
| `00:DD52` | `70 DA 00` | encoded | `00:DA70` | `00:DD51` | A possible camera admission uses the generic allocator. |
| `00:DA79` | `CB DA` | `00` | `00:DACB` | `00:DA72` | Type 2 selects the third 16-bit allocator word. |
| `00:DDB1` | `34 DD` | `00` | `00:DD34` | `00:DDB0` | Repeat the indexed status test for another Y hit. |
| `00:D1CE` | `11 D2` | `00` | `00:D211` | `00:D1CD` | Ordinary enemy update with coordinate backup. |
| `00:D1F2` | `1B D2` | `00` | `00:D21B` | `00:D1F1` | Negative-status enemy update without coordinate backup. |
| `00:D1FB` | `34 D8 00` | encoded | `00:D834` | `00:D1FA` | Existing display submission for an alternate-pass actor. |
| `00:FBD4` | `0D FD` | `00` | `00:FD0D` | `00:D225` | Enemy ID $23 selects byte offset $46 into the program-bank directory at $FB8E. |
| `00:FD0E` | `29 9A 04` | encoded | `04:9A29` | `00:FD0D` | The enemy stub calls Wire Sponge's controller. |
| `04:9A2F` | `35 9A` | `04` | `04:9A35` | `04:9A2B` | Routine offset zero selects the entry substate table. |
| `04:9A3A` | `40 9A` | `04` | `04:9A40` | `04:9A37` | Initial substate offset zero checks the current stage. |
| `04:9A3C` | `78 9A` | `04` | `04:9A78` | `04:9A37` | Substate offset two selects the loading gate. |
| `04:9A41` | `DF E2 08` | encoded | `08:E2DF` | `04:9A40` | Compare the current stage to $0C. |
| `04:9A4C` | `35 A7` | `04` | `04:A735` | `04:9A4B` | Cleared ordinary encounter path. |
| `04:9A53` | `DD DC 08` | encoded | `08:DCDD` | `04:9A52` | Helper acting on player flags during entry. |
| `04:9A7E` | `22 DA 00` | encoded | `00:DA22` | `04:9A7D` | Common initialization after the loading gate. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CF3C

Select the type 2 pass after the small-actor work.

```asm
; Source    M   X   Instruction       Interpretation
00:CF3C   8   8   LDX $1F2A         ; Read the byte controlling the type 2 pass.
00:CF3F   8   8   BEQ $00:CF46      ; Zero selects ordinary scanning.
00:CF41   8   8   JSR $D07F         ; Nonzero selects the negative-status pass.
00:CF44   8   8   BRA $00:CF49      ; Both paths continue with the next group.
```

### 00:CF46

Run ordinary type 2 events when the gate is clear.

```asm
; Source    M   X   Instruction       Interpretation
00:CF46   8   8   JSR $D05E         ; The enemy pass at $00:CEE4..CEEE precedes this call in the same update sequence.
00:CF49   8   8   JSR $CF80         ; Continue after either type 2 pass.
```

### 00:D05E

Visit the 16 ordinary type 2 slots.

```asm
; Source    M   X   Instruction       Interpretation
00:D05E   8   8   REP #$20
00:D060  16   8   LDA #$1D18        ; Start at $1D18.
00:D063  16   8   TCD               ; Install this slot as direct page.
00:D064  16   8   SEP #$30          ; Set 8-bit A and indexes before dispatch.
00:D066   8   8   LDA $00
00:D068   8   8   BEQ $00:D071      ; Skip status zero. Ordinary camera admission gives qualifying status $01.
00:D06A   8   8   LDA $0A
00:D06C   8   8   ASL A             ; Double the ID for a directory of words.
00:D06D   8   8   TAX
00:D06E   8   8   JSR ($F838,X)     ; ID $14 uses byte offset $28 and the word at $00:F860, mirrored at $80:F860.
00:D071   8   8   REP #$21
00:D073  16   8   TDC
00:D074  16   8   ADC #$0010        ; Advance by $10 bytes.
00:D077  16   8   CMP #$1E18
00:D07A  16   8   BCC $00:D063      ; Repeat below $1E18. Last record at $1E08.
00:D07C  16   8   SEP #$30
00:D07E   8   8   RTS
```

### 00:D07F

Restrict dispatch to slots with status bit 7 set.

```asm
; Source    M   X   Instruction       Interpretation
00:D07F   8   8   REP #$20
00:D081  16   8   LDA #$1D18
00:D084  16   8   TCD               ; Use the same direct-page layout.
00:D085  16   8   SEP #$30          ; Both widths become 8 bits.
00:D087   8   8   LDA $00
00:D089   8   8   BPL $00:D092      ; Skip all nonnegative bytes, including $01.
00:D08B   8   8   LDA $0A
00:D08D   8   8   ASL A
00:D08E   8   8   TAX
00:D08F   8   8   JSR ($F838,X)     ; The same ID lookup applies to admitted records.
00:D092   8   8   REP #$21
00:D094  16   8   TDC
00:D095  16   8   ADC #$0010        ; Advance by one 16-byte record.
00:D098  16   8   CMP #$1E18
00:D09B  16   8   BCC $00:D084      ; Repeat through the same last slot.
00:D09D  16   8   SEP #$30
00:D09F   8   8   RTS
```

### 80:F8DA

Bridge the directory word to the long handler.

```asm
; Source    M   X   Instruction       Interpretation
80:F8DA   8   8   JSL $01FCF4       ; The inventory uses bank $80. Bank $00 mirrors this veneer. It is the only match across all 35 entries.
80:F8DE   8   8   RTS               ; The tail-called helpers return via RTL. RTS then returns to the slot iterator.
```

### 01:FCF4

First dispatch clears enemy headers and leaves the event active.

```asm
; Source    M   X   Instruction       Interpretation
01:FCF4   8   8   LDX $01           ; Read the event state with the 8-bit index mode set by the iterator.
01:FCF6   8   8   BNE $01:FCFE      ; Every nonzero state enters allocation. No comparison against one.
01:FCF8   8   8   INC $01           ; Advance the event state from zero to one before the reset.
01:FCFA   8   8   JML $08DDF6       ; Tail-call the enemy reset. The event belongs to another pool and survives. No child is requested yet.
```

### 08:DDF6

Clear four words per enemy without erasing each full record.

```asm
; Source    M   X   Instruction       Interpretation
08:DDF6   8   8   REP #$30          ; Use 16-bit A and indexes throughout the loop.
08:DDF8  16  16   LDX #$0D18        ; First enemy slot at $0D18.
08:DDFB  16  16   STZ $0000,X       ; Clear active and routine together.
08:DDFE  16  16   STZ $0002,X       ; Clear state bytes at offsets $02 and $03.
08:DE01  16  16   STZ $0027,X       ; This unaligned word spans offsets $27 and $28.
08:DE04  16  16   STZ $000E,X       ; Clear the word at $0E. Coordinates, ID, parameter and source link remain untouched.
08:DE07  16  16   TXA
08:DE08  16  16   CLC
08:DE09  16  16   ADC #$0040        ; Advance 64 bytes.
08:DE0C  16  16   TAX
08:DE0D  16  16   CMP #$10D8
08:DE10  16  16   BCC $08:DDFB      ; The exclusive upper bound $10D8 yields 15 records ending at $1098.
08:DE12  16  16   SEP #$30          ; Restore byte widths before returning to the event veneer.
08:DE14   8   8   RTL
```

### 01:FCFE

Nonzero event state requests an enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
01:FCFE   8   8   JSL $00DAE5       ; The allocator returns byte A and word X. No branch consumes its result flag before the indexed increment.
```

### 00:DAE5

Find a zero leading word in the enemy pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30          ; Widen A and indexes.
00:DAE7  16  16   LDX #$0D18        ; Begin at the same pool base cleared on the previous dispatch.
00:DAEA  16  16   LDA $0000,X       ; Read both the occupied and routine bytes.
00:DAED  16  16   BEQ $00:DAFF      ; A zero word selects the shared success exit, leaving X at the chosen address.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Step over one enemy record.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA      ; Continue while X remains below $10D8.
00:DAFA  16  16   SEP #$20          ; On exhaustion A becomes 8 bits and X stays at $10D8 in word mode.
00:DAFC   8  16   LDA #$01          ; Return one with Z clear. The constructor ignores that failure indication.
00:DAFE   8  16   RTL
```

### 00:DAFF

Return success with a word index.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z while keeping X at 16 bits. Both event and enemy searches share this exit.
00:DB01   8  16   RTL               ; Return with byte A and a 16-bit slot address.
```

### 01:FD02

Activate enemy $23 and forward the event argument.

```asm
; Source    M   X   Instruction       Interpretation
01:FD02   8  16   INC $0000,X       ; Increment the low status byte at X. On success zero becomes one. On failure X would already equal $10D8.
01:FD05   8  16   LDA #$23
01:FD07   8  16   STA $000A,X       ; Assign enemy ID $23.
01:FD0A   8  16   LDA $0B           ; Read the type 2 parameter as a full byte.
01:FD0C   8  16   STA $000B,X       ; Copy unchanged to the child parameter. STA preserves Z from the load.
01:FD0F   8  16   BEQ $01:FD19      ; A zero parameter skips the Y store. No constructor instruction writes X position or a position fraction.
```

### 01:FD11

Optionally seed integer Y.

```asm
; Source    M   X   Instruction       Interpretation
01:FD11   8  16   REP #$20          ; Widen A while keeping the 16-bit slot index.
01:FD13  16  16   LDA #$04A0        ; All nonzero arguments select the same 1184-pixel value.
01:FD16  16  16   STA $0008,X       ; Write only the integer Y word. The preceding fractional byte survives.
```

### 01:FD19

Finish the event immediately after the child writes.

```asm
; Source    M   X   Instruction       Interpretation
01:FD19  16  16   SEP #$30          ; The zero-parameter path arrives with byte A. The illustrated nonzero path arrives with word A. Both leave with byte A and indexes.
01:FD1B   8   8   JML $00DB5C       ; Jump directly to local slot cleanup, bypassing the linked-row clear at $00:DB58.
```

### 00:DB5C

Retire the event's local slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20          ; The event still owns direct page. Indexed writes to the enemy did not change D.
00:DB5E  16   8   STZ $00           ; Zero status and state together.
00:DB60  16   8   STZ $02           ; Zero the bytes at offsets $02 and $03.
00:DB62  16   8   STZ $0E           ; Zero the last word of the event. Its source link at +$0C is untouched.
00:DB64  16   8   SEP #$20          ; Return with byte A to the long-call veneer.
00:DB66   8   8   RTL
```

### 00:DD15

Check the active source column before a possible camera admission.

```asm
; Source    M   X   Instruction       Interpretation
00:DD15  16  16   LDY #$0001        ; The camera reader has 16-bit A and indexes and DB $7E. Offset one selects the row's Y word.
00:DD18  16  16   LDA $14
00:DD1A  16  16   CMP $10
00:DD1C  16  16   BNE $00:DD21      ; Different row and end pointers permit a range test.
00:DD1E  16  16   JMP $DDB3         ; An empty interval returns to the scanner.
```

### 00:DD21

Look for the first qualifying Y.

```asm
; Source    M   X   Instruction       Interpretation
00:DD21  16  16   LDA ($14),Y
00:DD23  16  16   SEC
00:DD24  16  16   SBC $02           ; Compute the 16-bit difference from the lower Y bound.
00:DD26  16  16   CMP $04
00:DD28  16  16   BCC $00:DD34      ; Unsigned difference below the span selects this row.
00:DD2A  16  16   LDA $14
00:DD2C  16  16   CLC
00:DD2D  16  16   ADC #$0005        ; Otherwise advance by five bytes per indexed row.
00:DD30  16  16   STA $14
00:DD32  16  16   BRA $00:DD1A      ; Repeat the end check before another read.
```

### 00:DD34

Resolve an unclaimed row into a typed slot request.

```asm
; Source    M   X   Instruction       Interpretation
00:DD34  16  16   LDA ($14)
00:DD36  16  16   AND #$00FF
00:DD39  16  16   BNE $00:DD98      ; Skip any nonzero status without allocating.
00:DD3B  16  16   INY
00:DD3C  16  16   INY
00:DD3D  16  16   LDA ($14),Y       ; Y advanced from 1 to 3 for the ROM link.
00:DD3F  16  16   STA $18           ; Save the 16-bit source address for the bank $29 read.
00:DD41  16  16   PHB
00:DD42  16  16   SEP #$20
00:DD44   8  16   LDA #$29
00:DD46   8  16   PHA
00:DD47   8  16   PLB               ; DB now selects bank $29.
00:DD48   8  16   REP #$20
00:DD4A  16  16   LDA ($18)
00:DD4C  16  16   AND #$000F        ; Use only the low nibble of the first source byte.
00:DD4F  16  16   ASL A             ; Multiply the type by two for the allocator word table.
00:DD50  16  16   TAX
00:DD51  16  16   JSL $00DA70       ; Call the shared allocator. Its return switches to byte A with word indexes.
```

### 00:DA70

Dispatch a request by its already doubled type.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30
00:DA72  16  16   JMP ($DA75,X)     ; Type 2 uses entry $00:DA79. The camera reader passes X=$0004.
```

### 00:DACB

Allocate one 16-byte event slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DACB  16  16   REP #$30
00:DACD  16  16   LDX #$1D18        ; Start at $1D18, outside the enemy reset interval.
00:DAD0  16  16   LDA $0000,X
00:DAD3  16  16   BEQ $00:DAFF      ; A zero first word reaches the shared success return at $00:DAFF.
00:DAD5  16  16   TXA
00:DAD6  16  16   CLC
00:DAD7  16  16   ADC #$0010        ; Increment by 16 bytes.
00:DADA  16  16   TAX
00:DADB  16  16   CPX #$1E18
00:DADE  16  16   BCC $00:DAD0      ; Try all records below $1E18.
00:DAE0  16  16   SEP #$20
00:DAE2   8  16   LDA #$01          ; Failure returns one with Z clear. The camera reader skips this row.
00:DAE4   8  16   RTL
```

### 00:DD55

Claim a row and copy ID and parameter without modification.

```asm
; Source    M   X   Instruction       Interpretation
00:DD55   8  16   BNE $00:DD95      ; Unlike the child allocation at $01:FCFE this site tests the failure result.
00:DD57   8  16   SEP #$20
00:DD59   8  16   PHB
00:DD5A   8  16   LDA #$7E
00:DD5C   8  16   PHA
00:DD5D   8  16   PLB               ; Temporarily select DB $7E for the status write.
00:DD5E   8  16   LDA #$01
00:DD60   8  16   STA ($14)         ; Mark the linked row claimed with value one.
00:DD62   8  16   PLB               ; Restore source bank $29. Its low-memory mirror exposes the local slot.
00:DD63   8  16   LDY #$0001
00:DD66   8  16   LDA ($18),Y
00:DD68   8  16   INY
00:DD69   8  16   STA $0008,X       ; Copy low Y.
00:DD6C   8  16   LDA ($18),Y
00:DD6E   8  16   INY
00:DD6F   8  16   STA $0009,X       ; Copy high Y.
00:DD72   8  16   LDA ($18),Y
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; Copy the selector at ROM row +$03 into event +$0A.
00:DD78   8  16   LDA ($18),Y
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; Copy source +$04 into event +$0B with no masking.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X       ; Copy low X.
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Retain five high X bits and exclude packed flags.
00:DD88   8  16   STA $0006,X
00:DD8B   8  16   INC $0000,X       ; Activate the zero first word by incrementing its low byte.
00:DD8E   8  16   REP #$20
00:DD90  16  16   LDA $14
00:DD92  16  16   STA $000C,X       ; Link this event to the indexed row. Its cleanup skips rearming that row.
```

### 00:DD95

Advance through the remaining Y-sorted entries.

```asm
; Source    M   X   Instruction       Interpretation
00:DD95  16  16   REP #$20          ; A failed allocation arrives with byte A. Success already widened A. Both converge here.
00:DD97  16  16   PLB               ; Restore DB $7E.
00:DD98  16  16   LDA $14
00:DD9A  16  16   CLC
00:DD9B  16  16   ADC #$0005        ; Advance to the next five-byte row.
00:DD9E  16  16   STA $14
00:DDA0  16  16   CMP $10
00:DDA2  16  16   BEQ $00:DDB3      ; The exclusive end exits the scan.
00:DDA4  16  16   LDY #$0001
00:DDA7  16  16   LDA ($14),Y
00:DDA9  16  16   SEC
00:DDAA  16  16   SBC $02
00:DDAC  16  16   CMP $04
00:DDAE  16  16   BCS $00:DDB3      ; After the first in-range row, stop on the first later Y miss.
00:DDB0  16  16   JMP $DD34         ; Another in-range row repeats the claim test.
```

### 00:DDB3

Return from the column scan.

```asm
; Source    M   X   Instruction       Interpretation
00:DDB3  16  16   PLB               ; Restore the bank saved by the reader.
00:DDB4  16  16   RTS
```

### 00:D211

Resolve the child ID through the ordinary enemy dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Save integer X before updating the enemy.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Save integer Y, which can still contain the provisional constructor value.
00:D21B  16   8   SEP #$20          ; The normal entry has word A. The alternate entry may already have byte A. Both select byte A here.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear the high submission bit.
00:D221   8   8   LDA $0A           ; Read enemy ID $23 from the activated record.
00:D223   8   8   ASL A             ; Double $23 to get byte offset $46.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Resolve $00:FB8E + $46 through the enemy directory, separate from type 2.
```

### 00:FD0D

Verify the enemy $23 veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FD0D   8   8   JSL $049A29       ; This bank $00 stub calls Wire Sponge. The same low address in bank $01 belongs to the constructor.
00:FD11   8   8   RTS               ; The outer enemy iterator regains control.
```

### 04:9A29

Follow Wire Sponge's initial routine word.

```asm
; Source    M   X   Instruction       Interpretation
04:9A29   8   8   LDX $01           ; A slot cleared by the initial reset normally starts with routine zero.
04:9A2B   8   8   JSR ($9A2F,X)     ; Offset zero selects $04:9A35.
04:9A2E   8   8   RTL
```

### 04:9A35

Select the initial body substate.

```asm
; Source    M   X   Instruction       Interpretation
04:9A35   8   8   LDX $02           ; The reset also zeroed +$02 for an untouched slot.
04:9A37   8   8   JMP ($9A3A,X)     ; Offset zero enters $04:9A40. Offset two enters the loading state.
```

### 04:9A40

Establish the actual stage gate.

```asm
; Source    M   X   Instruction       Interpretation
04:9A40   8   8   JSL $08E2DF       ; Test the global stage independent of the copied event parameter.
04:9A44   8   8   BEQ $04:9A4E      ; Stage 12 bypasses the ordinary clear-bit test.
04:9A46   8   8   BIT $1FC5
04:9A49   8   8   BVC $04:9A4E      ; Other stages also continue when bit 6 at $1FC5 is clear.
04:9A4B   8   8   JMP $A735         ; A set ordinary clear flag branches to the completion path.
```

### 08:E2DF

Compare the current stage to decimal 12.

```asm
; Source    M   X   Instruction       Interpretation
08:E2DF   8   8   LDA $1FAD         ; Read the stage byte.
08:E2E2   8   8   CMP #$0C          ; Z indicates the rematch stage. No read of +$0B occurs.
08:E2E4   8   8   RTL
```

### 04:9A4E

Advance a continuing boss to loading.

```asm
; Source    M   X   Instruction       Interpretation
04:9A4E   8   8   LDA #$02
04:9A50   8   8   STA $02           ; Set substate $02 for the loading entry.
04:9A52   8   8   JSL $08DCDD       ; Run the player-facing setup helper. The intervening presentation work is outside this constructor review.
```

### 04:9A78

Wait for the loading gate before coordinate initialization.

```asm
; Source    M   X   Instruction       Interpretation
04:9A78   8   8   LDA $0040
04:9A7B   8   8   BNE $04:9A77      ; A nonzero gate returns at $04:9A77 without reaching the coordinate stores.
04:9A7D   8   8   JSL $00DA22       ; Invoke common initialization when the gate clears.
04:9A81   8   8   STZ $01           ; Return routine to zero.
04:9A83   8   8   LDA #$04
04:9A85   8   8   STA $02           ; Set body substate $04.
04:9A87   8   8   STZ $03
```

### 04:9ABD

Check which coordinates eventually replace the provisional Y.

```asm
; Source    M   X   Instruction       Interpretation
04:9ABD   8   8   REP #$21          ; This later segment runs on the loading continuation with byte indexes. REP widens A and clears carry.
04:9ABF  16   8   LDA #$00D0
04:9AC2  16   8   LDX $1FAD
04:9AC5  16   8   CPX #$0C          ; The active stage selects the offset, independent of the event argument.
04:9AC7  16   8   BNE $04:9ACC      ; Ordinary stage uses 208 pixels. Stage 12 selects 192.
04:9AC9  16   8   LDA #$00C0
04:9ACC  16   8   STA $0000         ; Store that offset in absolute scratch.
04:9ACF  16   8   LDA $1E5D
04:9AD2  16   8   AND #$1F00        ; Mask camera X to its $1F00 page bits.
04:9AD5  16   8   CLC
04:9AD6  16   8   ADC $0000
04:9AD9  16   8   STA $05           ; Store the masked X plus the stage-specific offset.
04:9ADB  16   8   LDA $1E60
04:9ADE  16   8   AND #$1F00
04:9AE1  16   8   STA $08           ; Replace integer Y with camera Y masked by $1F00. This can supersede the constructor's $04A0.
04:9AE3  16   8   STZ $1A           ; Clear X velocity.
04:9AE5  16   8   STZ $1C           ; Clear Y velocity.
```

### 04:9A77

Shared initial-state return.

```asm
; Source    M   X   Instruction       Interpretation
04:9A77   8   8   RTS               ; The loading gate can return without initializing coordinates.
```

### 00:D1C1

Schedule enemy updates independently from the event pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; Start with the first enemy record.
00:D1C6  16   8   TCD               ; Select each record as direct page.
00:D1C7  16   8   SEP #$30
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Skip the cleared records. A successful constructor sets the first byte to one.
00:D1CD   8   8   JSR $D211         ; Call the enemy dispatcher for a nonzero first byte.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; A set $1F27 redirects the remainder of this pass to alternate handling.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Advance by the 64-byte enemy stride.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; Apply the same exclusive limit as reset and allocation.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D1E3

Explain why an active status of one does not always run the child.

```asm
; Source    M   X   Instruction       Interpretation
00:D1E3   8   8   REP #$20
00:D1E5  16   8   LDA #$0D18
00:D1E8  16   8   TCD               ; Use a record from the same pool.
00:D1E9  16   8   SEP #$30
00:D1EB   8   8   LDA $00
00:D1ED   8   8   BEQ $00:D1FE      ; Empty records skip both paths.
00:D1EF   8   8   BPL $00:D1F6      ; A positive status such as one bypasses controller dispatch in this pass.
00:D1F1   8   8   JSR $D21B         ; Only negative status invokes the controller entry that skips coordinate backup.
00:D1F4   8   8   BRA $00:D1FE      ; After controller execution join the common alternate-pass iteration.
```

### 00:D1F6

Handle display-only enemies and continue the alternate pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D1F6   8   8   LDA $0E
00:D1F8   8   8   BPL $00:D1FE      ; A clear high bit also bypasses resubmission.
00:D1FA   8   8   JSL $00D834       ; Resubmit an eligible actor without running its controller.
00:D1FE   8   8   LDA $1F27
00:D201   8   8   BEQ $00:D1D0      ; Rejoin ordinary processing if $1F27 is now clear.
00:D203   8   8   REP #$21
00:D205  16   8   TDC
00:D206  16   8   ADC #$0040
00:D209  16   8   CMP #$10D8
00:D20C  16   8   BCC $00:D1E8      ; Iterate through the same 15-slot interval.
00:D20E  16   8   SEP #$30
00:D210   8   8   RTS
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-item-tracer.md`
- `docs/bosses/review/X2-WireSponge.md`
- `MegaEDXCore/Research/mmx2-wire-sponge.json`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp.Bosses.X2/Controllers/WireSpongeControl.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp.Tests/X2EnemySlotPoolTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/02.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/12.xlevel`

## Open questions

- The 35 directory words and every type 2 ID, parameter and integer position in the 13 packaged streams were checked against the local ROM. No ID $14 marker was present. Three direct calls to the type 2 allocator at $01:FB0E, $01:FE32 and $04:DC3A initialize IDs $03, $1B and $06 respectively. An indirect or scripted producer of $14 remains unconfirmed.
- The XSharp exporter keeps the native row but has no type 2 case $14 in the reviewed switch. The level loader rejects its negative splitter index. X2BossesModule registers enemy $23 only for variant zero outside stage 12. A placed Wire Sponge and its managed body controller do not establish support for this two-dispatch reset and spawn path.
- If all enemy slots were occupied at the second dispatch, the untested failure result would direct writes to $10D8, the first weapon record. The preceding reset normally makes space. No runtime evidence establishes intervening refill or this boundary case.
- Static review did not establish a stage or input sequence that activates this event. A nonzero parameter requests a provisional Y write. It does not itself prove rematch selection. The reviewed body initialization instead tests the stage and later derives coordinates from the camera.
