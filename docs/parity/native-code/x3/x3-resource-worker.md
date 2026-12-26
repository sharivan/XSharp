# X3 — Staging worker, history copies and scheduling checkpoints

The USA worker enters at $00:B730 (file $003730) and ends with the jump at $00:B816 (last byte $003818). A fresh task starts native, decimal clear, DB=06, M8/X8, $98=ID, $99=0, $F9=destination and $F5=1. REP and TCD set M16/X16 and D=0. The 221 reviewed entries at $06:F732 (file $037732) point to compressed staging data. The routine has no selector bound check. It consumes exactly the input needed for the requested output. Each control group and each nonfinal copy calls $00:8187. A negative $09CE can hand the task to the scheduler. With no interrupt the return path restores DB through the saved bytes, and the final CPX leaves C clear for all accepted cursors. At the final JMP, D=0, DB=06, M8/X16, X=next free destination, Y=next source word and $F8=source bank. The stack returns to its entry depth. A is path dependent. The loop uses the flags at word width to decide when to stop, including on iterations that set M8 before testing Z.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page | $98 | 2 | Low byte selects an ID. The high byte must be zero when forming the five-byte descriptor displacement. | `00:B736`, `00:B740` |
| WRAM $7F:8000 | +2 × ID | 2 | Initial destination, written even before the first checkpoint. | `00:B745` |
| Directory $06:F732 | +5 × ID | 3 | LoROM input pointer. Overlapping loads use the high source byte twice to form Y and bank. | `00:B74A`, `00:B74E` |
| Directory $06:F732 | +5 × ID + 3 | 2 | Output length, little endian. Does not include a terminator. | `00:B755` |
| Direct page | $F5 | 1 | Busy byte cleared only at successful retirement. | `00:B814` |
| Direct page | $F6 | 3 | Long source base. Its low word is zero. The third byte increments on Y wrap. | `00:B751`, `00:B753`, `00:B777`, `00:B791`, `00:B79D`, `00:B7F5` |
| Direct page | $F9 | 2 | Input destination base. Becomes the next free offset at normal exit. | `00:B743`, `00:B75B`, `00:B7C4`, `00:B812` |
| Direct page | $FB | 2 | Outstanding bytes. A word-sized zero after either path is the only normal end condition. | `00:B758`, `00:B7BF`, `00:B7F9` |
| Direct page | $FD | 1 | Control byte shifted left. Carry set means a copy. | `00:B76F`, `00:B779` |
| Direct page | $FE | 1 | Decision slots. Final token leaves this byte undecremented. | `00:B76B`, `00:B7E2`, `00:B802` |
| Direct page | $00 | 2 | Zero-extended resource ID. Its low byte becomes the copy counter. | `00:B73B`, `00:B781`, `00:B7B1` |
| Direct page | $02 | 2 | 10-bit backwards distance in the output. | `00:B789`, `00:B795`, `00:B7A4` |
| Direct page | $04 | 2 | Copy length, explicitly zero-extended for the final subtraction. | `00:B783`, `00:B7B6`, `00:B7BD` |
| WRAM $7F:0000 | +X or +Y | 1 | Forward-staged output, also used as history by a copy. | `00:B7A9`, `00:B7AC`, `00:B7EB` |
| WRAM | $7F:D000 | 2 | Comparison word after a reference. A mismatch executes one extra NOP. A comparison with a greater word clears C, observable in the status byte saved across the next poll. | `00:B7C9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:B74B` | `32 F7` | `06` | `06:F732` | `00:B74A` | Source word at 5 × ID in DB=06. |
| `00:B74F` | `33 F7` | `06` | `06:F733` | `00:B74E` | Overlapping load of the source bank. |
| `00:B756` | `35 F7` | `06` | `06:F735` | `00:B755` | Output length. |
| `00:B763` | `87 81` | `00` | `00:8187` | `00:B762` | Before a group. |
| `00:B7DE` | `87 81` | `00` | `00:8187` | `00:B7DD` | After a nonfinal copy. |
| `00:B7E7` | `5D B7` | `00` | `00:B75D` | `00:B7E6` | Next group after a copy. |
| `00:B807` | `79 B7` | `00` | `00:B779` | `00:B806` | Remaining control bits after a literal. |
| `00:B80A` | `5D B7` | `00` | `00:B75D` | `00:B809` | Next group after a literal. |
| `00:B817` | `5A 81` | `00` | `00:815A` | `00:B816` | Task retirement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:B730

