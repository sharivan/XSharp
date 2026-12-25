# X1 — Object group staging and queued transfers

X1 USA 1.0. The splitter calls a scheduler wrapper with the group in $1F08. The group task processes six-byte records serially. A worker records the starting offset in bank $7F and stages one resource before the main task parses its transfer list. An empty list can still advance the staging cursor and update palette and placement metadata. The declared staging length and the sum of requested transfer lengths can differ. Treat them as separate quantities. The stage 0 and 9 directory spans give 23 group lists and 79 records across 38 distinct IDs. Fourteen records have a zero first transfer byte. Five records with nonempty lists have totals different from the declared sizes, across IDs $00, $3A, $67 and $68.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM, D=$0000 in both tasks | $1F08 | 1 | Unsigned object group. A splitter contributes one nibble. Stage 9 group 10 is also requested by the fortress controller. | `83:FE12`, `80:B0B3` |
| Low WRAM, D=$0000 in both tasks | $1F7A | 1 | Unsigned stage ordinal. Only the low byte of the fetched word is used. | `80:B0BC`, `80:B0BF` |
| Low WRAM, D=$0000 in both tasks | $0040 | 1 | Main task status at scheduler base $30 plus $10. Registration sets it to 1 and completion clears it. | `80:B09C`, `80:B09F`, `80:B127` |
| Low WRAM, D=$0000 in both tasks | $0042 | 2 | Main entry word $B0A7 registered by the slot helper. The scheduler uses program bank $80. | `80:B097`, `80:B09F` |
| Low WRAM, D=$0000 in both tasks | $0092 | 2 | Worker entry word $B271 at scheduler base $30 plus displacement $60 and entry offset 2. | `80:B25E`, `80:B263` |
| Bank $86 object directory at $ACEE | + 2 * stage | 2 | Offset to a group directory relative to $ACEE. Stage 0 spans $AD36 to $AD4D and stage 9 spans $ADDC to $ADF1 by adjacent directory words. | `80:B0C4` |
| Bank $86 object directory at $ACEE | + stage offset + 2 * group | 2 | Offset relative to $ACEE again. Stage 0 group 0 reads $0959 at $AD36, starting at $B647. Stage 9 group 10 has four records followed by $FF at $AF62. | `80:B0C8`, `80:B0CB`, `80:B0D1` |
| Six-byte object group record | +$00 | 1 | Resource ID. A single $FF at the next record boundary ends the group before any following bytes are read. | `80:B0D1`, `80:B0D6` |
| Six-byte object group record | +$01 | 2 | Base VRAM word address, little-endian. Each transfer augments only the high byte. | `80:B0E4`, `80:B0E9`, `80:B0EE` |
| Six-byte object group record | +$03 | 2 | Little-endian byte offset into the palette directory read at $82:8021 from $8133,Y in DB. | `80:B0F1`, `80:B0F5`, `80:B0F8`, `80:B103` |
| Six-byte object group record | +$05 | 1 | Palette destination index. The upper five bits also contribute to placement flags after three shifts. | `80:B0FA`, `80:B101`, `80:B103` |
| Low WRAM, D=$0000 in both tasks | $0098 | 1 | Current resource ID shared between the main task and its worker. | `80:B0D8`, `80:B17A`, `80:B277` |
| Low WRAM, D=$0000 in both tasks | $00F4 | 1 | Worker pending flag. One after registration and zero upon successful staging. | `80:B26A`, `80:B0E0`, `80:B2FC` |
| Low WRAM, D=$0000 in both tasks | $00F5 | 3 | Long indirect input base with zero low word. Y holds the in-bank offset. When Y wraps, it resumes at $8000 with the bank incremented. | `80:B296`, `80:B29D`, `80:B2A5`, `80:B2AF`, `80:B2BB`, `80:B2D1` |
| Low WRAM, D=$0000 in both tasks | $00F8 | 2 | Next free byte offset within bank $7F. Reset per group. For stage 9 group 10, the first three jobs consume $0200, $0520 and $2100 bytes even though their transfer lists start with zero. | `80:B0AD`, `80:B285`, `80:B2A3`, `80:B2FA` |
| Low WRAM, D=$0000 in both tasks | $00FA | 2 | Remaining count of eight-byte units after rounding the declared size upward. A zero initial count has no early exit here. | `80:B294`, `80:B2DC`, `80:B2EF` |
| Bank $86 resource descriptor at $F6F7 + 5 * ID | +$00 | 2 | Declared output length in bytes. The worker writes complete units of eight bytes. Size calculations are 16-bit. | `80:B28B`, `80:B28E`, `80:B294` |
| Bank $86 resource descriptor at $F6F7 + 5 * ID | +$02 | 3 | Input address as a low word followed by a bank byte. The worker reads them separately. | `80:B29A`, `80:B29F`, `80:B2A5` |
| Bank $7F resource metadata | $8000 + 2 * ID | 2 | Staging start in bytes. Stage 9 group 10 ID $9B starts at $2820 after three jobs that queue no transfer. | `80:B287`, `80:B181` |
| Low WRAM, D=$0000 in both tasks | $00ED | 2 | Base source offset for this transfer list, copied from the shared bank $7F table. | `80:B185`, `80:B1EC` |
| Low WRAM, D=$0000 in both tasks | $00EF | 2 | Sum of preceding queued byte lengths in this list. It is preserved across a wait marker. | `80:B195`, `80:B1EF`, `80:B1F9` |
| Bank $86 transfer directory | $F1B7 + 2 * ID | 2 | Relative offset from $F1B7 to a stream of byte pairs. Zero in the first byte of that stream skips the queue. $FF before a pair requests a suspension. | `80:B187`, `80:B18B`, `80:B199`, `80:B1B6` |
| Bank $86 transfer-list pair | +$00 | 1 | Transfer length in 16-byte units. The consumer receives bytes while the budget uses floor(length / 2). | `80:B1D0`, `80:B1D3`, `80:B1DB`, `80:B1E7` |
| Bank $86 transfer-list pair | +$01 | 1 | Low seven bits add to the high destination byte. Bit 7 marks the last pair. | `80:B207`, `80:B20A`, `80:B226` |
| Low WRAM, D=$0000 in both tasks | $1F25 | 1 | Current batch cost. The writer waits at or above $20. The consumer clears the byte at $80:8375. | `80:B1A1`, `80:B1BD`, `80:B1D8` |
| Low WRAM, D=$0000 in both tasks | $00A3 | 1 | Queue byte cursor, normally advanced by eight per record. The consumer compares its offset at $80:836F and clears this byte at $80:8373. | `80:B18F`, `80:B1AE`, `80:B1C7`, `80:B21F`, `80:B231` |
| Low WRAM $0500 + queue byte offset | +$00 | 1 | VRAM control byte, fixed at $80 for this producer. | `80:B1CD` |
| Low WRAM $0500 + queue byte offset | +$01 | 2 | Adjusted destination word address read by the consumer at $80:834A. | `80:B204`, `80:B211`, `80:B22B` |
| Low WRAM $0500 + queue byte offset | +$03 | 2 | Transfer byte count, read at $80:8350. | `80:B1E7` |
| Low WRAM $0500 + queue byte offset | +$05 | 3 | Source low word and bank $7F read separately at $80:8356 and $80:835E. | `80:B1F1`, `80:B1FF` |
| Bank $7F resource metadata | $8200 + ID | 1 | Low byte of the unadjusted destination word shifted right four. | `80:B23B`, `80:B243` |
| Bank $7F resource metadata | $8300 + ID | 1 | Shifted destination high bits OR palette index shifted right three OR $20. The group epilogue writes $04 at index $0A. | `80:B248`, `80:B101`, `80:B111`, `80:B123` |
| Direct page during the worker | +$00 | 1 | Current mask byte, shifted left once per output position. This reuses the earlier directory-index scratch. | `80:B2A7`, `80:B2C1` |
| Direct page during the worker | +$01 | 1 | Fallback byte reused at positions with mask bit clear. | `80:B2B3`, `80:B2C5` |
| Direct page during the worker | +$02 | 1 | Per-unit byte countdown, reset to eight before processing the mask. | `80:B2BF`, `80:B2D8` |
| Low WRAM | $0048 | 2 | Unadjusted VRAM destination for the current resource. It survives transfer-list budget suspensions. | `80:B0E7`, `80:B0EC`, `80:B202`, `80:B20F`, `80:B23B` |
| Low WRAM | $004A | 1 | Intermediate placement flags. TSB merges the shifted palette destination before the final store. | `80:B248`, `80:B101`, `80:B10D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:FE16` | `87 B0 80` | encoded | `80:B087` | `83:FE15` | Long entry for an object group request from a splitter. |
| `80:B088` | `8B B0` | `80` | `80:B08B` | `80:B087` | Queue the object group task in the current program bank. |
| `80:B098` | `A7 B0` | `80` | `80:B0A7` | `80:B097` | Code word loaded by $80:B097, registered at $0042 and executed through $80:80E6 in program bank $80. |
| `80:B0A0` | `3B 81` | `80` | `80:813B` | `80:B09F` | Register the main object task at table displacement $10. |
| `80:B0DB` | `52 B2` | `80` | `80:B252` | `80:B0DA` | Schedule one resource staging worker. |
| `80:B0DE` | `00 81` | `80` | `80:8100` | `80:B0DD` | Suspend the current task with saved stack and register state while waiting for the worker. |
| `80:B0EF` | `71 B1` | `80` | `80:B171` | `80:B0EE` | Parse the per-ID transfer list and publish the placement base. |
| `80:B104` | `00 80 82` | encoded | `82:8000` | `80:B103` | Process the palette request using the offset and the low destination byte. |
| `80:B11D` | `00 81` | `80` | `80:8100` | `80:B11C` | Suspend after publishing one record. |
| `80:B12B` | `F8 80` | `80` | `80:80F8` | `80:B12A` | Finish the main task without a local RTS. |
| `80:B19F` | `33 B2` | `80` | `80:B233` | `80:B19E` | Transfer-list leading zero bypasses the queue writer. |
| `80:B1A9` | `00 81` | `80` | `80:8100` | `80:B1A8` | Yield while the batch budget is exhausted. |
| `80:B1BB` | `00 81` | `80` | `80:8100` | `80:B1BA` | Explicit transfer-list barrier. |
| `80:B222` | `A1 B1` | `80` | `80:B1A1` | `80:B221` | Loop to the next transfer-list pair. |
| `80:B25F` | `71 B2` | `80` | `80:B271` | `80:B25E` | Worker entry word registered by $80:B263 at $0092 and dispatched via $80:80E6. |
| `80:B264` | `3B 81` | `80` | `80:813B` | `80:B263` | Register the staging worker at scheduler displacement $60. |
| `80:B2E7` | `21 81` | `80` | `80:8121` | `80:B2E6` | Check whether the worker should suspend at this unit boundary. |
| `80:B2FF` | `F8 80` | `80` | `80:80F8` | `80:B2FE` | Deactivate the staging worker and return to scheduler traversal. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:FE0C

