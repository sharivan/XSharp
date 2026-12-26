# X2 — Ordered sprite packing, C4 submission and conditional OAM staging

On the USA X2 revision, $00:D25A builds display data. Its calls reserve HUD entries, consume six queues of actor addresses, and insert three fixed slots and the player between the first and last three queues. The packer emits a 16-byte record per submission and resolves a two-level long-pointer chain. The caller runs C4 code copied from $00:CCF2 to $7E:2680, then can stage the complete 544-byte OAM buffer at $7F:C040. A pause close selects HUD offsets $04 and enters with direct page zero. This call alone does not demonstrate a gameplay update or a new controller sample. The status saved before the C4 calls restores byte A and word indexes, so the staging decision reads just the low byte of $1F6A.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page zero | +$0E | 1 | Temporary byte cursor, reset independently for each queue. It is distinct from the +$0E field read relative to an actor base. | `00:D36D`, `00:D372`, `00:D380`, `00:D3B3`, `00:D3F4` |
| Direct page zero | +$14 | 2 | Zero-extended group or frame index. The encoder adds it to twice its value to form a byte offset into consecutive three-byte pointers. | `00:D464`, `00:D468`, `00:D47E`, `00:D482` |
| Direct page zero | +$18 | 3 | Resolved little-endian frame address. Overlapping word writes fill the three bytes. | `00:D487`, `00:D48C`, `00:D48F`, `00:D494` |
| Direct page zero | +$1C | 4 | Group table pointer occupies the first three bytes. A word load from group entry +2 also writes one unused adjacent byte to +$1F. | `00:D46F`, `00:D475`, `00:D485`, `00:D48A` |
| Direct page zero | +$E2 | 2 | Reservation count saved at the end of this pass before clearing $E4:$E5. | `00:D2FA` |
| Direct page zero | +$E4 | 2 | Reserved four-byte OAM entries. The first clearing action sets 16. A nonzero optional HUD reference replaces this with 24. | `00:D5C8`, `00:D5CA`, `00:D6EC`, `00:D6EE`, `00:D280`, `00:D2FC` |
| Direct page zero | +$E6 | 1 | Offset into the high table in bytes. Four for 16 reserved entries or six for 24. | `00:D5CE`, `00:D6F2`, `00:D289` |
| Direct page zero | +$E7 | 1 | Copied verbatim to $6625, then cleared with the first queue count. Its producer is outside this block. | `00:D279`, `00:D27B`, `00:D2FE` |
| Direct page zero | +$E8 | 6 | Unsigned counts in $E8..$ED. Each corresponds to one of the six queues in base address order. Stores at the end clear all six, with a repeated write to $EC. | `00:D374`, `00:D38B`, `00:D3A2`, `00:D3BA`, `00:D3D1`, `00:D3E8`, `00:D2FE`, `00:D300`, `00:D302`, `00:D304` |
| Low WRAM | $0700 | 384 | Six queues with bases $0700, $0740, $0780, $07C0, $0800, $0840. Each occupies $40 bytes for 32 little-endian actor bases. The producers at $00:D89B through $00:D918 check for count below $20 and store D. Consumers trust the counts. | `00:D37A`, `00:D391`, `00:D3A8`, `00:D3C0`, `00:D3D7`, `00:D3EE` |
| Low WRAM | $1E5D | 2 | Camera X word copied without modification. | `00:D268`, `00:D26B` |
| Low WRAM | $1E60 | 2 | Camera Y word copied without modification. | `00:D26E`, `00:D271` |
| Low WRAM | $1F1F | 2 | A zero object reference skips the optional HUD dispatch. Clearing both bytes disables it for the next pass. | `00:D6E5`, `00:D6E8`, `00:D7F8`, `00:D7FB` |
| Low WRAM | $1F21 | 1 | Optional HUD byte offset into five pointers starting at $00:D6FE. No local bound check. Offset $06 transitions to $08. | `00:D6F7`, `00:D6FB`, `00:D7F5`, `00:D80F` |
| Low WRAM | $1F22 | 1 | Byte offset into the first five-word HUD table at $00:D4B1. Offset $04 clears the first eight Y bytes. | `00:C377`, `00:D4AA`, `00:D4AE`, `00:D5C3` |
| Low WRAM | $1F23 | 1 | Byte offset into the second four-word HUD table at $00:D5DB. Offset $04 clears the next eight Y bytes. | `00:C37A`, `00:D5D4`, `00:D5D8`, `00:D6E1` |
| Actor at D+X | +$05 | 2 | X coordinate word forwarded directly without arithmetic. | `00:D454`, `00:D456` |
| Actor at D+X | +$08 | 2 | Y coordinate word forwarded directly without arithmetic. | `00:D459`, `00:D45B` |
| Actor at D+X | +$0E | 1 | For the player, zero suppresses submission. Other queued entries are consumed without this test here. | `00:D49F`, `00:D4A1` |
| Actor at D+X | +$11 | 1 | Attribute byte split with masks $C0 and $3F. The bits remain in their original positions. | `00:D43F`, `00:D441`, `00:D446`, `00:D448` |
| Actor at D+X | +$16 | 1 | Group ID. Unsigned byte multiplied by three, giving a possible displacement of zero through $02FD into the table at $0D:8000. | `00:D45F`, `00:D461`, `00:D468`, `00:D46B` |
| Actor at D+X | +$17 | 1 | Only the seven low bits select the second pointer. The possible displacement is zero through $017D in steps of three. | `00:D479`, `00:D47B`, `00:D482`, `00:D485` |
| Actor at D+X | +$18 | 1 | Byte copied directly to record +5. | `00:D44D`, `00:D44F` |
| C4 work RAM | $6220 | 1024 | Space before $6620 permits 64 records at stride $10. Record bytes 0..3 hold X and Y. Bytes 4..6 hold split attributes and the raw +$18 value. Bytes 7..9 hold the resolved 24-bit pointer. This routine does not write bytes 10..15. | `00:D43C`, `00:D443`, `00:D44A`, `00:D44F`, `00:D456`, `00:D45B`, `00:D491`, `00:D496` |
| C4 work RAM | $6620 | 10 | Header with byte count at +0, camera words at +1 and +3, raw $E7 at +5, reserved count low byte at +6, reserved low-table byte displacement at +7 and high-table displacement at +9. | `00:D26B`, `00:D271`, `00:D276`, `00:D27B`, `00:D284`, `00:D28B`, `00:D28E`, `00:D42D`, `00:D430` |
| Low WRAM | $1F6A | 1 | Only the low byte gates copying in this CPU path. NMI separately reads a word starting at the same address. | `00:D2AF`, `00:D2B2`, `05:872B` |
| Low WRAM | $1F6C | 1 | Nonzero schedules an extra submission after the staging decision. The consumer clears the byte before issuing the request. | `05:872E`, `00:D2C6`, `00:D2CB` |
| Low WRAM | $1F6D | 2 | Two independent unsigned bytes, zero extended to three bytes each at $7F80..$7F85. | `00:D2CE`, `00:D2D1`, `00:D2DA`, `00:D2DD` |
| Bank $00 | $6000 | 544 | OAM source consists of 128 four-byte entries plus 32 high-table bytes. The optional MVN copies this whole range to $7F:C040. | `00:D5B8`, `00:D6D6`, `00:D7EC`, `00:D2B7`, `00:D2BD`, `00:D2C0` |
| Bank $7F | $C040 | 544 | Staging copy through $C25F inclusive for the alternate NMI transfer source. | `00:D2BA`, `00:D2C0` |
| Bank $00 | $00C3 | 1 | Saved control byte. The copied routine temporarily retains only bit 0 when writing to $4200, then restores the full value. | `00:CD10`, `00:CD16`, `00:CD3F`, `00:CD43` |
| Bank $00 | $7F5E | 1 | Bit 6 is polled before the first command parameter, after the X write and after the Y write. | `00:CD08`, `00:CD0E`, `00:CD2A`, `00:CD30`, `00:CD37`, `00:CD3D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:C383` | `5A D2` | `00` | `00:D25A` | `00:C382` | Bank $00 call from the pause close path after selecting the clear actions. |
| `00:D260` | `A7 D4` | `00` | `00:D4A7` | `00:D25F` | First HUD action dispatch. |
| `00:D263` | `D1 D5` | `00` | `00:D5D1` | `00:D262` | Second HUD action dispatch. |
| `00:D266` | `E5 D6` | `00` | `00:D6E5` | `00:D265` | Optional third HUD action dispatch. |
| `00:D292` | `6D D3` | `00` | `00:D36D` | `00:D291` | Consume the first three queues. |
| `00:D295` | `F9 D3` | `00` | `00:D3F9` | `00:D294` | Check three fixed slots. |
| `00:D298` | `9C D4` | `00` | `00:D49C` | `00:D297` | Check the player slot. |
| `00:D29B` | `B3 D3` | `00` | `00:D3B3` | `00:D29A` | Consume the final three queues. |
| `00:D2A7` | `80 26 7E` | encoded | `7E:2680` | `00:D2A6` | WRAM entry installed by $00:CE41. Source is $00:CCF2. |
| `00:D2AB` | `8E E4 08` | encoded | `08:E48E` | `00:D2AA` | Optional follow-up work before considering the OAM staging copy. |
| `00:D2ED` | `80 26 7E` | encoded | `7E:2680` | `00:D2EC` | Repeated call to the copied C4 entry with different arguments. |
| `00:D2F3` | `07 87 00` | encoded | `00:8707` | `00:D2F2` | Long call to the work queue wrapper after the extra command. |
| `00:D37E` | `2A D4` | `00` | `00:D42A` | `00:D37D` | Queue 1 calls the common packer with the actor's low-memory base in X. |
| `00:D395` | `2A D4` | `00` | `00:D42A` | `00:D394` | Queue 2 calls the common packer with the actor's low-memory base in X. |
| `00:D3AC` | `2A D4` | `00` | `00:D42A` | `00:D3AB` | Queue 3 calls the common packer with the actor's low-memory base in X. |
| `00:D3C4` | `2A D4` | `00` | `00:D42A` | `00:D3C3` | Queue 4 calls the common packer with the actor's low-memory base in X. |
| `00:D3DB` | `2A D4` | `00` | `00:D42A` | `00:D3DA` | Queue 5 calls the common packer with the actor's low-memory base in X. |
| `00:D3F2` | `2A D4` | `00` | `00:D42A` | `00:D3F1` | Queue 6 calls the common packer with the actor's low-memory base in X. |
| `00:D46C` | `00 80 0D` | encoded | `0D:8000` | `00:D46B` | Long indexed operand points to the first group entry. X is three times the group ID. |
| `0D:8000` | `10 82 0D` | encoded | `0D:8210` | `00:D46B` | Group zero example. The read at $D46B gets the low word and $D471 supplies the bank from the third byte. |
| `0D:8210` | `C8 B1 0D` | encoded | `0D:B1C8` | `00:D485` | Group zero, frame index zero. The two indexed long-indirect reads at $D485 and $D48A reconstruct this pointer without following its payload. |
| `00:D4A4` | `2A D4` | `00` | `00:D42A` | `00:D4A3` | Player-specific insertion point for the common encoder. |
| `00:D4B5` | `B3 D5` | `00` | `00:D5B3` | `00:D4AE` | First HUD offset $04 hides entries 0 through 7. |
| `00:D4B7` | `C6 D5` | `00` | `00:D5C6` | `00:D4AE` | First HUD offset $06 reserves space without first clearing the Y bytes. |
| `00:D4B9` | `D0 D5` | `00` | `00:D5D0` | `00:D4AE` | First HUD offset $08 returns immediately. |
| `00:D5DF` | `D1 D6` | `00` | `00:D6D1` | `00:D5D8` | Second HUD offset $04 hides entries 8 through 15. |
| `00:D5E1` | `D0 D6` | `00` | `00:D6D0` | `00:D5D8` | Second HUD offset $06 points to an RTS. |
| `00:D702` | `E7 D7` | `00` | `00:D7E7` | `00:D6FB` | Optional offset $04 hides seven entries and clears the reference. |
| `00:D704` | `FF D7` | `00` | `00:D7FF` | `00:D6FB` | Optional offset $06 hides seven entries while retaining the reference. |
| `00:D706` | `E4 D6` | `00` | `00:D6E4` | `00:D6FB` | Optional offset $08 returns immediately after reserving space. |
| `00:8017` | `41 CE 00` | encoded | `00:CE41` | `00:8016` | Boot-time call to install the WRAM entry. |
| `00:CE47` | `F2 CC 00` | encoded | `00:CCF2` | `00:CE46` | ROM source of the bytewise copy, accessed by long indexed LDA. |
| `00:CE4B` | `80 26 7E` | encoded | `7E:2680` | `00:CE4A` | Destination base of the copy, accessed by long indexed STA. |
| `0D:8117` | `36 9E 0D` | encoded | `0D:9E36` | `00:D46B` | Example group $5D. The long indexed reads gather its pointer in D+$1C..$1E. |
| `0D:9E36` | `45 A6 10` | encoded | `10:A645` | `00:D485` | Example frame zero in group $5D. Index Y is zero for the first word and one for the second. |
| `0D:811A` | `86 9F 0D` | encoded | `0D:9F86` | `00:D46B` | Example group $5E. The long indexed reads gather its pointer in D+$1C..$1E. |
| `0D:9F86` | `02 AB 10` | encoded | `10:AB02` | `00:D485` | Example frame zero in group $5E. Index Y is zero for the first word and one for the second. |
| `0D:811D` | `D6 A0 0D` | encoded | `0D:A0D6` | `00:D46B` | Example group $5F. The long indexed reads gather its pointer in D+$1C..$1E. |
| `0D:A0D6` | `8E AF 10` | encoded | `10:AF8E` | `00:D485` | Example frame zero in group $5F. Index Y is zero for the first word and one for the second. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:C373

