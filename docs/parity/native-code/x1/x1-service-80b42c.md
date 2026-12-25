# X1 — Background tile requests run in scheduler slot $20

Static X1 USA 1.0 review, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The splitter calls $80:B42C after storing its group byte. The wrapper schedules a new entry in the fixed task record at $0050, then returns. The worker reads the current stage and group at dispatch time. It emits one eight-byte transfer request for at most $0400 bytes, suspends after each request including the last, and calls $82:8011 once per completed nine-byte descriptor. A pending request can be replaced at the scheduling site, which has no busy check. With DB = $86, $A1D5 resolves to the file offset $321D5 used by MMXCore.LoadTiles. The Intro type-2 ID $16 event at $85:851C, index 73 at (4800,384), has parameter $01. Forward group 1 selects two descriptors for ten transfer requests. Reverse group 0 selects one descriptor for fourteen. These are static counts of successful queue appends, independent of extra waits or runtime interruption.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F09 | 1 | Current background group. The crossing stores a nibble and the delayed task reads the current byte, doubled for a word table. | `83:FE27`, `80:B452`, `80:B455`, `80:B458` |
| Low WRAM | $1F7A | 1 | Stage index used as a zero-extended byte. Directory lookup uses two-byte entries. | `80:B45B`, `80:B45E`, `80:B461` |
| $86:A1D5 | 2 * stage | 2 | Little-endian offset relative to the table base. The first offset $001A equals the 13 stage words in the X1 table. Stages $09 through $0C share directory $0032. No runtime upper-bound test appears in this code. | `80:B463` |
| $86:A1D5 + stage directory offset | 2 * group | 2 | Relative offset to a zero-terminated descriptor list, also based at $86:A1D5. The Intro words $004B and $0056 select $A220 and $A22B. They are offsets, not absolute ROM addresses. | `80:B467`, `80:B46A` |
| Descriptor at $86:A1D5 + X | +$00 | 2 | Unsigned byte length. Zero terminates the list. At $86:A22B the first length is $1600, followed at $86:A234 by $1000 and at $86:A23D by zero. | `80:B46E`, `80:B471`, `80:B473` |
| Descriptor at $86:A1D5 + X | +$02 | 2 | Destination in VRAM words. The two Intro group 1 bases are $3500 and $4000. A full chunk advances by $0200 words. | `80:B4AC`, `80:B4AE` |
| Descriptor at $86:A1D5 + X | +$04 | 3 | Source pointer. The low word advances by the byte offset. The bank is copied separately without carry propagation. | `80:B4B4`, `80:B4B8`, `80:B4C7` |
| Descriptor at $86:A1D5 + X | +$07 | 2 | Argument in Y to $82:8011 after all chunks in this descriptor. The two Intro group 1 descriptors both use $000C. | `80:B4DE`, `80:B4E2` |
| Task at $0030 + slot offset | +$00 | 1 | State byte. 0 is vacant, 1 starts from the registered entry, 2 waits and 3 marks a running job. This request always targets slot offset $20 at $0050. | `80:B441`, `80:8143`, `80:80AB`, `80:80DE`, `80:8118`, `80:80ED`, `80:80FC` |
| Task at $0030 + slot offset | +$01 | 1 | Ordinary state-2 countdown. The worker yields with 1 and resumes on the next visit that decrements it to zero. | `80:8107`, `80:8118`, `80:80B5`, `80:80B7` |
| Task at $0030 + slot offset | +$02 | 2 | Program-bank $80 entry address. The scheduler dispatches the background worker via low WRAM $0052. | `80:B43C`, `80:813E`, `80:80E6` |
| Task at $0030 + slot offset | +$04 | 2 | Suspended stack pointer kept separately from the initial stack. Its stacked flags determine how many bytes are popped for Y and X. | `80:811B`, `80:80F1`, `80:80F4` |
| Task at $0030 + slot offset | +$06 | 2 | Initial stack pointer from one of seven words at $86:8067. The third entry at $86:806B gives $01BF for this job. | `80:8066`, `80:8069`, `80:80E0`, `80:80E3`, `80:80E5` |
| Task at $0030 + slot offset | +$08 | 2 | Worker-local $58, initialized to descriptor byte length. After each subtraction the signed positive remainder continues and zero or a negative word finishes. | `80:B473`, `80:B48F`, `80:B4A8`, `80:B4D8` |
| Task at $0030 + slot offset | +$0A | 2 | Worker-local $5A, a byte offset starting at zero and incremented by $0400 each time. It survives task suspension. | `80:B475`, `80:B4AA`, `80:B4B8`, `80:B4C3` |
| Direct page D = 0 | +$00 | 2 | Scratch reused for twice the selector, then for the raw subtraction result. Task-local $58 and $5A retain the ongoing values across yields. | `80:B459`, `80:B467`, `80:B495`, `80:B4A6` |
| Direct page D = 0 | +$A0 | 1 | Current task offset, in multiples of $10. Start and resume set this before the worker can suspend or exit. | `80:80DA`, `80:80E9`, `80:8116`, `80:80FA` |
| Direct page D = 0 | +$A3 | 1 | Transfer queue byte cursor, incremented by eight. The LDY at $B487 reads adjacent $A4 as its high byte. The NMI loop compares its byte index to $A3 at $80:836F and clears $A3 at $80:8373. | `80:B487`, `80:B4CD`, `80:B4CF`, `80:B4D1` |
| Low WRAM | $1F25 | 1 | Shared guard. At $20 or above the worker yields and checks again. This producer never increments it. The NMI queue consumer clears it at $80:8375. | `80:B477`, `80:B47A`, `80:B47D`, `80:B480` |
| Transfer request at $0500 + Y | +$00 | 1 | Mode byte $80 for $2115. Written with word A before the destination replaces the overlapping high byte. | `80:B489`, `80:B48C`, `80:B4B1` |
| Transfer request at $0500 + Y | +$01 | 2 | VRAM word destination, descriptor base plus half the current byte offset. The $80:834A reader forwards this to $2116. | `80:B4AE`, `80:B4B1` |
| Transfer request at $0500 + Y | +$03 | 2 | Transfer size in bytes, the smaller of remaining and $0400. The $80:8350 reader forwards it to $4305. | `80:B49B`, `80:B4A3` |
| Transfer request at $0500 + Y | +$05 | 3 | Low address word followed by the bank byte. The reader at $80:8356 and $80:835E uses these for $4302 and $4304. | `80:B4BA`, `80:B4CA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:FE1D` | `E4 FD` | `83` | `83:FDE4` | `83:FE1C` | High-nibble helper for reverse crossings. |
| `83:FE2B` | `2C B4 80` | encoded | `80:B42C` | `83:FE2A` | Long request from the background splitter. |
| `80:B42D` | `30 B4` | `80` | `80:B430` | `80:B42C` | Scheduling wrapper in program bank $80. |
| `80:B43D` | `4C B4` | `80` | `80:B44C` | `80:B43C` | Immediate entry word installed at $0052 by $80:813E and eventually read by the indirect jump at $80:80E6. |
| `80:B445` | `3B 81` | `80` | `80:813B` | `80:B444` | Install the supplied entry in the selected scheduler slot. |
| `80:B483` | `00 81` | `80` | `80:8100` | `80:B482` | Suspend while the shared transfer budget is occupied. |
| `80:B4D6` | `00 81` | `80` | `80:8100` | `80:B4D5` | Unconditional yield after each published request. |
| `80:B4E3` | `11 80 82` | encoded | `82:8011` | `80:B4E2` | Run the descriptor's post-transfer service with its final word in Y. |
| `80:B4EE` | `6E B4` | `80` | `80:B46E` | `80:B4ED` | Continue at the next descriptor, keeping the updated X. |
| `80:B4F1` | `F8 80` | `80` | `80:80F8` | `80:B4F0` | Release the current task on a zero length. |
| `86:A22F` | `A0 B5 AC` | encoded | `AC:B5A0` | `80:B4B4` | First source pointer of stage $00 group 1 at descriptor +4. The worker reads its word at $B4B4 and the bank at $B4C7. |
| `86:A238` | `18 EC AC` | encoded | `AC:EC18` | `80:B4B4` | Second source pointer of stage $00 group 1, nine bytes after the first. The bank is copied independently. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:FE1A