Forward splitter request and shared call site.

```asm
; Source    M   X   Instruction       Interpretation
83:FE0C  16   8   SEP #$30          ; Forward action starts with word A and byte indexes. Force byte operands for the group call.
83:FE0E   8   8   LDA $0B
83:FE10   8   8   AND #$0F          ; Select the low nibble of event parameter +$0B. The reverse path joins at the next store with the high nibble.
83:FE12   8   8   STA $1F08         ; Store the unsigned object group number.
83:FE15   8   8   JSL $80B087       ; Request a task independently of whether the group byte changed.
83:FE19   8   8   RTS
```

### 80:B087

Long entry to the scheduler wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:B087   8   8   JSR $B08B         ; Local setup saves the incoming registers and status before changing the direct page. Return to the event without waiting for the transfer.
80:B08A   8   8   RTL
```

### 80:B08B

Register the group task with direct page zero.

```asm
; Source    M   X   Instruction       Interpretation
80:B08B   8   8   PHX               ; Push the caller indexes before saving P and D. Their original widths will be restored before pulling them.
80:B08C   8   8   PHY
80:B08D   8   8   PHP
80:B08E   8   8   PHD
80:B08F   8   8   REP #$20
80:B091  16   8   SEP #$10
80:B093  16   8   LDA #$0000
80:B096  16   8   TCD               ; Install direct page zero so the task header is in low WRAM.
80:B097  16   8   LDA #$B0A7        ; Supply a bank $80 entry word in A.
80:B09A  16   8   LDX #$10
80:B09C  16   8   STX $0040         ; Write $10 into the state byte of the task at $40. The following registration replaces it with $01.
80:B09F  16   8   JSR $813B         ; Slot offset $10 selects $40. The scheduler stores A at $32+X and $0101 at $30+X, preserving caller flags.
80:B0A2  16   8   PLD
80:B0A3  16   8   PLP               ; After restoring D, recover M8/X8 for this splitter caller.
```

### 80:B0A4

Return to the long-entry veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:B0A4   8   8   PLY               ; Pull Y and X using the widths restored by PLP.
80:B0A5   8   8   PLX
80:B0A6   8   8   RTS
```