Pause close selects both HUD clearing handlers and temporarily uses direct page zero.

```asm
; Source    M   X   Instruction       Interpretation
00:C373  16   8   SEP #$20          ; Return to byte A after restoring the saved camera words. Menu indexes are already bytes.
00:C375   8   8   LDA #$04
00:C377   8   8   STA $1F22         ; Select byte offset $04 for the player HUD.
00:C37A   8   8   STA $1F23         ; Select the same offset for the second HUD.
00:C37D   8   8   PHD               ; Save the menu direct page.
00:C37E   8   8   PEA $0000
00:C381   8   8   PLD               ; Use D=$0000 while reading global queue counts and resolving actor offsets.
00:C382   8   8   JSR $D25A         ; Prepare and submit display records before the menu publishes its exit marker.
00:C385   8   8   PLD               ; Restore the menu direct page after the shared pass.
00:C386   8   8   STZ $1F22         ; Return the first selector to zero.
00:C389   8   8   STZ $1F23         ; Return the second selector to zero.
```

### 00:D25A

Build the C4 header and actor list in the order established by the four traversal calls.

```asm
; Source    M   X   Instruction       Interpretation
00:D25A   8   8   PHP               ; Preserve the caller's flags. This block follows the byte-register pause caller.
00:D25B   8   8   SEP #$20          ; Use byte A for selectors and control fields.
00:D25D   8   8   REP #$10          ; Use word indexes for count-independent slot addresses and camera copies.
00:D25F   8  16   JSR $D4A7         ; Process the player HUD selector at $1F22.
00:D262   8  16   JSR $D5D1         ; Process the second HUD selector at $1F23.
00:D265   8  16   JSR $D6E5         ; Check the word at $1F1F before extending the reserved OAM region.
00:D268   8  16   LDX $1E5D
00:D26B   8  16   STX $6621         ; Store the $1E5D camera X word at header +1.
00:D26E   8  16   LDX $1E60
00:D271   8  16   STX $6623         ; Store the $1E60 camera Y word at header +3.
00:D274   8  16   LDA $E4
00:D276   8  16   STA $6626         ; Copy the low byte of the reserved entry count.
00:D279   8  16   LDA $E7
00:D27B   8  16   STA $6625         ; Copy the distinct byte $E7. It is not a sum computed by this pass.
00:D27E   8  16   REP #$20          ; Widen A for the byte-offset calculation.
00:D280  16  16   LDA $E4
00:D282  16  16   ASL A
00:D283  16  16   ASL A
00:D284  16  16   STA $6627         ; Store four times the reserved count as a 16-bit OAM byte offset.
00:D287  16  16   SEP #$20          ; Restore byte A before copying the high-table offset.
00:D289   8  16   LDA $E6
00:D28B   8  16   STA $6629         ; Copy $E6 to header +9.
00:D28E   8  16   STZ $6620         ; Reset the packed-record count before any traversal.
00:D291   8  16   JSR $D36D         ; Consume queues with counts $E8, $E9 and $EA.
00:D294   8  16   JSR $D3F9         ; Append eligible fixed slots $0B08, $0B28 and $0AE8 in that order.
00:D297   8  16   JSR $D49C         ; Append the player if its +$0E field is nonzero.
00:D29A   8  16   JSR $D3B3         ; Consume queues with counts $EB, $EC and $ED.
00:D29D   8  16   PHP               ; Save M8/X16 for restoration after both calls.
00:D29E   8  16   SEP #$30          ; Both calls receive byte-sized registers.
00:D2A0   8   8   LDA #$00
00:D2A2   8   8   LDX #$01
00:D2A4   8   8   LDY #$00
00:D2A6   8   8   JSL $7E2680       ; Call the first copied C4 entry with A=0, X=1, Y=0. Its original branch is at $00:CCF2.
00:D2AA   8   8   JSL $08E48E       ; Enter the separate additional-work path. Its first test is $1F69 and its zero case returns immediately.
00:D2AE   8   8   PLP               ; Restore M8/X16. The next LDA reads one byte despite the word used by the NMI transfer selector.
```

