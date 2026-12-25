# X3 — Two player-X thresholds schedule one transfer

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Type 2 IDs $11 and $12 share one veneer and controller. Each excludes another slot with the same ID, so the two IDs do not exclude each other. Setup, scheduling at player X >= 5616, retirement request at X >= 6432 and actual release are separate dispatches. Starting above both thresholds still requires four calls on the successful path. The one-shot request schedules a task using a shared selector. If the selector stays $62, the task queues one $1960-byte transfer to VRAM word $4000. A fresh inventory from the local level packages matched the checked-in X3 inventory, with neither ID among 673 type 2 rows in 15 streams including the alternate Doppler II route.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot at D = $1D18 + $10 times index, index 0 through 15 | +$01 | 1 | Even dispatch offset. Zero initializes, two monitors X, four retires. Duplicate detection bypasses the state write and releases immediately. | `39:BEFF`, `39:BF13`, `39:BF48` |
| Type 2 slot at D = $1D18 + $10 times index, index 0 through 15 | +$02 | 1 | One-shot latch. Zero arms the first threshold and any nonzero value selects the second. Scheduling writes two. | `39:BF15`, `39:BF1C`, `39:BF37` |
| Type 2 slot at D = $1D18 + $10 times index, index 0 through 15 | +$0A | 1 | Selector byte. The outer dispatcher doubles it for a word offset. The duplicate scanner compares the original ID, independently of the shared handler pointer. | `80:DB69`, `39:BF0A` |
| Type 2 slot at D = $1D18 + $10 times index, index 0 through 15 | +$0C | 2 | Optional bank-$7E source marker offset. The cleanup target clears the linked byte if the offset is nonzero. | `39:BF18` |
| Player at $09D8 | +$05 | 2 | Unsigned integer X in pixels at $09DD. Both tests use an inclusive lower bound and ignore the fractional byte. | `39:BF22`, `39:BF25`, `39:BF3C`, `39:BF3F` |
| Low WRAM | +$00F2 | 1 | Global selector byte. The event writes $62 and the later task reads it without applying an index scale. | `39:BF2E`, `00:B522` |
| Low WRAM | +$00F3 | 2 | List pointer word read from DB:$F3C3 plus the selector. Indexed indirect reads use the active data bank and an eight-bit Y cursor. | `00:B527`, `00:B52D`, `00:B55D`, `00:B566` |
| Low WRAM | +$00F5 | 2 | Worker status. The launcher writes only the low byte, while the task polls the full word after each yield. | `00:B729`, `00:B544`, `00:B546` |
| Low WRAM | +$0098 | 1 | Resource identifier byte used to index a staging-offset word array after zero extension and doubling. | `00:B53A`, `00:B54B`, `00:B54D`, `00:B550` |
| Low WRAM | +$00A4 | 1 | Transfer queue byte cursor. Each destination pair advances it by eight. The terminator commits the updated value. | `00:B52B`, `00:B593`, `00:B5A0` |
| Transfer list at DB:($F3) + group offset | +$00 | 1 | Group identifier. A value of $FF terminates the list. With selector $62, one group at $06:F5C5 has one size and destination pair and a terminator at $06:F5CA. | `00:B52D`, `00:B530`, `00:B533`, `00:B536` |
| Transfer list at DB:($F3) + group offset | +$01 | 2 | First byte count, little endian. The next pair, if present, follows four bytes later. Here the count is $1960. | `00:B55D`, `00:B561` |
| Transfer list at DB:($F3) + group offset | +$03 | 2 | First VRAM destination word. The upper bit ends the group. This list has $C000, selecting word $4000 and ending the group. | `00:B566`, `00:B56C`, `00:B59A` |
| Transfer descriptor at $0500 + X | +$00 | 1 | Command byte $80, assigned after the other fields. | `00:B58E` |
| Transfer descriptor at $0500 + X | +$01 | 2 | Destination in VRAM words, stripped of the end bit. | `00:B56F` |
| Transfer descriptor at $0500 + X | +$03 | 2 | Transfer size in bytes. | `00:B561` |
| Transfer descriptor at $0500 + X | +$05 | 3 | Low word from the staging lookup plus accumulated byte displacement. The bank byte is $7F. | `00:B552`, `00:B57B`, `00:B589` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6F1` | `5C F7` | `80` | `80:F75C` | `80:DB6D` | ID $11. Bank-$80 mirror of the regular pass, directory $F6CF + 2 times $11. |
| `80:F6F3` | `5C F7` | `80` | `80:F75C` | `80:DB6D` | ID $12. Adjacent pointer word, identical destination. |
| `80:F75D` | `FD BE 39` | encoded | `39:BEFD` | `80:F75C` | One long-call operand shared by the two event IDs. |
| `39:BF04` | `0A BF` | `39` | `39:BF0A` | `39:BF01` | State $00 initializes the event. |
| `39:BF06` | `1C BF` | `39` | `39:BF1C` | `39:BF01` | State $02 uses the latch to select a player-X test. |
| `39:BF08` | `18 BF` | `39` | `39:BF18` | `39:BF01` | State $04 releases the slot. Duplicate detection branches to this same target. |
| `39:BF0B` | `E8 D3 04` | encoded | `04:D3E8` | `39:BF0A` | Count peers whose ID equals the caller's byte at +$0A. |
| `39:BF19` | `17 D9 02` | encoded | `02:D917` | `39:BF18` | Release and optionally rearm the linked event marker. |
| `39:BF32` | `FF B4 00` | encoded | `00:B4FF` | `39:BF31` | Schedule the transfer task without waiting for completion. |
| `00:B500` | `03 B5` | `00` | `00:B503` | `00:B4FF` | Local scheduler wrapper. |
| `00:B515` | `A3 81` | `00` | `00:81A3` | `00:B514` | Install task entry $B51C at descriptor offset $10. |
| `06:F425` | `C5 F5` | `06` | `06:F5C5` | `00:B524` | Data-bank directory word at $06:F3C3 plus selector $62. It is used only if the posted selector still holds that value when the task starts. |
| `00:B53F` | `11 B7` | `00` | `00:B711` | `00:B53E` | Start a worker for the current resource. |
| `00:B542` | `62 81` | `00` | `00:8162` | `00:B541` | Save task context and yield before each status check. |
| `00:B5A3` | `5A 81` | `00` | `00:815A` | `00:B5A2` | End this descriptor and continue scanning slots. |
| `00:B723` | `A3 81` | `00` | `00:81A3` | `00:B722` | Schedule the separate staging worker using offset $60. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB69

Identify the selector use in the regular pass, shown through the inventory's bank-$80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:DB69   8   8   LDA $0A           ; The regular loop at $00:DB5D sets D to each $10-byte slot from $1D18 through $1E08 and forces byte widths at $00:DB63. A nonzero first byte reaches this ID load.
80:DB6B   8   8   ASL A             ; Double the byte ID. The 35-word table has offsets $00 through $44. The caller does not check that bound here.
80:DB6C   8   8   TAX               ; Use the resulting byte offset directly.
80:DB6D   8   8   JSR ($F6CF,X)     ; Program-bank word at $F6CF + X. The restricted loop at $00:DB8E uses the same table but requires a negative activity byte.
```