### 80:B0A7

Resolve the group and initialize the staging cursor.

```asm
; Source    M   X   Instruction       Interpretation
80:B0A7   8   8   REP #$30          ; New-task dispatch at $80:80E6 uses byte A and indexes. Both become words here.
80:B0A9  16  16   LDA #$0000
80:B0AC  16  16   TCD
80:B0AD  16  16   STZ $F8           ; Start the group with staging offset zero.
80:B0AF  16  16   STZ $48
80:B0B1  16  16   STZ $49           ; The overlapping word clears at $48 and $49 initialize $48 through $4A in this task slot.
80:B0B3  16  16   LDA $1F08         ; Mask off the adjacent selector and scale the object group byte by two.
80:B0B6  16  16   AND #$00FF
80:B0B9  16  16   ASL A
80:B0BA  16  16   STA $00           ; Save the byte offset into the selected stage list.
80:B0BC  16  16   LDA $1F7A         ; Mask the stage number and double it for the first directory lookup.
80:B0BF  16  16   AND #$00FF
80:B0C2  16  16   ASL A
80:B0C3  16  16   TAX
80:B0C4  16  16   LDA $ACEE,X       ; Read an offset relative to $86:ACEE. Stage 9 stores $00EE at $86:AD00, so its group directory starts at $86:ADDC.
80:B0C7  16  16   CLC
80:B0C8  16  16   ADC $00           ; Add twice the group number, still relative to $ACEE.
80:B0CA  16  16   TAX
80:B0CB  16  16   LDA $ACEE,X       ; Read the second relative word. Stage 9 group 10 uses $86:ADF0 = $025C, reaching $86:AF4A. Both levels share the same base.
80:B0CE  16  16   TAX
```