Reverse background crossing extracts the upper selector nibble.

```asm
; Source    M   X   Instruction       Interpretation
83:FE1A  16   8   SEP #$30          ; Enter the action with a word accumulator and select byte-sized registers.
83:FE1C   8   8   JSR $FDE4         ; The helper returns the upper four bits of slot +$0B shifted down.
83:FE1F   8   8   BRA $83:FE27      ; Use the common selector write and task request.
```

### 83:FE21

Forward background crossing and shared request site.

```asm
; Source    M   X   Instruction       Interpretation
83:FE21  16   8   SEP #$30          ; Force byte A and indexes for this action.
83:FE23   8   8   LDA $0B
83:FE25   8   8   AND #$0F          ; Keep bits 0 through 3 of the event parameter.
83:FE27   8   8   STA $1F09         ; Either direction sets $1F09, without testing its old value.
83:FE2A   8   8   JSL $80B42C       ; Schedule the transfer job. The wrapper restores the caller's register widths.
83:FE2E   8   8   RTS
```

### 80:B42C

Long-call entry for the same-bank scheduling routine.

```asm
; Source    M   X   Instruction       Interpretation
80:B42C   8   8   JSR $B430         ; Call the local wrapper. The worker does not execute inline.
80:B42F   8   8   RTL
```