### 80:F75C

One shared long-call veneer for both table words.

```asm
; Source    M   X   Instruction       Interpretation
80:F75C   8   8   JSL $39BEFD       ; IDs $11 and $12 both resolve to this single JSL at the inventory's ROM bus address.
80:F760   8   8   RTS               ; Return to the slot loop. Normal paths retain byte indexes. The cleanup path returns with wide indexes, which does not change this RTS.
```

### 39:BEFD

Dispatch the event state by unscaled byte offset.

```asm
; Source    M   X   Instruction       Interpretation
39:BEFD   8   8   SEP #$30          ; Force byte accumulator and index widths even if the caller used different widths.
39:BEFF   8   8   LDX $01           ; Read slot +$01. Local transitions produce $02 and $04 after initial $00.
39:BF01   8   8   JMP ($BF04,X)     ; Three same-bank words occupy $39:BF04 through $39:BF09. There is no local range check.
```

### 39:BF0A

Admit the first instance of each event ID.

```asm
; Source    M   X   Instruction       Interpretation
39:BF0A   8   8   JSL $04D3E8       ; Scan the sixteen $10-byte slots. The helper tests the leading word for occupancy and compares byte +$0A, skipping the caller when counting. It returns byte Y equal to twice the number of other matches.
39:BF0E   8   8   TYA               ; Move that displacement into A to test zero.
39:BF0F   8   8   BNE $39:BF18      ; Any same-ID peer sends this slot directly to release. The other alias has a different ID.
39:BF11   8   8   LDA #$02
39:BF13   8   8   STA $01           ; Enter state $02.
39:BF15   8   8   STZ $02           ; Clear the threshold latch regardless of its previous contents.
39:BF17   8   8   RTL               ; No position test on the successful initialization dispatch.
```