### 80:B0CF

Serialize the worker and queue steps for one resource.

```asm
; Source    M   X   Instruction       Interpretation
80:B0CF  16  16   SEP #$20
80:B0D1   8  16   LDA $ACEE,X       ; Read a resource ID with byte A and 16-bit X. The loop jumps directly here after the first pass.
80:B0D4   8  16   CMP #$FF
80:B0D6   8  16   BEQ $80:B121      ; ID $FF ends the whole group. Otherwise consume a six-byte record.
80:B0D8   8  16   STA $98           ; Publish the ID to the worker through shared direct-page scratch.
80:B0DA   8  16   JSR $B252         ; Start the worker in the last scheduler slot, then mark it pending.
80:B0DD   8  16   JSR $8100         ; Suspend even before the first test of $F4. On resumption the scheduler restores P, Y and X.
80:B0E0   8  16   LDA $F4
80:B0E2   8  16   BNE $80:B0DD      ; Repeat the suspension while the worker remains pending.
80:B0E4   8  16   LDA $ACEF,X
80:B0E7   8  16   STA $48           ; Copy record byte 1 as destination low.
80:B0E9   8  16   LDA $ACF0,X
80:B0EC   8  16   STA $49           ; Copy byte 2 as destination high before applying the transfer-list adjustment.
80:B0EE   8  16   JSR $B171         ; Prepare transfers and placement metadata. The helper preserves the record cursor.
```

### 80:B0F1

Process the palette request and publish placement flags.

```asm
; Source    M   X   Instruction       Interpretation
80:B0F1   8  16   LDA $ACF2,X       ; Load the high byte of the palette directory offset first. XBA retains it while A receives the low byte.
80:B0F4   8  16   XBA
80:B0F5   8  16   LDA $ACF1,X
80:B0F8   8  16   TAY               ; TAY copies the full assembled word because Y is 16-bit.
80:B0F9   8  16   PHX
80:B0FA   8  16   LDA $ACF3,X
80:B0FD   8  16   TAX               ; X takes the destination byte plus a stale upper byte. The service clears its saved upper byte at $82:8009.
80:B0FE   8  16   LSR A
80:B0FF   8  16   LSR A
80:B100   8  16   LSR A
80:B101   8  16   TSB $4A           ; OR the destination byte shifted right three into the placement high bits.
80:B103   8  16   JSL $828000       ; Call the palette service with the directory offset in Y. It saves and restores status and D.
80:B107   8  16   LDA #$00
80:B109   8  16   XBA               ; Zero the hidden high byte before transferring the ID to word X.
80:B10A   8  16   LDA $98
80:B10C   8  16   TAX
80:B10D   8  16   LDA $4A
80:B10F   8  16   ORA #$20
80:B111   8  16   STA $7F8300,X     ; Publish the combined byte with bit 5 set for this resource.
80:B115   8  16   PLX               ; Restore the record offset and advance by six.
80:B116   8  16   INX
80:B117   8  16   INX
80:B118   8  16   INX
80:B119   8  16   INX
80:B11A   8  16   INX
80:B11B   8  16   INX
80:B11C   8  16   JSR $8100         ; Suspend between resources, including before reading a final terminator.
80:B11F   8  16   BRA $80:B0D1      ; Read the next ID with byte A and word X.
```