### 00:D2AF

Conditional copy of 512 OAM low-table bytes plus 32 high-table bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:D2AF   8  16   LDA $1F6A         ; Read $1F6A alone. The NMI transfer selector at ROM $08:8061, relocated to $7E:2061, instead reads $1F6A as a word with X16.
00:D2B2   8  16   BEQ $00:D2C6      ; Skip to $D2C6 with indexes still wide if this byte is zero.
00:D2B4   8  16   PHB               ; Save the current data bank before MVN changes it.
00:D2B5   8  16   REP #$30          ; A, X and Y must all be words for the block move.
00:D2B7  16  16   LDX #$6000        ; Source offset $6000.
00:D2BA  16  16   LDY #$C040        ; Destination offset $C040.
00:D2BD  16  16   LDA #$021F        ; The accumulator holds byte count minus one, $021F.
00:D2C0  16  16   MVN $00,$7F       ; MVN operands encode destination bank $7F then source bank $00. Copy $00:6000..621F into $7F:C040..C25F.
00:D2C3  16  16   SEP #$30          ; Only the copy path explicitly narrows both indexes here.
00:D2C5   8   8   PLB               ; Restore the original data bank.
```

### 00:D2C6

Optional second command as reached after the staging copy, with byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
00:D2C6   8   8   LDA $1F6C         ; Read the extra request. A zero request also works with wide indexes on direct entry from $D2B2.
00:D2C9   8   8   BEQ $00:D2F6      ; Skip directly to the width reset and cleanup if no request is pending.
00:D2CB   8   8   STZ $1F6C         ; Consume the request before writing arguments.
00:D2CE   8   8   LDA $1F6D
00:D2D1   8   8   STA $7F80         ; Write the low byte from $1F6D.
00:D2D4   8   8   STZ $7F81         ; Zero the middle byte of the first argument.
00:D2D7   8   8   STZ $7F82         ; Zero its high byte.
00:D2DA   8   8   LDA $1F6E
00:D2DD   8   8   STA $7F83         ; Write the low byte from $1F6E.
00:D2E0   8   8   STZ $7F84         ; Zero the middle byte of the second argument.
00:D2E3   8   8   STZ $7F85         ; Zero its high byte.
00:D2E6   8   8   LDA #$0C
00:D2E8   8   8   LDX #$01          ; The immediate indexes here require X8. One paired request producer appears at $05:8729.
00:D2EA   8   8   LDY #$00
00:D2EC   8   8   JSL $7E2680       ; Submit A=$0C, X=1, Y=0 to the same WRAM entry.
00:D2F0   8   8   LDY #$A0
00:D2F2   8   8   JSL $008707       ; Call $00:8707 with Y=$A0. Its queue helper exits via SEP #$30 at $00:8771.
```