### 39:BF18

Release a duplicate immediately or retire a completed instance on its next call.

```asm
; Source    M   X   Instruction       Interpretation
39:BF18   8   8   JML $02D917       ; Tail-call $02:D917. A nonzero slot +$0C causes a byte clear at $7E plus that offset. The routine then clears the words at +$00, +$02 and +$0E and returns to the veneer.
```

### 39:BF1C

Wait for the first unsigned player position, then schedule once.

```asm
; Source    M   X   Instruction       Interpretation
39:BF1C   8   8   LDA $02           ; Read the slot's threshold latch.
39:BF1E   8   8   BNE $39:BF3A      ; Any nonzero value selects the second comparison. This branch bypasses the posting code.
39:BF20   8   8   REP #$20          ; Widen A only for the integer player coordinate.
39:BF22  16   8   LDA $09DD         ; Read the integer X word at player $09D8 + $05. No camera coordinate, local placement X or parameter participates.
39:BF25  16   8   CMP #$15F0        ; Compare with 5616 pixels.
39:BF28  16   8   SEP #$20          ; Narrow A without changing carry.
39:BF2A   8   8   BCC $39:BF39      ; Below the threshold, leave both state bytes unchanged. Equality passes.
39:BF2C   8   8   LDA #$62
39:BF2E   8   8   STA $00F2         ; Write selector $62 to shared low WRAM. It is a byte offset into a word directory.
39:BF31   8   8   JSL $00B4FF       ; Post the bank-zero task through $00:B4FF. This call returns before the task's queue work.
39:BF35   8   8   LDA #$02
39:BF37   8   8   STA $02           ; Write $02 to the latch. No completion flag or queue result is tested here.
39:BF39   8   8   RTL               ; Return without checking the higher threshold, even on a large position change.
```

### 39:BF3A

Request retirement at the higher threshold.

```asm
; Source    M   X   Instruction       Interpretation
39:BF3A   8   8   REP #$20          ; Use word A again, keeping byte indexes.
39:BF3C  16   8   LDA $09DD         ; Read current integer X. The controller keeps no previous X sample.
39:BF3F  16   8   CMP #$1920        ; Compare with 6432 pixels.
39:BF42  16   8   SEP #$20          ; Preserve carry while narrowing A.
39:BF44   8   8   BCC $39:BF4A      ; Below the threshold return without clearing the latch. Retreat below the first threshold cannot repost.
39:BF46   8   8   LDA #$04
39:BF48   8   8   STA $01           ; Store state $04 for cleanup on the next eligible dispatch.
39:BF4A   8   8   RTL               ; The slot is still allocated on this return.
```

### 00:B4FF

Adapt the event's long call to a bank-local scheduling service.

```asm
; Source    M   X   Instruction       Interpretation
00:B4FF   8   8   JSR $B503         ; Enter with byte A and byte indexes from the successful threshold branch.
00:B502   8   8   RTL               ; Return to the controller after installing the descriptor.
```

### 00:B503

Install a task in the fixed scheduler slot at offset $10.

```asm
; Source    M   X   Instruction       Interpretation
00:B503   8   8   PHX               ; Save the two caller indexes, status and direct page.
00:B504   8   8   PHY
00:B505   8   8   PHP
00:B506   8   8   PHD
00:B507   8   8   REP #$20          ; Use a word for the task entry.
00:B509  16   8   SEP #$10          ; Use byte indexes for scheduler offsets.
00:B50B  16   8   LDA #$0000
00:B50E  16   8   TCD               ; Select direct page zero in place of the event slot.
00:B50F  16   8   LDA #$B51C        ; Prepare the entry word $B51C. The scheduler starts it in bank $00.
00:B512  16   8   LDX #$10          ; Use descriptor offset $10. This path does not search for a free descriptor.
00:B514  16   8   JSR $81A3         ; $81A3 stores the entry at $0042 and writes state and countdown $01 at $0040 and $0041.
00:B517  16   8   PLD               ; Restore the event slot as direct page.
00:B518  16   8   PLP               ; Recover the caller's byte widths before the saved indexes are pulled.
```