### 80:B121

Finish the group on the ID sentinel.

```asm
; Source    M   X   Instruction       Interpretation
80:B121   8  16   LDA #$04
80:B123   8  16   STA $7F830A       ; Overwrite the fixed metadata entry for ID $0A with $04 at group completion.
80:B127   8  16   STZ $0040         ; Explicitly clear the main task state.
80:B12A   8  16   JMP $80F8         ; Tail-jump to the scheduler stop path, which clears the current slot and advances.
```

### 80:B171

Select the source base and first transfer instruction.

```asm
; Source    M   X   Instruction       Interpretation
80:B171   8  16   PHX               ; This caller has 16-bit indexes. Save the group cursor and direct page.
80:B172   8  16   PHY
80:B173   8  16   PHD
80:B174   8  16   REP #$20
80:B176  16  16   LDA #$0000
80:B179  16  16   TCD
80:B17A  16  16   LDA $98
80:B17C  16  16   AND #$00FF
80:B17F  16  16   ASL A
80:B180  16  16   TAX
80:B181  16  16   LDA $7F8000,X     ; Read the word staging offset indexed by twice the masked resource ID.
80:B185  16  16   STA $ED           ; Retain the staging base separately from the rolling transfer offset.
80:B187  16  16   LDA $F1B7,X       ; Directory words at $86:F1B7 are relative to that same base. ID $3A reads $022D at $86:F22B, resolving to $86:F3E4.
80:B18A  16  16   CLC
80:B18B  16  16   ADC #$F1B7        ; Form the transfer-list address in DB.
80:B18E  16  16   TAY
80:B18F  16  16   LDA $A3           ; Zero-extend the byte queue cursor into X.
80:B191  16  16   AND #$00FF
80:B194  16  16   TAX
80:B195  16  16   STZ $EF           ; Start with zero transferred bytes.
80:B197  16  16   SEP #$20
80:B199   8  16   LDA $0000,Y       ; A leading zero means no transfer queue entries. Metadata is still published.
80:B19C   8  16   BNE $80:B1A1      ; Nonzero starts the queue budget check.
80:B19E   8  16   JMP $B233         ; Skip straight to metadata publication.
```

### 80:B1A1

Wait for queue budget before each pair.

```asm
; Source    M   X   Instruction       Interpretation
80:B1A1   8  16   LDA $1F25
80:B1A4   8  16   CMP #$20
80:B1A6   8  16   BCC $80:B1B3      ; Permit the next pair when the current unsigned budget is below $20. This is a pre-check, so the resulting total can reach or exceed $20.
80:B1A8   8  16   JSR $8100         ; Suspend rather than appending to an over-budget batch.
80:B1AB   8  16   LDA #$00
80:B1AD   8  16   XBA               ; Clear the hidden high byte before widening the reloaded cursor into X.
80:B1AE   8  16   LDA $A3
80:B1B0   8  16   TAX
80:B1B1   8  16   BRA $80:B1A1      ; Recheck the budget after every suspension.
```

### 80:B1B3

Handle an explicit wait marker.

```asm
; Source    M   X   Instruction       Interpretation
80:B1B3   8  16   LDA $0000,Y
80:B1B6   8  16   CMP #$FF
80:B1B8   8  16   BNE $80:B1CB      ; A length byte other than $FF proceeds directly to queue construction.
80:B1BA   8  16   JSR $8100         ; At $FF suspend at least once, even if budget was available.
80:B1BD   8  16   LDA $1F25
80:B1C0   8  16   CMP #$20
80:B1C2   8  16   BCS $80:B1BA      ; Repeat while the budget is still at least $20.
80:B1C4   8  16   LDA #$00
80:B1C6   8  16   XBA
80:B1C7   8  16   LDA $A3
80:B1C9   8  16   TAX               ; Refresh the queue offset because the previous batch may have drained.
80:B1CA   8  16   INY               ; Skip the single wait marker and read the length following it.
```

### 80:B1CB

Construct an eight-byte transfer entry and advance its source.