### 00:D2F6

Save the reservation and clear per-pass counters with overlapping word stores.

```asm
; Source    M   X   Instruction       Interpretation
00:D2F6   8   8   REP #$30          ; Normalize both widths to 16. The no-copy path can also arrive with indexes already wide.
00:D2F8  16  16   LDA $E4
00:D2FA  16  16   STA $E2           ; Save the just-used reservation word in $E2:$E3.
00:D2FC  16  16   STZ $E4           ; Clear $E4:$E5. $E6 is not touched by this cleanup.
00:D2FE  16  16   STZ $E7           ; Clear $E7 and first queue count $E8.
00:D300  16  16   STZ $E9           ; Clear counts $E9 and $EA.
00:D302  16  16   STZ $EB           ; Clear counts $EB and $EC.
00:D304  16  16   STZ $EC           ; Clear $EC again and clear $ED. Combined, all six queue counts are zero.
00:D306  16  16   SEP #$30
00:D308   8   8   PLP               ; Restore the original caller status.
```

### 00:D309

Return in the mode restored by PLP.

```asm
; Source    M   X   Instruction       Interpretation
00:D309   8   8   RTS               ; On the illustrated menu path both register widths are eight bits.
```

### 05:8729

One producer enables staging before requesting the additional command.

```asm
; Source    M   X   Instruction       Interpretation
05:8729   8   8   LDA #$01
05:872B   8   8   STA $1F6A         ; Set the low staging byte to one.
05:872E   8   8   INC $1F6C         ; Increment the optional work request while staging is enabled.
05:8731   8   8   RTS
```

### 00:D36D

Consume queue 1 of six at $0700 in insertion order.