Task entry. Force native word widths and select the five-byte descriptor.

```asm
; Source    M   X   Instruction       Interpretation
00:B730   8   8   REP #$30          ; Widen A and both index registers. The caller must enter native mode with decimal arithmetic disabled.
00:B732  16  16   LDA #$0000
00:B735  16  16   TCD               ; D becomes zero, independent of the requesting task.
00:B736  16  16   LDA $98           ; Read the whole command word. The low byte selects the resource.
00:B738  16  16   AND #$00FF
00:B73B  16  16   STA $00           ; Scratch receives a zero-extended ID. The reference path overwrites its low byte later.
00:B73D  16  16   ASL A
00:B73E  16  16   TAX               ; The offset cache is indexed by twice the low ID.
00:B73F  16  16   ASL A             ; Shifting the masked byte twice clears carry even for ID FF.
00:B740  16  16   ADC $98           ; Add the original word, including $99. A clean high byte is required for 5 × ID.
00:B742  16  16   TAY
00:B743  16  16   LDA $F9
00:B745  16  16   STA $7F8000,X     ; Publish the starting X offset before reading a single control byte.
00:B749  16  16   TYX               ; Use 5 × ID as a byte displacement in bank 06.
00:B74A  16  16   LDA $F732,X       ; Source low word. It will be the initial Y.
00:B74D  16  16   TAY
00:B74E  16  16   LDA $F733,X       ; Overlapping word, high byte supplies the source bank.
00:B751  16  16   STA $F7           ; Install bank in $F8 and a temporary byte in $F7.
00:B753  16  16   STZ $F6           ; Set $F6 and $F7 to zero to make the long base bank:0000.
00:B755  16  16   LDA $F735,X       ; Little-endian count of output bytes. There is no input byte count field.
00:B758  16  16   STA $FB           ; The loop checks for zero only after writing output.
```

### 00:B75A

One saved caller bank remains on the stack for the whole job.

```asm
; Source    M   X   Instruction       Interpretation
00:B75A  16  16   PHB               ; Save the original DB until completion, including across group polls.
00:B75B  16  16   LDX $F9           ; X denotes the next offset in staging WRAM.
```

### 00:B75D

Group poll. M16 on the first pass and M8 on subsequent passes. Only fixed-width instructions occur before SEP.

```asm
; Source    M   X   Instruction       Interpretation
00:B75D  16  16   PEA $7F06         ; Push 7F, then 06. One PLB is still pending after the following pull.
00:B760  16  16   PLB               ; DB=06 for the scheduler.
00:B761  16  16   PHP               ; Preserve CPU flags and widths across the scheduling query.
00:B762  16  16   JSR $8187         ; The first poll precedes even the first control read.
```

### 00:B765

The real scheduler poll forces byte A before its normal RTS.

```asm
; Source    M   X   Instruction       Interpretation
00:B765   8  16   PLP               ; Restore the original status, including M.
```

### 00:B766

PLP returns to the incoming width. M8 on later passes gives the same PLB and SEP.

```asm
; Source    M   X   Instruction       Interpretation
00:B766  16  16   PLB               ; DB=7F for the copy and literal paths.
00:B767  16  16   SEP #$20          ; Ensure byte A and retain word X/Y.
```

### 00:B769

Start eight decisions from an MSB-first control byte.

```asm
; Source    M   X   Instruction       Interpretation
00:B769   8  16   LDA #$08
00:B76B   8  16   STA $FE           ; Initialise the group budget. Each nonfinal token spends one.
00:B76D   8  16   LDA [$F6],Y       ; Y is a full bus offset in the source bank.
00:B76F   8  16   STA $FD           ; Save the flags byte for successive left shifts.
00:B771   8  16   INY
00:B772   8  16   BNE $00:B779      ; Normally proceed directly to the high-bit test.
00:B774   8  16   LDY #$8000        ; On wrap skip the unmapped low half of the next bank.
00:B777   8  16   INC $F8           ; The bank increment is only one byte.
00:B779   8  16   ASL $FD           ; Old bit 7 enters carry. The next bit moves into position.
00:B77B   8  16   BCC $00:B7E9      ; Carry clear selects a literal.
```

### 00:B77D

