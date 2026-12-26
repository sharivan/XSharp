# X2 — Staging worker, history copies and scheduling checkpoints

The USA worker enters at $00:B25E (file $00325E) and ends with the jump at $00:B344 (last byte $003346). A fresh task starts native, decimal clear, DB=06, M8/X8, $98=ID, $99=0, $F9=destination and $F5=1. REP and TCD set M16/X16 and D=0. The 165 reviewed entries at $06:FA01 (file $037A01) point to compressed staging data. The routine has no selector bound check. It consumes exactly the input needed for the requested output. Each control group and each nonfinal copy calls $00:8184. A negative $09CE can hand the task to the scheduler. With no interrupt the return path restores DB through the saved bytes, and the final CPX leaves C clear for all accepted cursors. At the final JMP, D=0, DB=06, M8/X16, X=next free destination, Y=next source word and $F8=source bank. The stack returns to its entry depth. A is path dependent. The loop uses the flags at word width to decide when to stop, including on iterations that set M8 before testing Z.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page | $98 | 2 | Low byte selects an ID. The high byte must be zero when forming the five-byte descriptor displacement. | `00:B264`, `00:B26E` |
| WRAM $7F:8000 | +2 × ID | 2 | Initial destination, written even before the first checkpoint. | `00:B273` |
| Directory $06:FA01 | +5 × ID | 3 | LoROM input pointer. Overlapping loads use the high source byte twice to form Y and bank. | `00:B278`, `00:B27C` |
| Directory $06:FA01 | +5 × ID + 3 | 2 | Output length, little endian. Does not include a terminator. | `00:B283` |
| Direct page | $F5 | 1 | Busy byte cleared only at successful retirement. | `00:B342` |
| Direct page | $F6 | 3 | Long source base. Its low word is zero. The third byte increments on Y wrap. | `00:B27F`, `00:B281`, `00:B2A5`, `00:B2BF`, `00:B2CB`, `00:B323` |
| Direct page | $F9 | 2 | Input destination base. Becomes the next free offset at normal exit. | `00:B271`, `00:B289`, `00:B2F2`, `00:B340` |
| Direct page | $FB | 2 | Outstanding bytes. A word-sized zero after either path is the only normal end condition. | `00:B286`, `00:B2ED`, `00:B327` |
| Direct page | $FD | 1 | Control byte shifted left. Carry set means a copy. | `00:B29D`, `00:B2A7` |
| Direct page | $FE | 1 | Decision slots. Final token leaves this byte undecremented. | `00:B299`, `00:B310`, `00:B330` |
| Direct page | $00 | 2 | Zero-extended resource ID. Its low byte becomes the copy counter. | `00:B269`, `00:B2AF`, `00:B2DF` |
| Direct page | $02 | 2 | 10-bit backwards distance in the output. | `00:B2B7`, `00:B2C3`, `00:B2D2` |
| Direct page | $04 | 2 | Copy length, explicitly zero-extended for the final subtraction. | `00:B2B1`, `00:B2E4`, `00:B2EB` |
| WRAM $7F:0000 | +X or +Y | 1 | Forward-staged output, also used as history by a copy. | `00:B2D7`, `00:B2DA`, `00:B319` |
| WRAM | $7F:D000 | 2 | Comparison word after a reference. A mismatch executes one extra NOP. A comparison with a greater word clears C, observable in the status byte saved across the next poll. | `00:B2F7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:B279` | `01 FA` | `06` | `06:FA01` | `00:B278` | Source word at 5 × ID in DB=06. |
| `00:B27D` | `02 FA` | `06` | `06:FA02` | `00:B27C` | Overlapping load of the source bank. |
| `00:B284` | `04 FA` | `06` | `06:FA04` | `00:B283` | Output length. |
| `00:B291` | `84 81` | `00` | `00:8184` | `00:B290` | Before a group. |
| `00:B30C` | `84 81` | `00` | `00:8184` | `00:B30B` | After a nonfinal copy. |
| `00:B315` | `8B B2` | `00` | `00:B28B` | `00:B314` | Next group after a copy. |
| `00:B335` | `A7 B2` | `00` | `00:B2A7` | `00:B334` | Remaining control bits after a literal. |
| `00:B338` | `8B B2` | `00` | `00:B28B` | `00:B337` | Next group after a literal. |
| `00:B345` | `57 81` | `00` | `00:8157` | `00:B344` | Task retirement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:B25E