```asm
; Source    M   X   Instruction       Interpretation
00:D36D   8  16   STZ $0E           ; Start the byte cursor at zero for this queue.
00:D36F   8  16   LDA #$00
00:D371   8  16   XBA               ; Put a zero in the hidden high byte of A so TAY can form an unsigned word offset.
00:D372   8  16   LDA $0E
00:D374   8  16   CMP $E8
00:D376   8  16   BCS $00:D384      ; Stop when the unsigned cursor is at least $E8. Continue with the next queue.
00:D378   8  16   ASL A             ; Double the cursor to address a two-byte slot entry.
00:D379   8  16   TAY
00:D37A   8  16   LDX $0700,Y       ; Load an actor base word from $0700+2*cursor.
00:D37D   8  16   JSR $D42A         ; Append one record. The queue reader does not repeat the actor visibility check.
00:D380   8  16   INC $0E           ; Advance the cursor after packing.
00:D382   8  16   BRA $00:D36F      ; Retest the count and rebuild the index.
```

### 00:D384

Consume queue 2 of six at $0740 in insertion order.

```asm
; Source    M   X   Instruction       Interpretation
00:D384   8  16   STZ $0E           ; Start the byte cursor at zero for this queue.
00:D386   8  16   LDA #$00
00:D388   8  16   XBA               ; Put a zero in the hidden high byte of A so TAY can form an unsigned word offset.
00:D389   8  16   LDA $0E
00:D38B   8  16   CMP $E9
00:D38D   8  16   BCS $00:D39B      ; Stop when the unsigned cursor is at least $E9. Continue with the next queue.
00:D38F   8  16   ASL A             ; Double the cursor to address a two-byte slot entry.
00:D390   8  16   TAY
00:D391   8  16   LDX $0740,Y       ; Load an actor base word from $0740+2*cursor.
00:D394   8  16   JSR $D42A         ; Append one record. The queue reader does not repeat the actor visibility check.
00:D397   8  16   INC $0E           ; Advance the cursor after packing.
00:D399   8  16   BRA $00:D386      ; Retest the count and rebuild the index.
```

### 00:D39B

Consume queue 3 of six at $0780 in insertion order.

```asm
; Source    M   X   Instruction       Interpretation
00:D39B   8  16   STZ $0E           ; Start the byte cursor at zero for this queue.
00:D39D   8  16   LDA #$00
00:D39F   8  16   XBA               ; Put a zero in the hidden high byte of A so TAY can form an unsigned word offset.
00:D3A0   8  16   LDA $0E
00:D3A2   8  16   CMP $EA
00:D3A4   8  16   BCS $00:D3B2      ; Stop when the unsigned cursor is at least $EA. Return to the main pass.
00:D3A6   8  16   ASL A             ; Double the cursor to address a two-byte slot entry.
00:D3A7   8  16   TAY
00:D3A8   8  16   LDX $0780,Y       ; Load an actor base word from $0780+2*cursor.
00:D3AB   8  16   JSR $D42A         ; Append one record. The queue reader does not repeat the actor visibility check.
00:D3AE   8  16   INC $0E           ; Advance the cursor after packing.
00:D3B0   8  16   BRA $00:D39D      ; Retest the count and rebuild the index.
```

### 00:D3B2

End of queue group 1.

```asm
; Source    M   X   Instruction       Interpretation
00:D3B2   8  16   RTS               ; Return with byte A and word indexes.
```

### 00:D3B3

Consume queue 4 of six at $07C0 in insertion order.

```asm
; Source    M   X   Instruction       Interpretation
00:D3B3   8  16   STZ $0E           ; Start the byte cursor at zero for this queue.
00:D3B5   8  16   LDA #$00
00:D3B7   8  16   XBA               ; Put a zero in the hidden high byte of A so TAY can form an unsigned word offset.
00:D3B8   8  16   LDA $0E
00:D3BA   8  16   CMP $EB
00:D3BC   8  16   BCS $00:D3CA      ; Stop when the unsigned cursor is at least $EB. Continue with the next queue.
00:D3BE   8  16   ASL A             ; Double the cursor to address a two-byte slot entry.
00:D3BF   8  16   TAY
00:D3C0   8  16   LDX $07C0,Y       ; Load an actor base word from $07C0+2*cursor.
00:D3C3   8  16   JSR $D42A         ; Append one record. The queue reader does not repeat the actor visibility check.
00:D3C6   8  16   INC $0E           ; Advance the cursor after packing.
00:D3C8   8  16   BRA $00:D3B5      ; Retest the count and rebuild the index.
```

### 00:D3CA

Consume queue 5 of six at $0800 in insertion order.

```asm
; Source    M   X   Instruction       Interpretation
00:D3CA   8  16   STZ $0E           ; Start the byte cursor at zero for this queue.
00:D3CC   8  16   LDA #$00
00:D3CE   8  16   XBA               ; Put a zero in the hidden high byte of A so TAY can form an unsigned word offset.
00:D3CF   8  16   LDA $0E
00:D3D1   8  16   CMP $EC
00:D3D3   8  16   BCS $00:D3E1      ; Stop when the unsigned cursor is at least $EC. Continue with the next queue.
00:D3D5   8  16   ASL A             ; Double the cursor to address a two-byte slot entry.
00:D3D6   8  16   TAY
00:D3D7   8  16   LDX $0800,Y       ; Load an actor base word from $0800+2*cursor.
00:D3DA   8  16   JSR $D42A         ; Append one record. The queue reader does not repeat the actor visibility check.
00:D3DD   8  16   INC $0E           ; Advance the cursor after packing.
00:D3DF   8  16   BRA $00:D3CC      ; Retest the count and rebuild the index.
```

### 00:D3E1

Consume queue 6 of six at $0840 in insertion order.