```asm
; Source    M   X   Instruction       Interpretation
80:B1CB   8  16   LDA #$80
80:B1CD   8  16   STA $0500,X       ; Write $80 to the control byte later sent to $2115 at $80:8345.
80:B1D0   8  16   LDA $0000,Y
80:B1D3   8  16   LSR A             ; Halve the length byte with floor rounding for budget accounting.
80:B1D4   8  16   CLC
80:B1D5   8  16   ADC $1F25
80:B1D8   8  16   STA $1F25         ; Add the cost to the shared byte budget.
80:B1DB   8  16   LDA $0000,Y
80:B1DE   8  16   REP #$20
80:B1E0  16  16   AND #$00FF
80:B1E3  16  16   ASL A
80:B1E4  16  16   ASL A
80:B1E5  16  16   ASL A
80:B1E6  16  16   ASL A
80:B1E7  16  16   STA $0503,X       ; Queue the original length multiplied by 16 bytes, later copied to $4305.
80:B1EA  16  16   STA $00           ; Reuse direct-page scratch to advance the cumulative source offset.
80:B1EC  16  16   LDA $ED
80:B1EE  16  16   CLC
80:B1EF  16  16   ADC $EF
80:B1F1  16  16   STA $0505,X       ; Queue the low word of staging base plus previously requested bytes.
80:B1F4  16  16   LDA $EF
80:B1F6  16  16   CLC
80:B1F7  16  16   ADC $00
80:B1F9  16  16   STA $EF           ; Increment the rolling offset by this request length. The loop never compares that total with the declared size.
80:B1FB  16  16   SEP #$20
80:B1FD   8  16   LDA #$7F
80:B1FF   8  16   STA $0507,X       ; Set the source bank to $7F.
80:B202   8  16   LDA $48
80:B204   8  16   STA $0501,X       ; Copy destination low unchanged.
80:B207   8  16   LDA $0001,Y       ; Byte 1 of each pair holds an end flag in bit 7 and a high-byte adjustment in bits 6 through 0.
80:B20A   8  16   BMI $80:B224      ; A set end bit selects the final-entry path.
```

### 80:B20C

Continue with the next length and destination pair.

```asm
; Source    M   X   Instruction       Interpretation
80:B20C   8  16   AND #$7F
80:B20E   8  16   CLC
80:B20F   8  16   ADC $49
80:B211   8  16   STA $0502,X       ; Store the adjusted high byte of the VRAM word address.
80:B214   8  16   REP #$21          ; Clear carry explicitly and widen A. Advance Y by two and the queue cursor by eight.
80:B216  16  16   INY
80:B217  16  16   INY
80:B218  16  16   TXA
80:B219  16  16   ADC #$0008
80:B21C  16  16   TAX
80:B21D  16  16   SEP #$20
80:B21F   8  16   STA $A3           ; Publish the low byte of the next entry offset.
80:B221   8  16   JMP $B1A1         ; Check budget again before consuming another pair.
```

### 80:B224

Finish the final entry.

```asm
; Source    M   X   Instruction       Interpretation
80:B224   8  16   SEP #$20
80:B226   8  16   AND #$7F          ; Strip bit 7 before adding the destination high byte.
80:B228   8  16   CLC
80:B229   8  16   ADC $49
80:B22B   8  16   STA $0502,X       ; Store the adjusted high byte of the last word address.
80:B22E   8  16   TXA
80:B22F   8  16   ADC #$08          ; TXA preserves carry from the previous high-byte addition. The usual increment is 8, with one extra if that addition overflowed.
80:B231   8  16   STA $A3           ; Publish the updated queue cursor and continue into metadata.
```

### 80:B233

Publish the placement base with or without queued transfers.

```asm
; Source    M   X   Instruction       Interpretation
80:B233   8  16   REP #$20
80:B235  16  16   LDA $98
80:B237  16  16   AND #$00FF
80:B23A  16  16   TAX               ; Index metadata by the unsigned ID, no longer by twice the ID.
80:B23B  16  16   LDA $48           ; Read the original destination base as a word and shift right by four.
80:B23D  16  16   LSR A
80:B23E  16  16   LSR A
80:B23F  16  16   LSR A
80:B240  16  16   LSR A
80:B241  16  16   SEP #$20
80:B243   8  16   STA $7F8200,X     ; Save the low byte of the shifted base at $7F:8200 plus ID.
80:B247   8  16   XBA
80:B248   8  16   STA $4A           ; After XBA save the upper bits for combination with the palette destination in the caller.
80:B24A   8  16   PLD               ; Restore the direct page and 16-bit indexes. A remains in byte mode.
80:B24B   8  16   PLY
80:B24C   8  16   PLX
80:B24D   8  16   RTS
```