Carry set. Read the upper byte twice at the same Y and consume two distinct input bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:B77D   8  16   LDA [$F6],Y       ; High six bits encode the length.
00:B77F   8  16   LSR A
00:B780   8  16   LSR A
00:B781   8  16   STA $00           ; Destructive copy counter. Zero would give a 256-byte loop.
00:B783   8  16   STA $04           ; Save the original length for subtraction after the copy.
00:B785   8  16   LDA [$F6],Y       ; Same Y as the first read. No additional source byte is consumed.
00:B787   8  16   AND #$03
00:B789   8  16   STA $03           ; High two distance bits, already masked.
00:B78B   8  16   INY
00:B78C   8  16   BNE $00:B793
00:B78E   8  16   LDY #$8000        ; Repair a wrap between the two bytes of a reference.
00:B791   8  16   INC $F8           ; Carry the logical cursor into the next LoROM bank.
00:B793   8  16   LDA [$F6],Y       ; Read all eight low bits of the distance.
00:B795   8  16   STA $02           ; Complete the little-endian scratch word at $02.
00:B797   8  16   INY
00:B798   8  16   BNE $00:B79F
00:B79A   8  16   LDY #$8000        ; Repair a wrap after the last byte of a reference.
00:B79D   8  16   INC $F8           ; Carry the source bank before temporarily reusing Y.
```

### 00:B79F

Forward copy in bank 7F. The source can enter the region being written.

```asm
; Source    M   X   Instruction       Interpretation
00:B79F   8  16   PHY               ; Save the next input position as a word.
00:B7A0   8  16   REP #$20
00:B7A2  16  16   TXA
00:B7A3  16  16   SEC
00:B7A4  16  16   SBC $02           ; Subtract the 10-bit distance from the current X, with SEC supplying no borrow.
00:B7A6  16  16   TAY               ; Y now points to staging history.
00:B7A7  16  16   SEP #$20
00:B7A9   8  16   LDA $0000,Y       ; Read one earlier output byte in DB=7F.
00:B7AC   8  16   STA $0000,X       ; Store before advancing either cursor. Overlapping copies read their own earlier writes.
00:B7AF   8  16   INX
00:B7B0   8  16   INY
00:B7B1   8  16   DEC $00           ; The counter is one byte even when the output balance exceeds 255.
00:B7B3   8  16   BNE $00:B7A9      ; No scheduling calls occur inside the copy.
```

### 00:B7B5

Subtract the length as a word, compare an independent validation value and recover the balance.

```asm
; Source    M   X   Instruction       Interpretation
00:B7B5   8  16   PLY               ; Recover the input cursor.
00:B7B6   8  16   STZ $05           ; Zero-extend the saved length at $04.
00:B7B8   8  16   REP #$20
00:B7BA  16  16   LDA $FB
00:B7BC  16  16   SEC
00:B7BD  16  16   SBC $04           ; Update the remaining output size using binary subtraction.
00:B7BF  16  16   STA $FB
00:B7C1  16  16   PHA               ; Preserve the new balance across the comparison.
00:B7C2  16  16   TXA
00:B7C3  16  16   SEC
00:B7C4  16  16   SBC $F9           ; Compute bytes produced from the original destination.
00:B7C6  16  16   CLC
00:B7C7  16  16   ADC $FB           ; Produced plus remaining normally equals the directory size.
00:B7C9  16  16   CMP $7FD000       ; Compare the caller’s validation word. This is not a branch on the remaining count.
00:B7CD  16  16   BEQ $00:B7D0      ; An equal comparison skips a NOP. PLA updates N/Z but preserves C from CMP.
00:B7CF  16  16   NOP
00:B7D0  16  16   PLA               ; Restore the remaining word and its N/Z flags. SEP does not recompute N/Z.
00:B7D1  16  16   SEP #$20
00:B7D3   8  16   BEQ $00:B80C      ; A final copy bypasses both the checkpoint and the token debit.
00:B7D5   8  16   BPL $00:B7D8      ; A negative balance also continues after one extra NOP. The verified streams never overrun.
00:B7D7   8  16   NOP
```

### 00:B7D8

Nonfinal reference. Poll even when this was the eighth token.

```asm
; Source    M   X   Instruction       Interpretation
00:B7D8   8  16   PEA $7F06         ; Preserve DB=7F under the temporary DB=06.
00:B7DB   8  16   PLB
00:B7DC   8  16   PHP
00:B7DD   8  16   JSR $8187         ; Every nonfinal copy polls, including slot eight. The PHP immediately before this call saves the comparison carry.
00:B7E0   8  16   PLP               ; Restore byte A, word indexes and saved flags.
```

### 00:B7E1

Restore staging DB and either continue the group or perform a second poll.

```asm
; Source    M   X   Instruction       Interpretation
00:B7E1   8  16   PLB               ; Back to bank 7F.
00:B7E2   8  16   DEC $FE           ; Only now consume the token from the group budget.
00:B7E4   8  16   BNE $00:B779      ; Continue with the remaining control bits when nonzero.
00:B7E6   8  16   JMP $B75D         ; At zero, poll before the next group without producing another byte.
```

### 00:B7E9

Carry clear. One byte through the long pointer and one indexed staging store.

```asm
; Source    M   X   Instruction       Interpretation
00:B7E9   8  16   LDA [$F6],Y       ; Fetch a literal at the current input cursor.
00:B7EB   8  16   STA $0000,X       ; Output one byte to WRAM at X.
00:B7EE   8  16   INX
00:B7EF   8  16   INY
00:B7F0   8  16   BNE $00:B7F7      ; Y wrap needs the same correction as a control or reference.
00:B7F2   8  16   LDY #$8000        ; Skip the low half of the new bank.
00:B7F5   8  16   INC $F8           ; Advance the long pointer bank byte.
```

### 00:B7F7

A literal decrements the balance without a validation-word comparison.

```asm
; Source    M   X   Instruction       Interpretation
00:B7F7   8  16   REP #$20
00:B7F9  16  16   DEC $FB           ; Decrement the full remaining word. SEP leaves its Z and N intact.
00:B7FB  16  16   SEP #$20
00:B7FD   8  16   BEQ $00:B80C      ; The final literal bypasses the group debit and the next control read.
00:B7FF   8  16   BPL $00:B802      ; Nonnegative balance skips the diagnostic NOP.
00:B801   8  16   NOP
00:B802   8  16   DEC $FE           ; Spend the literal’s decision slot.
00:B804   8  16   BEQ $00:B809      ; After eight decisions, go to the poll stub.
00:B806   8  16   JMP $B779         ; Other literals have no post-token poll.
```

### 00:B809

An eighth literal with output still pending jumps to the group poll.

```asm
; Source    M   X   Instruction       Interpretation
00:B809   8  16   JMP $B75D         ; Fetch a fresh group only after its poll.
```

### 00:B80C

Common completion. Retire the worker only when the unsigned cursor is safe.

```asm
; Source    M   X   Instruction       Interpretation
00:B80C   8  16   PLB               ; Remove the bottom bank save. Return to DB=06 before the bound check.
00:B80D   8  16   CPX #$8001        ; Unsigned test permits X=$8000. X1 rejects that exact value.
00:B810   8  16   BCS $00:B810      ; Self-loop on carry. Pending remains set if the bound is exceeded.
00:B812   8  16   STX $F9           ; Publish the end offset as a word.
00:B814   8  16   STZ $F5           ; Only the low byte of pending is cleared. The adjacent $F6 is already zero.
00:B816   8  16   JMP $815A         ; Tail transfer into scheduler retirement. There is no RTS from the worker.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-009043.md`
- `docs/parity/native-code/x3/x3-shared-00816e.md`
- `docs/parity/native-code/x1/x1-shared-80b301.md`
- `tools/parity/native_resource_streams.py`
- `tools/parity/native_stream_comparison.py`
- `tools/parity/test_native_stream_cpu.py`
- `EnemyExtractor/GraphicsDecoder.cs`
- `MegaEDXCore/MegaEDX/CompressionCore.cs`

## Open questions

- The X2 task has a similar loop but its entry, directory, poll and retirement PCs differ. X3 graphics extraction checks output bytes. Scheduler timing needs an X3 trace.
- MegaEDXCore CompressionCore.GFXRLE fetches the next control byte even if slot eight ended the job. Its reported length is one byte larger in 22 X3 entries. The native completion branch bypasses that read. This discrepancy can affect a subsequent cursor derived from the return value. It does not change the output of these entries.
- X1 expands groups of eight from a shared byte and optional literals. Its poll phase uses the remaining group count before decrement. The X2/X3 distance counter and post-copy poll cannot be applied to X1.
- All controlled entries use valid streams. The native loop assumes correct distances, nonzero lengths and enough staging space. The offline audit rejects malformed input. A directory entry or successful controlled run cannot establish gameplay reach, DMA consumption or scene parity.