```asm
; Source    M   X   Instruction       Interpretation
00:D3E1   8  16   STZ $0E           ; Start the byte cursor at zero for this queue.
00:D3E3   8  16   LDA #$00
00:D3E5   8  16   XBA               ; Put a zero in the hidden high byte of A so TAY can form an unsigned word offset.
00:D3E6   8  16   LDA $0E
00:D3E8   8  16   CMP $ED
00:D3EA   8  16   BCS $00:D3F8      ; Stop when the unsigned cursor is at least $ED. Return to the main pass.
00:D3EC   8  16   ASL A             ; Double the cursor to address a two-byte slot entry.
00:D3ED   8  16   TAY
00:D3EE   8  16   LDX $0840,Y       ; Load an actor base word from $0840+2*cursor.
00:D3F1   8  16   JSR $D42A         ; Append one record. The queue reader does not repeat the actor visibility check.
00:D3F4   8  16   INC $0E           ; Advance the cursor after packing.
00:D3F6   8  16   BRA $00:D3E3      ; Retest the count and rebuild the index.
```

### 00:D3F8

End of queue group 2.

```asm
; Source    M   X   Instruction       Interpretation
00:D3F8   8  16   RTS               ; Return with byte A and word indexes.
```

### 00:D42A

Allocate a 16-byte C4 record, split the attribute byte and construct a long frame pointer from two packed tables.

```asm
; Source    M   X   Instruction       Interpretation
00:D42A   8  16   LDA #$00
00:D42C   8  16   XBA
00:D42D   8  16   LDA $6620         ; Read the pre-increment record count as the next index.
00:D430   8  16   INC $6620         ; Increment the byte count without checking the end of the record area here.
00:D433   8  16   REP #$20          ; Widen A before multiplying.
00:D435  16  16   AND #$00FF        ; Keep only the original count byte.
00:D438  16  16   ASL A
00:D439  16  16   ASL A
00:D43A  16  16   ASL A
00:D43B  16  16   ASL A
00:D43C  16  16   TAY               ; Y receives count times 16 after the four shifts.
00:D43D  16  16   SEP #$20          ; Switch to bytes for attributes.
00:D43F   8  16   LDA $11,X
00:D441   8  16   AND #$C0
00:D443   8  16   STA $6226,Y       ; Place actor +$11 bits 7 and 6 in record +6, in place.
00:D446   8  16   LDA $11,X
00:D448   8  16   AND #$3F
00:D44A   8  16   STA $6224,Y       ; Place the other six bits of the same byte in record +4.
00:D44D   8  16   LDA $18,X
00:D44F   8  16   STA $6225,Y       ; Copy actor +$18 to record +5.
00:D452   8  16   REP #$20          ; Switch to words for coordinates and pointer arithmetic.
00:D454  16  16   LDA $05,X
00:D456  16  16   STA $6220,Y       ; Write the actor +$05 coordinate to record +0. No camera subtraction occurs here.
00:D459  16  16   LDA $08,X
00:D45B  16  16   STA $6222,Y       ; Write the actor +$08 coordinate to record +2.
00:D45E  16  16   PHX               ; Protect the actor base while X indexes the first table.
00:D45F  16  16   LDA $16,X
00:D461  16  16   AND #$00FF        ; Keep the byte at actor +$16, discarding +$17.
00:D464  16  16   STA $14           ; Save the first index in scratch.
00:D466  16  16   ASL A
00:D467  16  16   CLC
00:D468  16  16   ADC $14           ; Add the original index to twice itself. Entries are packed at three-byte intervals.
00:D46A  16  16   TAX
00:D46B  16  16   LDA $0D8000,X     ; Read the low word at $0D:8000+3*group. Example group $5D selects $0D:8117, whose three bytes resolve to $0D:9E36.
00:D46F  16  16   STA $1C           ; Place its low word at D+$1C.
00:D471  16  16   LDA $0D8002,X     ; Read the bank and one extra byte from the following entry.
00:D475  16  16   STA $1E           ; Write both bytes. Only D+$1C..$1E participate in the next long-indirect access.
00:D477  16  16   PLX               ; Recover the actor base.
00:D478  16  16   PHY               ; Save the output record offset.
00:D479  16  16   LDA $17,X
00:D47B  16  16   AND #$007F        ; Use the low seven bits of actor +$17 for the second index.
00:D47E  16  16   STA $14           ; Keep the zero-extended value for multiplication.
00:D480  16  16   ASL A
00:D481  16  16   CLC
00:D482  16  16   ADC $14           ; Compute the second table displacement as three times the masked byte.
00:D484  16  16   TAY
00:D485  16  16   LDA [$1C],Y       ; Read the low word of the frame pointer via the long address at D+$1C. With group $5D and frame zero, the pair of reads resolves $10:A645.
00:D487  16  16   STA $18           ; Store the low word at D+$18.
00:D489  16  16   INY               ; Advance by one byte to overlap the previous word.
00:D48A  16  16   LDA [$1C],Y       ; Read the middle byte and bank of the same pointer.
00:D48C  16  16   STA $19           ; Finish the three-byte value at D+$18..$1A.
00:D48E  16  16   PLY               ; Restore the record byte offset.
00:D48F  16  16   LDA $18
00:D491  16  16   STA $6227,Y       ; Copy the low word to record +7.
00:D494  16  16   LDA $19
00:D496  16  16   STA $6228,Y       ; Copy the overlapping word to record +8. The final pointer spans record +7 through +9.
00:D499  16  16   SEP #$20          ; Restore byte A without narrowing X or Y.
00:D49B   8  16   RTS
```

### 00:D49C

Player insertion between the fixed slots and the final three queues.