### 80:B430

Install the worker at the fixed task record starting at $0050.

```asm
; Source    M   X   Instruction       Interpretation
80:B430   8   8   PHX               ; Save X and Y using the requester's widths.
80:B431   8   8   PHY
80:B432   8   8   PHP               ; Save flags before changing widths.
80:B433   8   8   PHD               ; Protect the caller's direct page, which can point at a live event.
80:B434   8   8   REP #$20
80:B436  16   8   SEP #$10          ; The worker address uses word A. The scheduler offset uses byte X.
80:B438  16   8   LDA #$0000
80:B43B  16   8   TCD               ; Set D to zero.
80:B43C  16   8   LDA #$B44C        ; Set the new program-bank entry to $B44C.
80:B43F  16   8   LDX #$20          ; Choose slot offset $20 relative to $0030.
80:B441  16   8   STX $0050         ; This temporary byte store targets the same state overwritten by $813B. It does not test for a pending job.
80:B444  16   8   JSR $813B         ; Install the address at $0052 and the initial status at $0050.
80:B447  16   8   PLD               ; Restore the requester's D.
80:B448  16   8   PLP               ; Restore status before pulling the saved indexes.
```

### 80:B449

Return from the scheduling routine in the splitter caller's byte mode.

```asm
; Source    M   X   Instruction       Interpretation
80:B449   8   8   PLY               ; Pull the original byte Y and X. No transfer result is awaited.
80:B44A   8   8   PLX
80:B44B   8   8   RTS
```

### 80:813B

Register the supplied entry and mark the task ready.

```asm
; Source    M   X   Instruction       Interpretation
80:813B  16   8   PHP               ; Save the caller's width flags.
80:813C  16   8   REP #$20
80:813E  16   8   STA $32,X         ; Store the word supplied in A at slot +2.
80:8140  16   8   LDA #$0101
80:8143  16   8   STA $30,X         ; Write status 1 and secondary byte 1 together. No existing state is checked.
80:8145  16   8   PLP               ; Restore the entry flags.
```

### 80:8146

