# X2 — Dynamic tile queue, budget stalls and the post-transfer palette call

At $00:B110, file $00B110, the job started at $00:B101 has set D to zero, M16 and X16. DBR is $06 and decimal mode is clear. The preceding code in x2-event-15 stored twice the low byte of $1F19 at direct word $00. This continuation reads the stage from $1FAD when the worker runs. Two offsets relative to $06:9D6A locate the first descriptor. Every descriptor publishes one queue entry per admitted visit to the transfer loop. The worker also yields after the final chunk. A zero length jumps to task retirement with A zero, Z set and X still relative to the directory. This is a scheduler transfer with no local RTS. The job can remain suspended indefinitely if the caller never lowers the transfer budget.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page zero | $00 | 2 | Twice the group byte until lookup. Later the signed residual after subtracting $0400. | `00:B11C`, `00:B14A`, `00:B15B` |
| Task at $0050 | +$08 | 2 | Remaining bytes before a publication or signed residual after it. | `00:B128`, `00:B144`, `00:B15D`, `00:B18D` |
| Task at $0050 | +$0A | 2 | Source byte displacement. Destination displacement is half of this. | `00:B12A`, `00:B15F`, `00:B16D`, `00:B178` |
| Low WRAM | $1FAD | 1 | Stage number. Upper byte of the actual read is masked away. | `00:B110` |
| Low WRAM | $1F38 | 1 | Guard byte. Values $40..FF repeat the wait. | `00:B12C`, `00:B132` |
| Low WRAM | $00A4 | 2 | Read as a word, incremented only in the low byte. | `00:B13C`, `00:B186` |
| $0500 + Y | +$00 | 8 | Mode byte, destination word, size word, then a 24-bit source. | `00:B141`, `00:B150`, `00:B158`, `00:B166`, `00:B16F`, `00:B17F` |
| $06:9D6A + X | +$00 | 2 | Even length in bytes for the checked records, zero for a terminator. | `00:B123` |
| $06:9D6A + X | +$02 | 2 | VRAM base in words. | `00:B163` |
| $06:9D6A + X | +$04 | 3 | Source address with independent bank byte. | `00:B169`, `00:B17C` |
| $06:9D6A + X | +$07 | 2 | Byte offset passed in Y to the palette dispatcher. | `00:B193` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:B119` | `6A 9D` | `06` | `06:9D6A` | `00:B118` | Stage words. |
| `00:B120` | `6A 9D` | `06` | `06:9D6A` | `00:B11F` | Selector words relative to the same base. |
| `00:B124` | `6A 9D` | `06` | `06:9D6A` | `00:B123` | First descriptor field. |
| `06:9DB4` | `60 AD 2B` | encoded | `2B:AD60` | `00:B169` | Stage 00 selector 01. The bank byte is loaded at $00:B17C. |
| `06:9DBF` | `80 9F 2B` | encoded | `2B:9F80` | `00:B169` | Stage 00 selector 02, first record. |
| `06:9DC8` | `60 AD 2B` | encoded | `2B:AD60` | `00:B169` | The second record reuses the first selector's source. |
| `00:B138` | `5F 81` | `00` | `00:815F` | `00:B137` | Wait without publishing. |
| `00:B18B` | `5F 81` | `00` | `00:815F` | `00:B18A` | Suspend after publication. |
| `00:B198` | `11 80 01` | encoded | `01:8011` | `00:B197` | No X-relative palette adjustment. |
| `00:B1A3` | `23 B1` | `00` | `00:B123` | `00:B1A2` | Descriptor loop. |
| `00:B1A6` | `57 81` | `00` | `00:8157` | `00:B1A5` | Task exit. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:B110

Select the list. The 13 stage words end at $06:9D84. The first descriptor area starts at $06:9DA0.

```asm
; Source    M   X   Instruction       Interpretation
00:B110  16  16   LDA $1FAD         ; Read the word containing the current stage after the selector has already been sampled.
00:B113  16  16   AND #$00FF        ; Discard the adjacent byte. There is no directory length check.
00:B116  16  16   ASL A             ; Double the stage in word width.
00:B117  16  16   TAX               ; Use X as the first relative byte index.
00:B118  16  16   LDA $9D6A,X       ; Read the stage offset. The first is $001A.
00:B11B  16  16   CLC               ; The carry from the shift is not part of the selector.
00:B11C  16  16   ADC $00           ; Add twice the saved selector. The table offset and record offset have the same origin.
00:B11E  16  16   TAX               ; Index the second table.
00:B11F  16  16   LDA $9D6A,X       ; Read the displacement of a record or an empty two-byte terminator.
00:B122  16  16   TAX               ; Retain this relative index across the chunk loop.
```

### 00:B123

Begin a nine-byte descriptor or terminate at the zero word.

```asm
; Source    M   X   Instruction       Interpretation
00:B123  16  16   LDA $9D6A,X       ; Read a byte count, not a count of VRAM words.
00:B126  16  16   BEQ $00:B1A5      ; Z set retires the task without another queue or palette request.
00:B128  16  16   STA $58           ; Initialize the remaining count in the task record.
00:B12A  16  16   STZ $5A           ; The source displacement starts at zero for each descriptor.
```

### 00:B12C

Re-read the budget until admitted. A blocked pass produces no header.

```asm
; Source    M   X   Instruction       Interpretation
00:B12C  16  16   LDA $1F38         ; Read both bytes but only use the first.
00:B12F  16  16   AND #$00FF        ; Keep the budget byte.
00:B132  16  16   CMP #$0040        ; Compare unsigned with 64. X1 compares with 32 while X3 also uses 64.
00:B135  16  16   BCC $00:B13C      ; Carry clear skips the wait at 63 or below.
00:B137  16  16   JSR $815F         ; Yield the current task, preserving the descriptor and its remaining count.
00:B13A  16  16   BRA $00:B12C      ; Resume with the guard, including after several consecutive stalls.
```

### 00:B13C

Choose the final short length or the full transfer size by the borrow flag.

```asm
; Source    M   X   Instruction       Interpretation
00:B13C  16  16   LDY $A4           ; Load Y16 from $A4 and $A5. The observed queue convention requires a zero high byte.
00:B13E  16  16   LDA #$0080        ; Prepare the queue mode and a temporary zero byte.
00:B141  16  16   STA $0500,Y       ; Store the word. The subsequent destination overwrites the high byte.
00:B144  16  16   LDA $58           ; Restore the descriptor remainder.
00:B146  16  16   SEC               ; No incoming borrow.
00:B147  16  16   SBC #$0400        ; Subtract 1,024 bytes and retain the wrap for the post-yield sign test.
00:B14A  16  16   STA $00           ; Save the raw difference. STA leaves the carry unchanged.
00:B14C  16  16   BCS $00:B155      ; Carry set admits a full chunk, including the exact-size case.
00:B14E  16  16   LDA $58           ; On borrow use the original count, still below 1,024.
00:B150  16  16   STA $0503,Y       ; Publish the shortened size at offset three.
00:B153  16  16   BRA $00:B15B      ; Rejoin with the difference still at $00.
```

### 00:B155

Finish the eight-byte header. Source and destination advance in different units.

```asm
; Source    M   X   Instruction       Interpretation
00:B155  16  16   LDA #$0400        ; Select a full 1,024-byte chunk.
00:B158  16  16   STA $0503,Y       ; Store the actual transfer size as a word.
00:B15B  16  16   LDA $00           ; Recover the difference from the earlier subtraction.
00:B15D  16  16   STA $58           ; A negative signed difference will finish after the mandatory suspension.
00:B15F  16  16   LDA $5A           ; Get the current byte offset, always a multiple of $0400.
00:B161  16  16   LSR A             ; Convert the offset to VRAM words.
00:B162  16  16   CLC               ; Exclude any bit shifted out of the byte offset.
00:B163  16  16   ADC $9D6C,X       ; Add the destination at descriptor +2.
00:B166  16  16   STA $0501,Y       ; Write the destination at header +1.
00:B169  16  16   LDA $9D6E,X       ; Load the near source address at descriptor +4.
00:B16C  16  16   CLC               ; Clear the destination carry.
00:B16D  16  16   ADC $5A           ; Add the byte displacement, with no propagation to the bank byte.
00:B16F  16  16   STA $0505,Y       ; Store the near source at header +5.
00:B172  16  16   LDA $5A           ; Re-read the unscaled offset.
00:B174  16  16   CLC               ; Clear the source addition carry.
00:B175  16  16   ADC #$0400        ; Step by a full chunk even when this was the shortened last one.
00:B178  16  16   STA $5A           ; Commit the next offset.
00:B17A  16  16   SEP #$20          ; Switch to M8, retaining X16 and Y16.
00:B17C   8  16   LDA $9D70,X       ; Fetch the fixed bank byte at descriptor +6.
00:B17F   8  16   STA $0507,Y       ; Complete the header at +7.
00:B182   8  16   TYA               ; Transfer the low queue cursor to A.
00:B183   8  16   CLC               ; No initial carry for the byte addition.
00:B184   8  16   ADC #$08          ; Advance by eight modulo 256. A starting cursor of $F8 publishes zero.
00:B186   8  16   STA $A4           ; Replace only the low byte of the queue cursor.
00:B188   8  16   REP #$20          ; Return to M16 for the scheduler and the signed remainder.
00:B18A  16  16   JSR $815F         ; Suspend once for every published header, including the last.
```

### 00:B18D

On completion run the unadjusted palette program once, then advance nine bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:B18D  16  16   LDA $58           ; Inspect the raw difference after resuming.
00:B18F  16  16   BEQ $00:B193      ; Exact multiple ends this descriptor.
00:B191  16  16   BPL $00:B12C      ; A positive remainder retries the budget guard. A negative final difference falls through.
00:B193  16  16   LDY $9D71,X       ; Read the palette directory byte offset at +7. Every bounded X2 record uses $000C.
00:B196  16  16   PHX               ; Protect the current 16-bit relative record index.
00:B197  16  16   JSL $018011       ; The plain palette entry resolves $06:83A2. The first count is zero, so the pending flag changes with no color data copied.
00:B19B  16  16   PLX               ; Restore the descriptor index after the RTL.
00:B19C  16  16   TXA               ; Compute the next displacement in A16.
00:B19D  16  16   CLC               ; Discard flags from the palette call.
00:B19E  16  16   ADC #$0009        ; Skip length, destination, long source and palette offset.
00:B1A1  16  16   TAX               ; Keep X relative to the table base.
00:B1A2  16  16   JMP $B123         ; Process a second record or its zero terminator.
```