```asm
; Source    M   X   Instruction       Interpretation
00:D49C   8  16   LDX #$09D8        ; Load the player base in word X.
00:D49F   8  16   LDA $0E,X         ; Check its +$0E byte.
00:D4A1   8  16   BEQ $00:D4A6      ; Zero suppresses this record.
00:D4A3   8  16   JSR $D42A         ; Use the common packer for the player.
00:D4A6   8  16   RTS
```

### 00:D4A7

Dispatch the first HUD action using a byte offset into a bank-local word table.

```asm
; Source    M   X   Instruction       Interpretation
00:D4A7   8  16   LDA #$00
00:D4A9   8  16   XBA               ; Clear the hidden high byte of A before the byte load and word transfer.
00:D4AA   8  16   LDA $1F22         ; Read the first action selector.
00:D4AD   8  16   TAX
00:D4AE   8  16   JMP ($D4B1,X)     ; Index the five consecutive pointer words by byte offset. The close handler uses $04.
```

### 00:D5B3

Hide the first eight OAM entries and reserve the standard HUD region.

```asm
; Source    M   X   Instruction       Interpretation
00:D5B3   8  16   LDX #$001C        ; Start at byte offset $1C for the eighth four-byte entry.
00:D5B6   8  16   LDA #$E0
00:D5B8   8  16   STA $6001,X       ; Write $E0 to the entry Y byte.
00:D5BB   8  16   DEX
00:D5BC   8  16   DEX
00:D5BD   8  16   DEX
00:D5BE   8  16   DEX
00:D5BF   8  16   BPL $00:D5B6      ; Repeat in reverse steps of four through offset zero.
00:D5C1   8  16   LDA #$04
00:D5C3   8  16   STA $1F22         ; Keep the first selector at $04.
00:D5C6   8  16   LDA #$10
00:D5C8   8  16   STA $E4           ; Start the 16-entry reservation.
00:D5CA   8  16   STZ $E5           ; Clear its high byte.
00:D5CC   8  16   LDA #$04
00:D5CE   8  16   STA $E6           ; Four high-table bytes cover 16 entries.
00:D5D0   8  16   RTS
```

### 00:D5D1

Dispatch the second HUD action.

```asm
; Source    M   X   Instruction       Interpretation
00:D5D1   8  16   LDA #$00
00:D5D3   8  16   XBA               ; Zero the hidden high byte before TAX.
00:D5D4   8  16   LDA $1F23         ; Read the second action selector.
00:D5D7   8  16   TAX
00:D5D8   8  16   JMP ($D5DB,X)     ; Index four consecutive bank-local words. The close handler uses offset $04.
```

### 00:D6D1

Hide the next eight OAM entries. The shared RTS also services the empty third-HUD case.

```asm
; Source    M   X   Instruction       Interpretation
00:D6D1   8  16   LDX #$001C        ; Start at offset $1C within the second 32-byte area.
00:D6D4   8  16   LDA #$E0
00:D6D6   8  16   STA $6021,X       ; Write $E0 to the Y byte of the next entry to hide.
00:D6D9   8  16   DEX
00:D6DA   8  16   DEX
00:D6DB   8  16   DEX
00:D6DC   8  16   DEX
00:D6DD   8  16   BPL $00:D6D4      ; Continue by four-byte steps through offset zero.
00:D6DF   8  16   LDA #$04
00:D6E1   8  16   STA $1F23         ; Keep the second selector at $04.
00:D6E4   8  16   RTS               ; Return. The branch from $D6E8 can use this same instruction.
```

### 00:D6E5

Optional HUD reservation and dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:D6E5   8  16   LDX $1F1F         ; Read a word at $1F1F.
00:D6E8   8  16   BEQ $00:D6E4      ; Null returns immediately through $D6E4 with no extra reservation.
00:D6EA   8  16   LDA #$18
00:D6EC   8  16   STA $E4           ; Otherwise reserve 24 entries.
00:D6EE   8  16   STZ $E5           ; Clear the count high byte.
00:D6F0   8  16   LDA #$06
00:D6F2   8  16   STA $E6           ; Six high-table bytes cover 24 entries.
00:D6F4   8  16   LDA #$00
00:D6F6   8  16   XBA               ; Zero the hidden accumulator byte before loading the selector.
00:D6F7   8  16   LDA $1F21         ; Read the optional action selector.
00:D6FA   8  16   TAX
00:D6FB   8  16   JMP ($D6FE,X)     ; Use its value as a byte offset into five bank-local pointer words.
```

### 00:D7E7

Hide seven entries and remove the optional HUD reference.

```asm
; Source    M   X   Instruction       Interpretation
00:D7E7   8  16   LDX #$0018        ; Seven entries span offsets zero through $18 in four-byte steps.
00:D7EA   8  16   LDA #$E0
00:D7EC   8  16   STA $6041,X       ; Write $E0 to the Y byte.
00:D7EF   8  16   DEX
00:D7F0   8  16   DEX
00:D7F1   8  16   DEX
00:D7F2   8  16   DEX
00:D7F3   8  16   BPL $00:D7EA      ; Repeat until the index underflows.
00:D7F5   8  16   STZ $1F21         ; Reset the optional action selector.
00:D7F8   8  16   STZ $1F1F         ; Clear the reference low byte.
00:D7FB   8  16   STZ $1F20         ; Clear the high byte. The next pass skips this HUD.
00:D7FE   8  16   RTS
```

### 00:D7FF

Hide the same seven entries while keeping the optional reference.

```asm
; Source    M   X   Instruction       Interpretation
00:D7FF   8  16   LDX #$0018        ; Start at offset $18, not the $1C used by the two preceding HUD loops.
00:D802   8  16   LDA #$E0
00:D804   8  16   STA $6041,X       ; Hide the current entry by its Y byte.
00:D807   8  16   DEX
00:D808   8  16   DEX
00:D809   8  16   DEX
00:D80A   8  16   DEX
00:D80B   8  16   BPL $00:D802      ; Continue in reverse four-byte steps.
00:D80D   8  16   LDA #$08
00:D80F   8  16   STA $1F21         ; Select the immediate return entry at byte offset $08 for subsequent passes.
00:D812   8  16   RTS
```

### 00:8016

Startup installs the C4 command routine before changing the data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8016   8   8   JSL $00CE41       ; Reset initialized byte widths. The preceding $00:80BE helper uses byte A and does not change M or X.
```