### 00:B519

Return from the event-side service with byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
00:B519   8   8   PLY               ; Recover Y and X in reverse order.
00:B51A   8   8   PLX
00:B51B   8   8   RTS               ; Return to $00:B502.
```

### 00:B51C

Resolve the posted selector and append eight-byte transfer descriptors.

```asm
; Source    M   X   Instruction       Interpretation
00:B51C   8   8   REP #$20          ; Fresh scheduler entry. Force word A before reading the directory.
00:B51E  16   8   SEP #$10          ; Keep Y and the queue cursor X byte-sized.
00:B520  16   8   STZ $F9           ; Clear the word staging offset.
00:B522  16   8   LDY $F2           ; Read the shared selector at execution time. No doubling is performed.
00:B524  16   8   LDA $F3C3,Y       ; Assuming DB=$06 and selector $62, the word at $06:F425 resolves to $06:F5C5.
00:B527  16   8   STA $F3           ; Store the low word in the direct-page indirect pointer. Reads use the data bank.
00:B529  16   8   LDY #$00          ; Start with offset zero within the selected record list.
00:B52B  16   8   LDX $A4           ; Read the current queue byte cursor.
00:B52D  16   8   LDA ($F3),Y       ; Read a word but advance only one byte at a new resource identifier.
00:B52F  16   8   INY
00:B530  16   8   AND #$00FF        ; Mask to the low identifier byte.
00:B533  16   8   CMP #$00FF
00:B536  16   8   BEQ $00:B59E      ; Identifier $FF ends the list and publishes the cursor. This selector's terminator is at $06:F5CA.
00:B538  16   8   SEP #$20
00:B53A   8   8   STA $98           ; Save the identifier as a byte at $98.
00:B53C   8   8   REP #$20
00:B53E  16   8   JSR $B711         ; Post the separate worker in scheduler slot $60. It sets the low busy byte before returning.
00:B541  16   8   JSR $8162         ; Yield before polling. On resume the caller regains word A and byte indexes.
00:B544  16   8   LDA $F5           ; Poll the entire $F5 word, despite the worker launcher setting only one byte.
00:B546  16   8   BNE $00:B541      ; A nonzero value yields again.
00:B548  16   8   PHX               ; Save the byte queue cursor before widening the indexes.
00:B549  16   8   REP #$10
00:B54B  16  16   LDA $98
00:B54D  16  16   AND #$00FF
00:B550  16  16   ASL A             ; Double the zero-extended identifier to index a word array.
00:B551  16  16   TAX
00:B552  16  16   LDA $7F8000,X     ; Load the staged source offset for that identifier.
00:B556  16  16   STA $06           ; Hold the base offset in low WRAM.
00:B558  16  16   SEP #$10          ; Restore byte index widths before pulling the saved cursor.
00:B55A  16   8   PLX
00:B55B  16   8   STZ $02           ; Start the per-resource byte displacement at zero.
00:B55D  16   8   LDA ($F3),Y       ; Read the transfer size as a word and advance Y by two.
00:B55F  16   8   INY
00:B560  16   8   INY
00:B561  16   8   STA $0503,X       ; Store the size at descriptor +$03. The selected list gives $1960 bytes.
00:B564  16   8   STA $08           ; Keep the size for the next source displacement.
00:B566  16   8   LDA ($F3),Y       ; Read the packed destination and resource-end bit, then advance Y by two.
00:B568  16   8   INY
00:B569  16   8   INY
00:B56A  16   8   STA $04           ; Preserve the unmasked word for the branch at $00:B59A.
00:B56C  16   8   AND #$7FFF        ; Clear bit 15 to obtain the destination in VRAM words.
00:B56F  16   8   STA $0501,X       ; Store the destination at descriptor +$01. Here $C000 becomes $4000.
00:B572  16   8   LDA #$0000
00:B575  16   8   CLC
00:B576  16   8   ADC $06
00:B578  16   8   CLC
00:B579  16   8   ADC $02
00:B57B  16   8   STA $0505,X       ; Store the staging offset plus accumulated displacement at descriptor +$05.
00:B57E  16   8   LDA $02
00:B580  16   8   CLC
00:B581  16   8   ADC $08
00:B583  16   8   STA $02           ; Accumulate the transfer size for additional pairs under this identifier.
00:B585  16   8   SEP #$20          ; Return to byte A for the bank, command and cursor.
00:B587   8   8   LDA #$7F
00:B589   8   8   STA $0507,X       ; Set source bank $7F.
00:B58C   8   8   LDA #$80
00:B58E   8   8   STA $0500,X       ; Set the descriptor command byte to $80 after filling the remaining fields.
00:B591   8   8   TXA
00:B592   8   8   CLC
00:B593   8   8   ADC #$08          ; Advance X by eight bytes. The byte-sized cursor has no local capacity check.
00:B595   8   8   TAX
00:B596   8   8   REP #$20          ; Use the packed destination word for the final branch.
00:B598  16   8   LDA $04
00:B59A  16   8   BPL $00:B55D      ; Bit 15 clear reads another size and destination under the current identifier.
00:B59C  16   8   BRA $00:B52D      ; Bit 15 set returns to the identifier or terminator check.
```

### 00:B59E

Publish the updated queue cursor and finish the scheduled task.

```asm
; Source    M   X   Instruction       Interpretation
00:B59E  16   8   SEP #$20          ; The terminator comparison reached this branch with word A and byte indexes.
00:B5A0   8   8   STX $A4           ; Publish the resulting cursor in $A4.
00:B5A2   8   8   JMP $815A         ; $815A clears the active descriptor's status and resumes the scheduler scan.
```

### 00:B711

Launch a separate staging task and set the busy flag.

```asm
; Source    M   X   Instruction       Interpretation
00:B711  16   8   PHX               ; The queue interpreter calls with word A and byte indexes. Preserve X, Y, status and D.
00:B712  16   8   PHY
00:B713  16   8   PHP
00:B714  16   8   PHD
00:B715  16   8   REP #$20          ; Use word A for the task pointer.
00:B717  16   8   SEP #$10          ; Select byte-sized task offsets.
00:B719  16   8   LDA #$0000
00:B71C  16   8   TCD               ; Select direct page zero.
00:B71D  16   8   LDA #$B730        ; Supply the bank-zero entry $B730.
00:B720  16   8   LDX #$60          ; Select the final scheduler descriptor, at offset $60.
00:B722  16   8   JSR $81A3         ; Install the worker through the same scheduler service.
00:B725  16   8   SEP #$20          ; Only the low byte of the flag is assigned.
00:B727   8   8   LDA #$01
00:B729   8   8   STA $F5           ; Set $F5 to one.
00:B72B   8   8   PLD               ; Restore the queue task's direct page.
00:B72C   8   8   PLP               ; Restore word A and byte indexes for this caller.
```

### 00:B72D

Restore the saved queue indexes.

```asm
; Source    M   X   Instruction       Interpretation
00:B72D  16   8   PLY               ; Recover list cursor Y and queue cursor X.
00:B72E  16   8   PLX
00:B72F  16   8   RTS               ; Return to the yield and busy-word loop.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/native-event-handlers.md`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x3-event-review.md`
- `docs/levels/x3-open-event-audit.md`
- `tools/parity/extract_native_event_handlers.py`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `docs/parity/native-code/x3/x3-fortress-boss.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`

## Open questions

- No direct stage activation appeared in the packaged streams. Child or script creation remains unproven. The X3 type 2 export switch in MMXCoreLoader.cs has no dedicated $11 or $12 case. Cases with these numbers under other event types do not identify this controller.
- The transfer task uses DB=$06 as in the startup and scenery studies. Scheduling and queue writes are static evidence. This review does not establish a visible result, completion time, resource contents, or what other writers might post before the task reads the selector.
- These code paths were checked against the local ROM and package metadata. No emulator session or managed runtime test was run.