### 80:B252

Register a worker, then set the pending byte.

```asm
; Source    M   X   Instruction       Interpretation
80:B252   8  16   PHX
80:B253   8  16   PHY
80:B254   8  16   PHP               ; Save status before narrowing the caller indexes.
80:B255   8  16   PHD
80:B256   8  16   REP #$20
80:B258  16  16   SEP #$10
80:B25A  16   8   LDA #$0000
80:B25D  16   8   TCD               ; Use direct page zero for the task table.
80:B25E  16   8   LDA #$B271        ; Pass the bank $80 worker address as a word.
80:B261  16   8   LDX #$60
80:B263  16   8   JSR $813B         ; Slot displacement $60 resolves to header $90. The entry word is written at $92.
80:B266  16   8   SEP #$20
80:B268   8   8   LDA #$01
80:B26A   8   8   STA $F4           ; Set the worker pending byte to 1 before returning to the group task.
80:B26C   8   8   PLD
80:B26D   8   8   PLP               ; Restore M8/X16 for the group task.
```

### 80:B26E

Restore the group task indexes.

```asm
; Source    M   X   Instruction       Interpretation
80:B26E   8  16   PLY               ; PLP restored word indexes before these two pulls.
80:B26F   8  16   PLX
80:B270   8  16   RTS
```

### 80:B271

Prepare one staging job from the five-byte directory.

```asm
; Source    M   X   Instruction       Interpretation
80:B271   8   8   REP #$30          ; The fresh worker enters from the scheduler in byte mode. Select words for the initial calculations.
80:B273  16  16   LDA #$0000
80:B276  16  16   TCD
80:B277  16  16   LDA $98
80:B279  16  16   AND #$00FF
80:B27C  16  16   STA $00           ; Retain the unsigned resource ID.
80:B27E  16  16   ASL A
80:B27F  16  16   TAX               ; X is twice the ID for the bank $7F offset table.
80:B280  16  16   ASL A
80:B281  16  16   CLC
80:B282  16  16   ADC $00
80:B284  16  16   TAY               ; Y is five times the ID for the bank $86 resource directory. The 8-bit ID makes carry zero after this calculation.
80:B285  16  16   LDA $F8
80:B287  16  16   STA $7F8000,X     ; Publish the current staging cursor before producing bytes.
80:B28B  16  16   LDA $F6F7,Y       ; Read a word size from $86:F6F7 plus five times the ID.
80:B28E  16  16   ADC #$0007        ; Add seven using the known clear carry from ID multiplication, then divide by eight for the block count.
80:B291  16  16   LSR A
80:B292  16  16   LSR A
80:B293  16  16   LSR A
80:B294  16  16   STA $FA           ; Store the 16-bit number of eight-byte output units.
80:B296  16  16   STZ $F5           ; Clear both low bytes of the indirect base.
80:B298  16  16   SEP #$20
80:B29A   8  16   LDA $F6FB,Y
80:B29D   8  16   STA $F7           ; Set its bank from directory byte 4.
80:B29F   8  16   LDX $F6F9,Y       ; Read the source offset from directory bytes 2 and 3 into word X. TXY makes it the source index.
80:B2A2   8  16   TXY
80:B2A3   8  16   LDX $F8           ; Reload the independent bank $7F output cursor.
```

### 80:B2A5

Read the per-unit mask and fallback byte.

```asm
; Source    M   X   Instruction       Interpretation
80:B2A5   8  16   LDA [$F5],Y       ; Fetch the mask through the source bank and 16-bit Y.
80:B2A7   8  16   STA $00
80:B2A9   8  16   INY
80:B2AA   8  16   BNE $80:B2B1      ; A nonzero Y after increment stays in the same bank.
80:B2AC   8  16   LDY #$8000
80:B2AF   8  16   INC $F7           ; On wrap resume at $8000 of the next bank.
80:B2B1   8  16   LDA [$F5],Y
80:B2B3   8  16   STA $01           ; Save the fallback byte for clear mask bits.
80:B2B5   8  16   INY
80:B2B6   8  16   BNE $80:B2BD      ; Apply the same bank-wrap rule after the second header byte.
80:B2B8   8  16   LDY #$8000
80:B2BB   8  16   INC $F7
80:B2BD   8  16   LDA #$08
80:B2BF   8  16   STA $02           ; Set the output countdown to eight.
80:B2C1   8  16   ASL $00           ; Shift the next mask bit into carry, most significant bit first.
80:B2C3   8  16   BCS $80:B2C9      ; A set bit consumes another input byte.
80:B2C5   8  16   LDA $01
80:B2C7   8  16   BRA $80:B2D3      ; The fallback path advances only the output cursor.
```