### 00:B1A5

Transfer to the common scheduler return path.

```asm
; Source    M   X   Instruction       Interpretation
00:B1A5  16  16   JMP $8157         ; The length test left Z set. Unlike X3, no extra bit in $1F5D is cleared here.
```

## Sources

- `docs/parity/native-code/x2/x2-event-15.md`
- `docs/parity/native-code/x2/x2-shared-00c46e.md`
- `docs/parity/native-code/x2/x2-service-018011.md`
- `docs/parity/native-code/x1/x1-service-80b42c.md`
- `docs/parity/native-code/x3/x3-event-09.md`
- `docs/parity/native-tile-programs/x2.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `tools/parity/test_native_tile_programs.py`

## Open questions

- Test stage 00 selectors 00, 01 and 02 with high bytes set beside both selector and stage. Their publication counts are 0, 5 and 9. Selector 02 has a 480-byte final chunk in the first descriptor and a 320-byte tail in the second. Run both sides of the 64-unit guard. A queue cursor at $F8 exercises byte wrap. The test drains the queue at suspensions and checks the actual empty palette program.
- MMXCore.LoadTiles accumulates all selections through the checkpoint index and rotates the VRAM base by $2000 bytes. Native code submits one list per job. For X2, selector 02 writes the same region as 01 plus an earlier segment. The equal snapshot alone cannot establish which selectors ran before a checkpoint.
- The scheduler hooks stand in for consumer progress. Check queue contention, interrupt timing, background changes and effective display in a live trace. The register contract stops at the JMP to $00:8157.