### 00:CE41

Install the C4 code in WRAM, descending one byte at a time.

```asm
; Source    M   X   Instruction       Interpretation
00:CE41   8   8   REP #$10          ; Widen indexes only. Byte A transfers one byte per iteration.
00:CE43   8  16   LDX #$014E        ; Begin with the inclusive final offset $014E.
00:CE46   8  16   LDA $00CCF2,X     ; Load from $00:CCF2 through $00:CE40.
00:CE4A   8  16   STA $7E2680,X     ; Store at the corresponding location in $7E:2680 through $7E:27CE.
00:CE4E   8  16   DEX
00:CE4F   8  16   BPL $00:CE46      ; Repeat through offset zero for $014F bytes in total.
00:CE51   8  16   SEP #$10          ; Restore byte indexes.
00:CE53   8   8   RTL
```

### 00:CCF2

Source address of the first relative branch in the copied code.

Executed from `7E:2680` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CCF2  7E:2680   8   8   BRL $00:CD07      ; BRL displacement $0012 reaches $00:CD07 at the ROM source and $7E:2695 when executed from $7E:2680.
```

### 00:CD07

C4 command submission at source $00:CD07, running at $7E:2695.

Executed from `7E:2695` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CD07  7E:2695   8   8   PHA               ; Keep the caller's byte A until the first register write.
00:CD08  7E:2696   8   8   LDA $007F5E
00:CD0C  7E:269A   8   8   AND #$40
00:CD0E  7E:269C   8   8   BNE $00:CD08      ; Wait for bit 6 of $00:7F5E to clear.
00:CD10  7E:269E   8   8   LDA $0000C3
00:CD14  7E:26A2   8   8   AND #$01          ; Retain bit zero only from the saved interrupt-control value.
00:CD16  7E:26A4   8   8   STA $004200       ; Temporarily write the masked value to $00:4200.
00:CD1A  7E:26A8   8   8   PLA
00:CD1B  7E:26A9   8   8   STA $007F4D       ; Send the preserved A to $00:7F4D.
00:CD1F  7E:26AD   8   8   LDA #$00
00:CD21  7E:26AF   8   8   STA $007F4E       ; Clear $00:7F4E.
00:CD25  7E:26B3   8   8   TXA
00:CD26  7E:26B4   8   8   STA $007F48       ; Send X to $00:7F48.
00:CD2A  7E:26B8   8   8   LDA $007F5E
00:CD2E  7E:26BC   8   8   AND #$40
00:CD30  7E:26BE   8   8   BNE $00:CD2A      ; Wait again for bit 6 to clear.
00:CD32  7E:26C0   8   8   TYA
00:CD33  7E:26C1   8   8   STA $007F4F       ; Send Y to $00:7F4F.
00:CD37  7E:26C5   8   8   LDA $007F5E
00:CD3B  7E:26C9   8   8   AND #$40
00:CD3D  7E:26CB   8   8   BNE $00:CD37      ; Poll bit 6 once more before returning.
00:CD3F  7E:26CD   8   8   LDA $0000C3       ; Reload the full saved control byte.
00:CD43  7E:26D1   8   8   STA $4200         ; Restore $4200 through the current data bank, assumed to map the register window.
00:CD46  7E:26D4   8   8   RTL               ; Return to the bank that called WRAM. The routine did not change register widths.
```

### 00:D6D0

Return entry selected by the second HUD action at offset $06.

```asm
; Source    M   X   Instruction       Interpretation
00:D6D0   8  16   RTS               ; Return to the display pass without changing the reservation.
```

## Sources

- `docs/parity/native-code/x2/x2-pause-return.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharpShared/Engine/Menus/X2PauseMenuController.cs`
- `XSharp/Engine/HUDLayouts.cs`
- `XSharp/Engine/NativeObjectBank.cs`

## Open questions

- XSharp/Engine/NativePauseMenu.cs uses X2PauseMenuRaster and a pause view. The controller snapshot stores a cursor and return weapon. Neither of these two paths establishes equivalence to the ROM's ordered actor records or OAM writes on close. Visual parity on this transition remains untested.
- The disassembly establishes CPU-side preparation only. C4 internals, the work performed by a nonzero $1F69, precise timing relative to NMI, and visible pixel results remain unverified.
- Each upstream queue accepts at most 32 entries, but $D42A itself does not guard against aggregate index 64 reaching the $6620 header. No conclusion about whether gameplay reaches that count or which high group and frame IDs are valid follows from these bit masks.
- With $1F6A low byte zero the branch at $D2B2 retains word indexes. If $1F6C were then nonzero the immediates at $D2E8 would not have the indicated byte widths. $05:8729 and $01:E31D set the staging flag before requesting work. This does not prove an invariant across all updates.
- The NMI transfer selector starting at ROM $08:8043 reads both $1F6A and $1F6B. A nonzero high byte with a zero low byte would select the alternate DMA source without a fresh staging copy here. Reachability of that combination is unknown.
- Queue pointers and camera accesses assume the ordinary low-memory mapping and D=0, proved for the illustrated close path. The other callers and their selector values were not traced exhaustively. The pointer examples are conditional lookups. They do not establish the group and frame selected in a particular update.