Task entry. Force native word widths and select the five-byte descriptor.

```asm
; Source    M   X   Instruction       Interpretation
00:B25E   8   8   REP #$30          ; Widen A and both index registers. The caller must enter native mode with decimal arithmetic disabled.
00:B260  16  16   LDA #$0000
00:B263  16  16   TCD               ; D becomes zero, independent of the requesting task.
00:B264  16  16   LDA $98           ; Read the whole command word. The low byte selects the resource.
00:B266  16  16   AND #$00FF
00:B269  16  16   STA $00           ; Scratch receives a zero-extended ID. The reference path overwrites its low byte later.
00:B26B  16  16   ASL A
00:B26C  16  16   TAX               ; The offset cache is indexed by twice the low ID.
00:B26D  16  16   ASL A             ; Shifting the masked byte twice clears carry even for ID FF.
00:B26E  16  16   ADC $98           ; Add the original word, including $99. A clean high byte is required for 5 × ID.
00:B270  16  16   TAY
00:B271  16  16   LDA $F9
00:B273  16  16   STA $7F8000,X     ; Publish the starting X offset before reading a single control byte.
00:B277  16  16   TYX               ; Use 5 × ID as a byte displacement in bank 06.
00:B278  16  16   LDA $FA01,X       ; Source low word. It will be the initial Y.
00:B27B  16  16   TAY
00:B27C  16  16   LDA $FA02,X       ; Overlapping word, high byte supplies the source bank.
00:B27F  16  16   STA $F7           ; Install bank in $F8 and a temporary byte in $F7.
00:B281  16  16   STZ $F6           ; Set $F6 and $F7 to zero to make the long base bank:0000.
00:B283  16  16   LDA $FA04,X       ; Little-endian count of output bytes. There is no input byte count field.
00:B286  16  16   STA $FB           ; The loop checks for zero only after writing output.
```

### 00:B288

One saved caller bank remains on the stack for the whole job.

```asm
; Source    M   X   Instruction       Interpretation
00:B288  16  16   PHB               ; Save the original DB until completion, including across group polls.
00:B289  16  16   LDX $F9           ; X denotes the next offset in staging WRAM.
```

### 00:B28B

Group poll. M16 on the first pass and M8 on subsequent passes. Only fixed-width instructions occur before SEP.

```asm
; Source    M   X   Instruction       Interpretation
00:B28B  16  16   PEA $7F06         ; Push 7F, then 06. One PLB is still pending after the following pull.
00:B28E  16  16   PLB               ; DB=06 for the scheduler.
00:B28F  16  16   PHP               ; Preserve CPU flags and widths across the scheduling query.
00:B290  16  16   JSR $8184         ; The first poll precedes even the first control read.
```

### 00:B293

The real scheduler poll forces byte A before its normal RTS.

```asm
; Source    M   X   Instruction       Interpretation
00:B293   8  16   PLP               ; Restore the original status, including M.
```

### 00:B294

PLP returns to the incoming width. M8 on later passes gives the same PLB and SEP.

```asm
; Source    M   X   Instruction       Interpretation
00:B294  16  16   PLB               ; DB=7F for the copy and literal paths.
00:B295  16  16   SEP #$20          ; Ensure byte A and retain word X/Y.
```

### 00:B297

Start eight decisions from an MSB-first control byte.

```asm
; Source    M   X   Instruction       Interpretation
00:B297   8  16   LDA #$08
00:B299   8  16   STA $FE           ; Initialise the group budget. Each nonfinal token spends one.
00:B29B   8  16   LDA [$F6],Y       ; Y is a full bus offset in the source bank.
00:B29D   8  16   STA $FD           ; Save the flags byte for successive left shifts.
00:B29F   8  16   INY
00:B2A0   8  16   BNE $00:B2A7      ; Normally proceed directly to the high-bit test.
00:B2A2   8  16   LDY #$8000        ; On wrap skip the unmapped low half of the next bank.
00:B2A5   8  16   INC $F8           ; The bank increment is only one byte.
00:B2A7   8  16   ASL $FD           ; Old bit 7 enters carry. The next bit moves into position.
00:B2A9   8  16   BCC $00:B317      ; Carry clear selects a literal.
```

### 00:B2AB