### 80:B2C9

Fetch the literal path with LoROM bank rollover.

```asm
; Source    M   X   Instruction       Interpretation
80:B2C9   8  16   LDA [$F5],Y       ; Fetch a source byte only for a set bit.
80:B2CB   8  16   INY
80:B2CC   8  16   BNE $80:B2D3      ; Proceed directly to output unless Y wrapped.
80:B2CE   8  16   LDY #$8000
80:B2D1   8  16   INC $F7           ; Continue at the next bank with Y reset to $8000.
```

### 80:B2D3

Write one staging byte and check for a scheduling opportunity.

```asm
; Source    M   X   Instruction       Interpretation
80:B2D3   8  16   STA $7F0000,X     ; Write into the staging bank and advance X independently of Y.
80:B2D7   8  16   INX
80:B2D8   8  16   DEC $02
80:B2DA   8  16   BNE $80:B2C1      ; Loop until all eight positions in this unit have been written.
80:B2DC   8  16   LDA $FA
80:B2DE   8  16   AND #$1F          ; Test the low five bits of the remaining count before decrementing it.
80:B2E0   8  16   BNE $80:B2ED      ; Only multiples of 32 reach the optional yielding service.
80:B2E2   8  16   PHX
80:B2E3   8  16   PHY
80:B2E4   8  16   PHP
80:B2E5   8  16   PHB
80:B2E6   8  16   JSR $8121         ; The service returns immediately when bit 7 of $0B9D is clear. Otherwise it saves a continuation and restarts the scheduler. Both paths preserve the byte A and word index mode here.
```

### 80:B2E9

Restore the saved data bank and flags.

```asm
; Source    M   X   Instruction       Interpretation
80:B2E9   8  16   PLB
80:B2EA   8  16   PLP               ; Recover the byte accumulator and word index mode saved at $80:B2E4.
```

### 80:B2EB

Resume with the worker cursors.

```asm
; Source    M   X   Instruction       Interpretation
80:B2EB   8  16   PLY               ; Restore Y and X as words before the common unit countdown.
80:B2EC   8  16   PLX
```

### 80:B2ED

Finish staging and release the group task wait.

```asm
; Source    M   X   Instruction       Interpretation
80:B2ED   8  16   REP #$20
80:B2EF  16  16   DEC $FA           ; Decrement the full unit count even though the prior cadence test read only its low byte.
80:B2F1  16  16   SEP #$20
80:B2F3   8  16   BNE $80:B2A5      ; SEP changes A width without changing Z from the word decrement. Repeat while units remain.
80:B2F5   8  16   CPX #$8000        ; Check the completed 16-bit output offset against $8000.
80:B2F8   8  16   BCS $80:B2F8      ; The carry-set branch targets itself. It does not clamp the cursor or publish a successful job.
80:B2FA   8  16   STX $F8           ; Publish the next free staging offset for the following record.
80:B2FC   8  16   STZ $F4           ; Clear pending only after the new staging cursor has been stored.
80:B2FE   8  16   JMP $80F8         ; Leave through the scheduler stop path.
```

## Sources

- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `MegaEDXCore/MegaEDX/CompressionCore.cs`
- `docs/levels/x1-event-review.md`
- `docs/levels/native-spatial-triggers.md`

## Open questions

- Static LoROM analysis of SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Assumes normal DB=$86 and native CPU mode. No emulator, runtime order capture, visual or whole-level comparison.
- XSharp directory and compression routines are evidence for file layout. Exact scheduling, overloaded queue behavior and placement effects in the running engine were not compared.
- Stage and group ordinals are unchecked here. Example ranges are inferred from adjacent directory offsets. Other callers, repeated requests for an occupied task, malformed streams and all stage variations were not exhaustively audited.
- Stage 0 group 0 ID $3A declares 2048 staging bytes but requests transfers of 2048, 160 and 160 bytes. Activation, contents beyond that declared size and their runtime visibility cannot be inferred from these counters alone.
- MegaEDXCore/MegaEDX/CompressionCore.cs GFXRLE for type 0 uses size >> 3. The CPU worker adds seven first. All 79 checked stage 0 and 9 records have positive sizes divisible by eight, so this difference does not affect the checked records. Other groups were not surveyed.
- The final queue entry can theoretically advance the byte cursor by nine after a high-byte carry. No high-byte carry was found in any transfer of the 23 group lists examined.