Registration return for the $B444 call.

```asm
; Source    M   X   Instruction       Interpretation
80:8146  16   8   RTS               ; Return with the supplied stack and restored widths.
```

### 80:801B

Startup establishes the normal data bank before the task setup.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load data bank $86 in byte mode.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Use $86 for ordinary absolute data reads. The tile worker inherits DB.
```

### 80:8052

Initialize scheduler stack tops from the bank-$86 word table.

```asm
; Source    M   X   Instruction       Interpretation
80:8052   8  16   REP #$30          ; Widen both register classes before clearing low memory.
80:8054  16  16   LDX #$1F9F
80:8057  16  16   STZ $00,X         ; Clear words while X steps down by two.
80:8059  16  16   DEX
80:805A  16  16   DEX
80:805B  16  16   BPL $80:8057      ; Stop after X becomes negative.
80:805D  16  16   LDX #$02FF
80:8060  16  16   TXS               ; Set the main stack pointer to $02FF.
80:8061  16  16   SEP #$10          ; Keep word A and reduce X and Y to byte indexes.
80:8063  16   8   LDX #$00
80:8065  16   8   TXY
80:8066  16   8   LDA $8067,Y       ; Read the next word beginning at $86:8067. At slot offset $20 the table word is $01BF.
80:8069  16   8   STA $36,X         ; Set the initial stack pointer at task +6.
80:806B  16   8   INY
80:806C  16   8   INY
80:806D  16   8   TXA
80:806E  16   8   CLC
80:806F  16   8   ADC #$0010        ; Advance the task offset by $10 while the table offset advances by two.
80:8072  16   8   TAX
80:8073  16   8   CPX #$70
80:8075  16   8   BNE $80:8066      ; Initialize seven records at offsets $00 through $60.
```

### 80:8099

Wait for the scheduler flag and scan the ordinary task slots.

```asm
; Source    M   X   Instruction       Interpretation
80:8099   8   8   REP #$10
80:809B   8  16   LDX #$02FF
80:809E   8  16   TXS               ; Reset the scheduler stack independently of any saved job stack.
80:809F   8  16   SEP #$30          ; Use byte-sized status, offset and delay counters.
80:80A1   8   8   LDA $0B9D
80:80A4   8   8   BEQ $80:80A1      ; Wait for nonzero $0B9D.
80:80A6   8   8   INC $0B9B         ; Increment the scheduler pass counter.
80:80A9   8   8   LDX #$00          ; Visit slots in ascending order.
80:80AB   8   8   LDA $30,X
80:80AD   8   8   CMP #$01
80:80AF   8   8   BEQ $80:80DA      ; State 1 starts a job from its registered address.
80:80B1   8   8   CMP #$02
80:80B3   8   8   BNE $80:80B9      ; States other than 1 or 2 skip ordinary dispatch.
80:80B5   8   8   DEC $31,X         ; Decrement the remaining wait count for state 2.
80:80B7   8   8   BEQ $80:80E9      ; Resume if the count has reached zero.
80:80B9   8   8   TXA
80:80BA   8   8   CLC
80:80BB   8   8   ADC #$10          ; Advance one 16-byte record.
80:80BD   8   8   TAX
80:80BE   8   8   CPX #$60
80:80C0   8   8   BEQ $80:80CC      ; The final offset $60 is handled separately.
80:80C2   8   8   CPX #$70
80:80C4   8   8   BNE $80:80AB      ; Continue through the remaining records.
80:80C6   8   8   STZ $0B9D         ; Clear the scheduler flag at the scan end.
80:80C9   8   8   JMP $8099         ; Return to the wait loop.
```

### 80:80CC

Special final slot, distinct from this task's ordinary $20 offset.

```asm
; Source    M   X   Instruction       Interpretation
80:80CC   8   8   STZ $0B9D         ; Clear the pass flag before the special dispatch.
80:80CF   8   8   LDA $30,X
80:80D1   8   8   CMP #$01
80:80D3   8   8   BEQ $80:80DA      ; Start state 1 normally.
80:80D5   8   8   BCS $80:80E9      ; Values greater than 1 resume directly without decrementing the delay counter.
80:80D7   8   8   JMP $8099         ; A zero state restarts the main loop.
```

### 80:80DA

Start a task on its own stack and jump to its stored entry.

```asm
; Source    M   X   Instruction       Interpretation
80:80DA   8   8   STX $A0           ; Publish the active task offset for yield and completion.
80:80DC   8   8   LDA #$03
80:80DE   8   8   STA $30,X         ; Set its state to 3.
80:80E0   8   8   LDA $37,X
80:80E2   8   8   XBA               ; Move the high stack byte to the hidden high accumulator half.
80:80E3   8   8   LDA $36,X
80:80E5   8   8   TCS               ; TCS installs the complete stack pointer even in byte mode.
80:80E6   8   8   JMP ($0032,X)     ; Read a little-endian entry from $80:0032 + X in the low WRAM mirror and jump in bank $80. X = $20 selects $B44C.
```

### 80:B44C

Resolve the selected list and initialize one descriptor.

```asm
; Source    M   X   Instruction       Interpretation
80:B44C   8   8   REP #$30          ; The scheduler launches this entry in byte mode. Use word A, X and Y for list access.
80:B44E  16  16   LDA #$0000
80:B451  16  16   TCD               ; Set D to zero for worker scratch and task records.
80:B452  16  16   LDA $1F09
80:B455  16  16   AND #$00FF        ; Keep the current group byte, read at dispatch rather than registration.
80:B458  16  16   ASL A
80:B459  16  16   STA $00           ; Store twice the selector as a byte offset.
80:B45B  16  16   LDA $1F7A
80:B45E  16  16   AND #$00FF        ; Use the stage byte from $1F7A.
80:B461  16  16   ASL A
80:B462  16  16   TAX
80:B463  16  16   LDA $A1D5,X       ; Read an unsigned offset at $86:A1D5 + 2*stage. Stage zero gives $001A.
80:B466  16  16   CLC
80:B467  16  16   ADC $00           ; Add the group byte offset to the stage directory offset.
80:B469  16  16   TAX
80:B46A  16  16   LDA $A1D5,X       ; Read a second relative word. Stage zero group 1 reads $0056 at $86:A1F1, yielding $86:A22B.
80:B46D  16  16   TAX
80:B46E  16  16   LDA $A1D5,X       ; X remains relative to $A1D5. This first word is a length in bytes.
80:B471  16  16   BEQ $80:B4F0      ; A zero length exits the task without a transfer or a post-step.
80:B473  16  16   STA $58           ; Save the remaining length.
80:B475  16  16   STZ $5A           ; Reset the source byte offset for this descriptor.
```

### 80:B477

Delay appending while the shared budget byte is at least $20.

```asm
; Source    M   X   Instruction       Interpretation
80:B477  16  16   LDA $1F25
80:B47A  16  16   AND #$00FF        ; Test only $1F25, ignoring the adjacent high byte.
80:B47D  16  16   CMP #$0020
80:B480  16  16   BCC $80:B487      ; An unsigned value below 32 admits one transfer request.
80:B482  16  16   JSR $8100         ; Otherwise suspend for a scheduling pass with both index registers preserved.
80:B485  16  16   BRA $80:B477      ; On resumption recheck the budget. This branch never publishes a partial request.
```

### 80:B487

Build the queue header and handle the last short chunk.

```asm
; Source    M   X   Instruction       Interpretation
80:B487  16  16   LDY $A3           ; Read both $A3 and $A4 into Y. With $A4 zero this is the byte cursor in the $0500 queue.
80:B489  16  16   LDA #$0080
80:B48C  16  16   STA $0500,Y       ; Store $0080. Only the low byte remains as the increment mode after the overlapping destination write.
80:B48F  16  16   LDA $58
80:B491  16  16   SEC
80:B492  16  16   SBC #$0400        ; Compute remaining minus $0400 modulo 65536.
80:B495  16  16   STA $00           ; Keep that subtraction even if it borrowed.
80:B497  16  16   BCS $80:B4A0      ; No borrow selects a full 1024-byte transfer, including exact equality.
80:B499  16  16   LDA $58
80:B49B  16  16   STA $0503,Y       ; On borrow write the old remaining count, strictly below 1024, as this transfer's size.
80:B49E  16  16   BRA $80:B4A6      ; Rejoin the normal header construction.
```

### 80:B4A0

Append one eight-byte transfer and yield even on the final chunk.

```asm
; Source    M   X   Instruction       Interpretation
80:B4A0  16  16   LDA #$0400
80:B4A3  16  16   STA $0503,Y       ; Write the full chunk size at queue offset +3.
80:B4A6  16  16   LDA $00
80:B4A8  16  16   STA $58           ; Set remaining to the raw word difference from the subtraction.
80:B4AA  16  16   LDA $5A
80:B4AC  16  16   LSR A             ; Convert the current byte offset into a VRAM word offset.
80:B4AD  16  16   CLC
80:B4AE  16  16   ADC $A1D7,X       ; Add the descriptor's VRAM base in words.
80:B4B1  16  16   STA $0501,Y       ; Publish the destination at +1, overwriting the temporary high byte of the mode store.
80:B4B4  16  16   LDA $A1D9,X       ; Read the low 16 source address bits at descriptor +4.
80:B4B7  16  16   CLC
80:B4B8  16  16   ADC $5A           ; Add the byte offset to this word without carrying into the bank.
80:B4BA  16  16   STA $0505,Y       ; Write the source word at queue +5.
80:B4BD  16  16   LDA $5A
80:B4BF  16  16   CLC
80:B4C0  16  16   ADC #$0400
80:B4C3  16  16   STA $5A           ; Advance the descriptor offset by $0400 even for a short final transfer.
80:B4C5  16  16   SEP #$20          ; Change only the accumulator width.
80:B4C7   8  16   LDA $A1DB,X
80:B4CA   8  16   STA $0507,Y       ; Copy the original bank from descriptor +6 to queue +7.
80:B4CD   8  16   TYA
80:B4CE   8  16   CLC
80:B4CF   8  16   ADC #$08          ; Use byte arithmetic for the next queue offset.
80:B4D1   8  16   STA $A3           ; Update only $A3 after completing the request.
80:B4D3   8  16   REP #$20          ; Return to word A before the yield.
80:B4D5  16  16   JSR $8100         ; Suspend the current task. Completion is checked only on resumption.
```

### 80:B4D8

Finish or continue the current descriptor after resumption.

```asm
; Source    M   X   Instruction       Interpretation
80:B4D8  16  16   LDA $58
80:B4DA  16  16   BEQ $80:B4DE      ; Exactly zero finishes a full final chunk.
80:B4DC  16  16   BPL $80:B477      ; Only a positive signed remainder attempts another chunk. A negative remainder represents the final short transfer in these lists.
80:B4DE  16  16   LDY $A1DC,X       ; Read the word at descriptor +7 as the next service's Y argument.
80:B4E1  16  16   PHX               ; Preserve the descriptor offset across the service.
80:B4E2  16  16   JSL $828011       ; Call the post-transfer service once per descriptor. Its PHP and PLP restore the caller's word widths.
80:B4E6  16  16   PLX               ; Recover the descriptor offset.
80:B4E7  16  16   TXA
80:B4E8  16  16   CLC
80:B4E9  16  16   ADC #$0009        ; Advance exactly nine bytes.
80:B4EC  16  16   TAX
80:B4ED  16  16   JMP $B46E         ; Read the next length, including the zero terminator.
```

### 80:B4F0

Finish the entire list.

```asm
; Source    M   X   Instruction       Interpretation
80:B4F0  16  16   JMP $80F8         ; Tail jump to clear the active task record.
```

### 80:8100

Save the word-sized indexes and flags on the worker's task stack.

```asm
; Source    M   X   Instruction       Interpretation
80:8100  16  16   PHX               ; Push X and Y at their current widths.
80:8101  16  16   PHY
80:8102  16  16   PHP               ; Save the original status for the task's resume path.
80:8103  16  16   REP #$20
80:8105  16  16   SEP #$10          ; Reduce the scheduler's index width to eight bits.
80:8107  16   8   LDA #$0102        ; Encode state 2 in the low byte and delay 1 in the high byte.
80:810A  16   8   BRA $80:8116      ; Use the common scheduler suspension code.
```

### 80:8116

Publish the delayed state and saved stack pointer.

```asm
; Source    M   X   Instruction       Interpretation
80:8116  16   8   LDX $A0           ; Recover the current slot offset from $A0.
80:8118  16   8   STA $30,X         ; Set state 2 with a countdown of 1 for these callers.
80:811A  16   8   TSC               ; Read the stack pointer after X, Y and P have been pushed.
80:811B  16   8   STA $34,X         ; Save it at task +4.
80:811D  16   8   SEP #$30
80:811F   8   8   BRA $80:80B9      ; Continue scanning the following task instead of returning immediately.
```

### 80:80E9

Resume a delayed task when its ordinary countdown reaches zero.

```asm
; Source    M   X   Instruction       Interpretation
80:80E9   8   8   STX $A0           ; Restore the active slot index.
80:80EB   8   8   LDA #$03
80:80ED   8   8   STA $30,X         ; Set state 3 for running.
80:80EF   8   8   REP #$30
80:80F1  16  16   LDA $34,X         ; Read the saved task stack pointer.
80:80F3  16  16   TCS               ; Switch to the suspended stack.
80:80F4  16  16   PLP               ; Recover the flags saved by $80:8102. Both worker yields restore M = X = 16.
```

### 80:80F5

Worker-specific resume after restoring word indexes.

```asm
; Source    M   X   Instruction       Interpretation
80:80F5  16  16   PLY               ; Pull the saved Y then X using their original widths.
80:80F6  16  16   PLX
80:80F7  16  16   RTS               ; The saved return resumes at $80:B485 or $80:B4D8 depending on the yield site.
```

### 80:80F8

Release the active scheduler slot.

```asm
; Source    M   X   Instruction       Interpretation
80:80F8  16  16   SEP #$30          ; Switch to byte mode independent of the exiting worker's widths.
80:80FA   8   8   LDX $A0
80:80FC   8   8   STZ $30,X         ; Clear the state only. The saved entry and stack fields can remain.
80:80FE   8   8   BRA $80:80B9      ; Continue with the following task.
```

## Sources

- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.Tests/StreamedSplitterTests.cs`
- `docs/parity/native-code/x1/x1-camera-lock.md`

## Open questions

- MMXCore.LoadTiles reconstructs a snapshot with earlier banks still resident. The worker follows only the selected list and defers work between chunks. StreamedSplitterTests covers the Intro crossing and retirement, not the scheduler delay, overlapping requests or NMI consumption.
- The worker reads $A3 as a word but publishes only the low byte. $A4 is a separate cursor in the NMI handler at $80:8378. An ordinary $0500 queue address therefore requires a zero high byte here. No proof of mutual exclusion with the $0600 queue or capacity under concurrent producers is claimed.
- A task yield saves the stack pointer, flags and indexes. It does not preserve A, DB or D here. The standard DB = $86, D = 0 context is assumed at dispatch. Replacing a suspended job and exact latency relative to NMI require runtime evidence.
- No graphics, palette payloads or presentation were examined. The post-transfer call and NMI consumer are separate services. The $1F25 guard is distinct from a check of free queue entries.