Carry set. Read the upper byte twice at the same Y and consume two distinct input bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:B2AB   8  16   LDA [$F6],Y       ; High six bits encode the length.
00:B2AD   8  16   LSR A
00:B2AE   8  16   LSR A
00:B2AF   8  16   STA $00           ; Destructive copy counter. Zero would give a 256-byte loop.
00:B2B1   8  16   STA $04           ; Save the original length for subtraction after the copy.
00:B2B3   8  16   LDA [$F6],Y       ; Same Y as the first read. No additional source byte is consumed.
00:B2B5   8  16   AND #$03
00:B2B7   8  16   STA $03           ; High two distance bits, already masked.
00:B2B9   8  16   INY
00:B2BA   8  16   BNE $00:B2C1
00:B2BC   8  16   LDY #$8000        ; Repair a wrap between the two bytes of a reference.
00:B2BF   8  16   INC $F8           ; Carry the logical cursor into the next LoROM bank.
00:B2C1   8  16   LDA [$F6],Y       ; Read all eight low bits of the distance.
00:B2C3   8  16   STA $02           ; Complete the little-endian scratch word at $02.
00:B2C5   8  16   INY
00:B2C6   8  16   BNE $00:B2CD
00:B2C8   8  16   LDY #$8000        ; Repair a wrap after the last byte of a reference.
00:B2CB   8  16   INC $F8           ; Carry the source bank before temporarily reusing Y.
```

### 00:B2CD

Forward copy in bank 7F. The source can enter the region being written.

```asm
; Source    M   X   Instruction       Interpretation
00:B2CD   8  16   PHY               ; Save the next input position as a word.
00:B2CE   8  16   REP #$20
00:B2D0  16  16   TXA
00:B2D1  16  16   SEC
00:B2D2  16  16   SBC $02           ; Subtract the 10-bit distance from the current X, with SEC supplying no borrow.
00:B2D4  16  16   TAY               ; Y now points to staging history.
00:B2D5  16  16   SEP #$20
00:B2D7   8  16   LDA $0000,Y       ; Read one earlier output byte in DB=7F.
00:B2DA   8  16   STA $0000,X       ; Store before advancing either cursor. Overlapping copies read their own earlier writes.
00:B2DD   8  16   INX
00:B2DE   8  16   INY
00:B2DF   8  16   DEC $00           ; The counter is one byte even when the output balance exceeds 255.
00:B2E1   8  16   BNE $00:B2D7      ; No scheduling calls occur inside the copy.
```

### 00:B2E3

Subtract the length as a word, compare an independent validation value and recover the balance.

```asm
; Source    M   X   Instruction       Interpretation
00:B2E3   8  16   PLY               ; Recover the input cursor.
00:B2E4   8  16   STZ $05           ; Zero-extend the saved length at $04.
00:B2E6   8  16   REP #$20
00:B2E8  16  16   LDA $FB
00:B2EA  16  16   SEC
00:B2EB  16  16   SBC $04           ; Update the remaining output size using binary subtraction.
00:B2ED  16  16   STA $FB
00:B2EF  16  16   PHA               ; Preserve the new balance across the comparison.
00:B2F0  16  16   TXA
00:B2F1  16  16   SEC
00:B2F2  16  16   SBC $F9           ; Compute bytes produced from the original destination.
00:B2F4  16  16   CLC
00:B2F5  16  16   ADC $FB           ; Produced plus remaining normally equals the directory size.
00:B2F7  16  16   CMP $7FD000       ; Compare the caller’s validation word. This is not a branch on the remaining count.
00:B2FB  16  16   BEQ $00:B2FE      ; An equal comparison skips a NOP. PLA updates N/Z but preserves C from CMP.
00:B2FD  16  16   NOP
00:B2FE  16  16   PLA               ; Restore the remaining word and its N/Z flags. SEP does not recompute N/Z.
00:B2FF  16  16   SEP #$20
00:B301   8  16   BEQ $00:B33A      ; A final copy bypasses both the checkpoint and the token debit.
00:B303   8  16   BPL $00:B306      ; A negative balance also continues after one extra NOP. The verified streams never overrun.
00:B305   8  16   NOP
```

### 00:B306

Nonfinal reference. Poll even when this was the eighth token.

```asm
; Source    M   X   Instruction       Interpretation
00:B306   8  16   PEA $7F06         ; Preserve DB=7F under the temporary DB=06.
00:B309   8  16   PLB
00:B30A   8  16   PHP
00:B30B   8  16   JSR $8184         ; Every nonfinal copy polls, including slot eight. The PHP immediately before this call saves the comparison carry.
00:B30E   8  16   PLP               ; Restore byte A, word indexes and saved flags.
```

### 00:B30F

Restore staging DB and either continue the group or perform a second poll.

```asm
; Source    M   X   Instruction       Interpretation
00:B30F   8  16   PLB               ; Back to bank 7F.
00:B310   8  16   DEC $FE           ; Only now consume the token from the group budget.
00:B312   8  16   BNE $00:B2A7      ; Continue with the remaining control bits when nonzero.
00:B314   8  16   JMP $B28B         ; At zero, poll before the next group without producing another byte.
```

### 00:B317

Carry clear. One byte through the long pointer and one indexed staging store.

```asm
; Source    M   X   Instruction       Interpretation
00:B317   8  16   LDA [$F6],Y       ; Fetch a literal at the current input cursor.
00:B319   8  16   STA $0000,X       ; Output one byte to WRAM at X.
00:B31C   8  16   INX
00:B31D   8  16   INY
00:B31E   8  16   BNE $00:B325      ; Y wrap needs the same correction as a control or reference.
00:B320   8  16   LDY #$8000        ; Skip the low half of the new bank.
00:B323   8  16   INC $F8           ; Advance the long pointer bank byte.
```

### 00:B325

A literal decrements the balance without a validation-word comparison.

```asm
; Source    M   X   Instruction       Interpretation
00:B325   8  16   REP #$20
00:B327  16  16   DEC $FB           ; Decrement the full remaining word. SEP leaves its Z and N intact.
00:B329  16  16   SEP #$20
00:B32B   8  16   BEQ $00:B33A      ; The final literal bypasses the group debit and the next control read.
00:B32D   8  16   BPL $00:B330      ; Nonnegative balance skips the diagnostic NOP.
00:B32F   8  16   NOP
00:B330   8  16   DEC $FE           ; Spend the literal’s decision slot.
00:B332   8  16   BEQ $00:B337      ; After eight decisions, go to the poll stub.
00:B334   8  16   JMP $B2A7         ; Other literals have no post-token poll.
```

### 00:B337

An eighth literal with output still pending jumps to the group poll.

```asm
; Source    M   X   Instruction       Interpretation
00:B337   8  16   JMP $B28B         ; Fetch a fresh group only after its poll.
```

### 00:B33A

Common completion. Retire the worker only when the unsigned cursor is safe.

```asm
; Source    M   X   Instruction       Interpretation
00:B33A   8  16   PLB               ; Remove the bottom bank save. Return to DB=06 before the bound check.
00:B33B   8  16   CPX #$8001        ; Unsigned test permits X=$8000. X1 rejects that exact value.
00:B33E   8  16   BCS $00:B33E      ; Self-loop on carry. Pending remains set if the bound is exceeded.
00:B340   8  16   STX $F9           ; Publish the end offset as a word.
00:B342   8  16   STZ $F5           ; Only the low byte of pending is cleared. The adjacent $F6 is already zero.
00:B344   8  16   JMP $8157         ; Tail transfer into scheduler retirement. There is no RTS from the worker.
```

## Sources

- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-shared-0081bd.md`
- `docs/parity/native-code/x1/x1-shared-80b301.md`
- `tools/parity/native_resource_streams.py`
- `tools/parity/native_stream_comparison.py`
- `tools/parity/test_native_stream_cpu.py`
- `EnemyExtractor/GraphicsDecoder.cs`
- `MegaEDXCore/MegaEDX/CompressionCore.cs`
- `XSharp.Gameplay.X2/X2GraphicsDecodeTask.cs`
- `XSharp.Gameplay.X2/X2GraphicsDecodeCpuTask.cs`

## Open questions

- The X2GraphicsDecodeCpuTask comparison checks every output and the ordered positions of all polls for a clean run. Elapsed master cycles and interruptions still need a separately calibrated trace.
- MegaEDXCore CompressionCore.GFXRLE fetches the next control byte even if slot eight ended the job. Its reported length is one byte larger in 23 X2 entries. The native completion branch bypasses that read. This discrepancy can affect a subsequent cursor derived from the return value. It does not change the output of these entries.
- X1 expands groups of eight from a shared byte and optional literals. Its poll phase uses the remaining group count before decrement. The X2/X3 distance counter and post-copy poll cannot be applied to X1.
- All controlled entries use valid streams. The native loop assumes correct distances, nonzero lengths and enough staging space. The offline audit rejects malformed input. A directory entry or successful controlled run cannot establish gameplay reach, DMA consumption or scene parity.
