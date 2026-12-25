# X3 — Gravity Beetle BG2 transfers and alternating scroll

X3 USA revision byte $00, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Static parsing of all 15 ROM streams and exported event lists found type 2 ID $05 only in Gravity Beetle. The seven-byte records at $3C:D9BB and $3C:DC61 match package rows 34 and 124 at (2560,2944) and (6560,384), with parameters $00 and $01. Camera admission allocates a 16-byte slot in $1D18 through $1E17. Both placements wait for player X at least 2560, then reject any other occupied slot with the same ID. No local branch tests the marker parameter. The two passes at $00:DB5D and $00:DB7E establish byte registers before calling the low-bank mirror of the veneer. Nonzero $1F2A selects the latter, which requires the sign bit set here during loading and cleared before scrolling. For unchanged stage and selectors, the object worker uses $08:8623, stage offset $00B4 and selector $13 to read $0434 at $08:86FD and reach $08:8A57. The companion tile task queues four $0400-byte chunks from $7F:0000 into VRAM words $5800 through $5FFF and yields after each one. Once released, the controller adds camera X minus previous camera X minus tick parity to the BG2 horizontal word. The first scroll step is a separate dispatch after release. The foreground layout variant is selected elsewhere.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot at D | +$00 | 1 | Slot status. The regular pass admits nonzero status, while the restricted pass requires bit 7. Initialization ORs in $80 and the flag-complete transition clears only that bit. | `03:C4FB`, `03:C55F` |
| Type 2 slot at D | +$01 | 1 | Primary dispatch offset in bytes. Zero waits for player X, two selects the secondary machine and four retires. This routine itself sets only two. | `03:C4CF`, `03:C4D1`, `03:C4F5` |
| Type 2 slot at D | +$02 | 1 | Secondary dispatch offset in bytes. Zero queues the object task, two queues the tile task, four waits for completion and six updates scroll. Every successful transition ends its pass. | `03:C4F7`, `03:C519`, `03:C51B`, `03:C545`, `03:C553`, `03:C563` |
| Type 2 slot at D | +$03 | 1 | Holds the old $1F18 selector after the first task gate opens. The handler contains no later read of this byte. | `03:C52E` |
| Type 2 slot at D | +$05 | 2 | Word cleared on initialization. No comparison uses the marker X from this slot. | `03:C505` |
| Type 2 slot at D | +$08 | 2 | Word cleared on initialization independently of the marker Y. | `03:C507` |
| Low WRAM | $09DD | 2 | Player X in integer pixels, compared unsigned against $0A00. Waiting below that coordinate does not rearm the marker. | `03:C4DC`, `03:C4DF`, `03:C4E4` |
| Low WRAM | $1E99 | 1 | BG2 follow mode. Set to $0C at successful initialization before either transfer. | `03:C4F0` |
| Low WRAM | $00B9 | 4 | Two words for the BG2 horizontal and vertical scroll shadows, reset in reverse address order. | `03:C4FF`, `03:C502` |
| Low WRAM | $1E9D | 2 | Accumulated horizontal BG2 position in pixels, initialized to zero then advanced using modulo-65536 arithmetic. | `03:C509`, `03:C58A`, `03:C595` |
| Low WRAM | $1EA0 | 2 | Vertical BG2 position word, initialized to zero and left alone by the active scroll step. | `03:C50C` |
| Low WRAM | $1F18 | 1 | Object selector. Its old value is saved and selector $13 replaces it once the first wait succeeds. | `03:C52B`, `03:C532` |
| Low WRAM | $1F19 | 1 | Tile selector one is written before the object task. Its later consumer reads the shared selector rather than a second local copy. | `03:C537`, `03:C54D` |
| Low WRAM | $0040 | 1 | Object task status. Zero permits the first request and later permits the tile request. These are two distinct waits. | `03:C526`, `03:C529`, `03:C548`, `03:C54B` |
| Low WRAM | $1F61 | 1 | Additional resource selector. Set to $68 after the first request and cleared on explicit state-four cleanup. Duplicate retirement skips that clear. | `03:C540`, `03:C512`, `03:C4EC` |
| Low WRAM | $1F5D | 1 | Bit 2 means the tile task remains pending. Only clearing this bit releases the status sign-bit hold. | `03:C556`, `03:C559`, `03:C55B`, `00:B5B1`, `00:B674` |
| Low WRAM | $09CC | 2 | Tick word. Only bit zero affects the horizontal step, even when the camera is stationary. | `03:C572`, `03:C575` |
| Low WRAM | $1E5D | 2 | Current horizontal camera coordinate in pixels. | `03:C580` |
| Low WRAM | $1E7A | 2 | Previous horizontal camera coordinate, subtracted from the current word. | `03:C584` |
| Low WRAM | $0000 | 2 | Parity correction word during the scroll helper. An absolute address, distinct from slot status and state. | `03:C56F`, `03:C57D`, `03:C58E` |
| Low WRAM | $0002 | 2 | Camera displacement scratch until overwritten with the updated BG2 position. This does not modify the slot's secondary state. | `03:C587`, `03:C592`, `03:C598` |
| Low WRAM | $0050 | 4 | Scheduler slot prefix for the tile worker. A temporary $20 write precedes the installation of status word $0101 and a bank-zero code word at $0052. | `00:B5BC`, `00:B5BF`, `00:B5C1`, `00:B5C4` |
| Bank $06 | $A085 | 2 | The stage and then selector index two-byte offsets relative to this address. Stage 3 gives $0032, selector one gives $0088, and the transfer list starts at $06:A10D. The offsets themselves omit the base. | `00:B5D2`, `00:B5DB`, `00:B5E3`, `00:B5E7`, `00:B5EA`, `00:B5EE` |
| Stage 3 selector one at $06:A10D | +$00 | 2 | Size in bytes, $1000. The sole nine-byte record is followed by a zero size at $06:A116. | `00:B5EE`, `00:B5F1`, `00:B669` |
| Stage 3 selector one at $06:A10D | +$02 | 2 | VRAM destination word $5800. Each full chunk advances the VRAM address by $0200 words. | `00:B62C`, `00:B62E`, `00:B631` |
| Stage 3 selector one at $06:A10D | +$04 | 3 | WRAM source $7F:0000. The four chunks use byte offsets $0000, $0400, $0800 and $0C00. The bank is copied independently, so no carry propagates into it. | `00:B634`, `00:B638`, `00:B63A`, `00:B647`, `00:B64A` |
| Stage 3 selector one at $06:A10D | +$07 | 2 | Word $000C supplied to the palette service after the final chunk resumes. | `00:B65E`, `00:B662` |
| Low WRAM | $1F38 | 1 | Low byte checked against $40 before enqueue. Values at or above $40 produce extra yields without changing the destination. | `00:B5F7`, `00:B5FA`, `00:B5FD`, `00:B600`, `00:B602` |
| Low WRAM | $0058 | 4 | Remaining byte count and byte displacement, both little-endian words. Each iteration subtracts $0400 from the first and adds $0400 to the second. | `00:B5F3`, `00:B5F5`, `00:B628`, `00:B643`, `00:B658` |
| Low WRAM | $0500 + Y | 8 | One queued transfer at byte cursor Y. Mode at offset zero, VRAM word at one, length in bytes at three, low source address at five and bank at seven. The cursor advances by eight. | `00:B607`, `00:B60C`, `00:B61B`, `00:B623`, `00:B631`, `00:B63A`, `00:B64A`, `00:B651` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F72F` | `CF C4 03` | encoded | `03:C4CF` | `80:F72E` | Long call into the Gravity Beetle background controller. ID $05 is the sixth two-byte entry in the type 2 directory. |
| `03:C4D4` | `DA C4` | `03` | `03:C4DA` | `03:C4D1` | Primary offset zero waits for the player and checks for another active copy. |
| `03:C4D6` | `19 C5` | `03` | `03:C519` | `03:C4D1` | Primary offset two selects the loading and scrolling state machine. |
| `03:C4D8` | `12 C5` | `03` | `03:C512` | `03:C4D1` | Primary offset four clears the shared byte and retires the event. |
| `03:C4E8` | `E8 D3 04` | encoded | `04:D3E8` | `03:C4E7` | Scan sixteen type 2 slots for another occupied record with the same event ID. |
| `03:C516` | `17 D9 02` | encoded | `02:D917` | `03:C515` | Tail jump to marker rearm and retirement, reached from the explicit cleanup state or duplicate rejection. |
| `03:C51E` | `26 C5` | `03` | `03:C526` | `03:C51B` | Secondary offset 0 selects the handler to request object and tiles. |
| `03:C520` | `48 C5` | `03` | `03:C548` | `03:C51B` | Secondary offset 2 selects the handler to issue the second transfer call. |
| `03:C522` | `56 C5` | `03` | `03:C556` | `03:C51B` | Secondary offset 4 selects the handler to wait on bit 2. |
| `03:C524` | `66 C5` | `03` | `03:C566` | `03:C51B` | Secondary offset 6 selects the handler to update the horizontal BG2 position. |
| `03:C53B` | `DC B1 00` | encoded | `00:B1DC` | `03:C53A` | Long-call entry for the object transfer task. The wrapper installs the worker at $00:B1FC. |
| `03:C54E` | `A5 B5 00` | encoded | `00:B5A5` | `03:C54D` | Long-call entry for the tile task. Sets the pending bit and schedules $00:B5CC. |
| `03:C569` | `6D C5` | `03` | `03:C56D` | `03:C568` | Update the BG2 word using camera motion and the low tick bit. |
| `00:B5A6` | `A9 B5` | `00` | `00:B5A9` | `00:B5A5` | Save the caller and install the tile worker. |
| `00:B5C5` | `A3 81` | `00` | `00:81A3` | `00:B5C4` | Install the bank-zero worker at scheduler offset $20. |
| `00:B603` | `62 81` | `00` | `00:8162` | `00:B602` | Save the tile task context and defer a busy iteration. |
| `00:B656` | `62 81` | `00` | `00:8162` | `00:B655` | Yield after a chunk. The scheduler restores processor status before resuming. |
| `00:B663` | `5B 80 01` | encoded | `01:805B` | `00:B662` | Apply the completed record's palette service argument. |
| `00:B66E` | `EE B5` | `00` | `00:B5EE` | `00:B66D` | Return to the size test after advancing to the next transfer record. |
| `00:B678` | `5A 81` | `00` | `00:815A` | `00:B677` | Exit the active task through the scheduler in bank zero. |
| `06:A111` | `00 00 7F` | encoded | `7F:0000` | `00:B634` | Stage 3 selector one uses this WRAM source for $1000 bytes. The worker reads the low word here and the bank separately at $00:B647. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F72E

Type 2 ID $05 veneer, with the slot base in D.

```asm
; Source    M   X   Instruction       Interpretation
80:F72E   8   8   JSL $03C4CF       ; The stage dispatcher reaches this long call through the $F72E word at $80:F6D9. The low bank mirror resolves to the same code.
80:F732   8   8   RTS               ; RTS returns to the event dispatcher. The ordinary path has byte indexes and retirement leaves 16-bit indexes. RTS is width independent.
```

### 03:C4CF

Dispatch on an even byte offset in the event slot.

```asm
; Source    M   X   Instruction       Interpretation
03:C4CF   8   8   LDX $01           ; Read the primary state as an eight-bit table offset.
03:C4D1   8   8   JMP ($C4D4,X)     ; Jump through one of three bank-$03 words. The caller supplies the offset without a local bound check.
```

### 03:C4DA

Check the player's unsigned integer X position on every initialization pass.

```asm
; Source    M   X   Instruction       Interpretation
03:C4DA   8   8   REP #$20          ; Widen A only. The event offset remains eight bits.
03:C4DC  16   8   LDA $09DD         ; Use the player's integer X coordinate at $09DD, independent of the marker position.
03:C4DF  16   8   CMP #$0A00        ; Compare against $0A00, or 2560 pixels.
03:C4E2  16   8   SEP #$20          ; Restore byte A without changing carry.
03:C4E4   8   8   BCS $03:C4E7      ; Carry set includes equality. The duplicate search runs only after this threshold is reached.
03:C4E6   8   8   RTL               ; Below the threshold the event remains in its initial state.
```

### 03:C4E7

Reject another same-ID slot or initialize the shared BG2 state.

```asm
; Source    M   X   Instruction       Interpretation
03:C4E7   8   8   JSL $04D3E8       ; Find other occupied type 2 slots with matching ID. The helper returns a byte offset in Y and restores byte widths.
03:C4EB   8   8   TYA               ; Convert the duplicate-list byte count into the zero flag.
03:C4EC   8   8   BNE $03:C515      ; Any other match joins the retirement jump at $03:C515. This bypasses the shared $1F61 clear.
03:C4EE   8   8   LDA #$0C
03:C4F0   8   8   STA $1E99         ; Select BG2 follow mode $0C, identified as Hold by the existing stage review.
03:C4F3   8   8   LDA #$02
03:C4F5   8   8   STA $01           ; Enter primary state two for the next dispatch.
03:C4F7   8   8   STZ $02           ; Initialize the secondary offset to zero.
03:C4F9   8   8   LDA #$80
03:C4FB   8   8   TSB $00           ; Set bit 7 of the status byte while preserving the low bits.
03:C4FD   8   8   REP #$20          ; Clear word-sized positions and shadows.
03:C4FF  16   8   STZ $00BB         ; Reset the BG2 vertical scroll shadow.
03:C502  16   8   STZ $00B9         ; Reset the BG2 horizontal scroll shadow.
03:C505  16   8   STZ $05           ; Clear slot offsets five and six.
03:C507  16   8   STZ $08           ; Clear slot offsets eight and nine.
03:C509  16   8   STZ $1E9D         ; Reset the horizontal BG2 position.
03:C50C  16   8   STZ $1EA0         ; Reset the vertical BG2 position.
03:C50F  16   8   SEP #$20          ; Return to byte A before leaving initialization.
03:C511   8   8   RTL               ; Loading cannot begin until another dispatch.
```

### 03:C512

Cleanup and duplicate rejection share the same tail jump.

```asm
; Source    M   X   Instruction       Interpretation
03:C512   8   8   STZ $1F61         ; Primary offset four alone clears $1F61.
03:C515   8   8   JML $02D917       ; Rearm the source marker when present and clear the active slot through the common long return.
```

### 03:C519

Choose one of four loading and scrolling handlers.

```asm
; Source    M   X   Instruction       Interpretation
03:C519   8   8   LDX $02           ; Read the secondary state as an even byte offset.
03:C51B   8   8   JMP ($C51E,X)     ; Jump through the bank-$03 word table. This path writes offsets zero, two, four and six.
```

### 03:C526

Wait for a free object transfer task before changing the shared selectors.

```asm
; Source    M   X   Instruction       Interpretation
03:C526   8   8   LDA $0040         ; Read the task byte at absolute $0040, independent of the event direct page.
03:C529   8   8   BNE $03:C547      ; A busy task returns with the saved selector, transfer requests and substate untouched.
03:C52B   8   8   LDA $1F18         ; Read the previous object selector.
03:C52E   8   8   STA $03           ; Save that byte in slot offset three. This handler does not restore it before retirement.
03:C530   8   8   LDA #$13
03:C532   8   8   STA $1F18         ; Use object selector $13.
03:C535   8   8   LDA #$01
03:C537   8   8   STA $1F19         ; Select tile transfer one before submitting the object request.
03:C53A   8   8   JSL $00B1DC       ; Enter the object task wrapper. Its saved direct page and status are restored on return.
03:C53E   8   8   LDA #$68
03:C540   8   8   STA $1F61         ; Write $68 to the shared byte. A duplicate cannot reach this write or its matching explicit clear.
03:C543   8   8   LDA #$02
03:C545   8   8   STA $02           ; The next pass waits in secondary state two.
03:C547   8   8   RTL               ; End the current pass on either outcome.
```

### 03:C548

Wait again on the object task before submitting a tile request.

```asm
; Source    M   X   Instruction       Interpretation
03:C548   8   8   LDA $0040         ; Read the same $0040 byte checked by the first substate.
03:C54B   8   8   BNE $03:C555      ; Return without advancing while the object task is active.
03:C54D   8   8   JSL $00B5A5       ; Queue the tile transfer through a wrapper that sets bit 2 of $1F5D.
03:C551   8   8   LDA #$04
03:C553   8   8   STA $02           ; Move to offset four for the separate flag test.
03:C555   8   8   RTL               ; No fallthrough into the completion test.
```

### 03:C556

Wait for the tile transfer flag before relinquishing restricted-pass eligibility.

```asm
; Source    M   X   Instruction       Interpretation
03:C556   8   8   LDA $1F5D         ; Read the shared transfer flags.
03:C559   8   8   BIT #$04          ; Test only bit 2. Other bits do not block this transition.
03:C55B   8   8   BNE $03:C565      ; If pending, retain bit 7 of the slot status and remain at offset four.
03:C55D   8   8   LDA #$80
03:C55F   8   8   TRB $00           ; Clear bit 7 without clearing the occupied low bits. This slot no longer qualifies for the sign-only dispatcher.
03:C561   8   8   LDA #$06
03:C563   8   8   STA $02           ; Advance to the scrolling substate.
03:C565   8   8   RTL               ; The first scroll update requires another eligible pass.
```

### 03:C566

Run one scroll update per eligible dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:C566   8   8   SEP #$20          ; Select eight-bit A before the short call.
03:C568   8   8   JSR $C56D         ; The local helper widens both registers then restores byte widths.
03:C56B   8   8   RTL               ; Return without changing either state offset.
```

### 03:C56D

Apply camera displacement and a one-pixel correction on odd ticks.

```asm
; Source    M   X   Instruction       Interpretation
03:C56D   8   8   REP #$30          ; Use word arithmetic. The absolute scratch words are distinct from slot offsets zero and two.
03:C56F  16  16   STZ $0000         ; Initialize the correction to zero.
03:C572  16  16   LDA $09CC         ; Read the tick word.
03:C575  16  16   AND #$0001        ; Only its parity participates.
03:C578  16  16   BEQ $03:C580      ; An even tick skips the store of one.
03:C57A  16  16   LDA #$0001
03:C57D  16  16   STA $0000         ; An odd tick subtracts one pixel regardless of camera direction.
03:C580  16  16   LDA $1E5D         ; Read the current camera X.
03:C583  16  16   SEC               ; Start subtraction without an incoming borrow.
03:C584  16  16   SBC $1E7A         ; Subtract the previous camera X as a wrapping word. Leftward motion gives a negative displacement in two's complement.
03:C587  16  16   STA $0002         ; Save the camera delta temporarily.
03:C58A  16  16   LDA $1E9D         ; Read the accumulated horizontal BG2 position.
03:C58D  16  16   SEC
03:C58E  16  16   SBC $0000         ; Subtract the parity correction.
03:C591  16  16   CLC               ; Discard the subtraction carry before adding the delta.
03:C592  16  16   ADC $0002         ; Add the full camera displacement, with no clamp or divide.
03:C595  16  16   STA $1E9D         ; Persist the low sixteen bits of the result.
03:C598  16  16   STA $0002         ; Replace the temporary displacement with the new BG2 position.
03:C59B  16  16   TXA               ; Transfer X to A after the stores. The result in A does not hold the new position.
03:C59C  16  16   BRA $03:C5A1      ; Jump past the adjacent unused return sequence to the actual epilogue.
```

### 03:C5A1

Restore byte widths and return to the active substate.

```asm
; Source    M   X   Instruction       Interpretation
03:C5A1  16  16   SEP #$30          ; Set both register-width flags.
03:C5A3   8   8   RTS               ; RTS resumes at $03:C56B for the long return.
```

### 00:B5A5

Submit a tile task through the long-call wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:B5A5   8   8   JSR $B5A9         ; The caller comes from the second transfer gate with byte registers.
00:B5A8   8   8   RTL               ; The inner routine has restored the slot direct page and byte widths.
```

### 00:B5A9

Mark the tile transfer pending and install the worker before returning.

```asm
; Source    M   X   Instruction       Interpretation
00:B5A9   8   8   PHX
00:B5AA   8   8   PHY
00:B5AB   8   8   PHP               ; Save status before changing widths.
00:B5AC   8   8   PHD               ; Save the event-slot direct page.
00:B5AD   8   8   SEP #$20
00:B5AF   8   8   LDA #$04
00:B5B1   8   8   TSB $1F5D         ; Set bit 2 of $1F5D without changing other bits. The event will poll this flag.
00:B5B4   8   8   REP #$20          ; Widen A to install a 16-bit task address.
00:B5B6  16   8   SEP #$10          ; Keep X byte-sized for the scheduler offset.
00:B5B8  16   8   LDA #$0000
00:B5BB  16   8   TCD               ; Select direct page zero for the scheduler.
00:B5BC  16   8   LDA #$B5CC        ; Load the worker address $B5CC in program bank zero.
00:B5BF  16   8   LDX #$20          ; Choose scheduler offset $20.
00:B5C1  16   8   STX $0050         ; Mark the selected scheduler slot.
00:B5C4  16   8   JSR $81A3         ; The scheduler writes the worker word at $32 + X and $0101 at $30 + X, giving $0052 and $0050 here.
00:B5C7  16   8   PLD               ; Restore the direct page of the type 2 slot.
00:B5C8  16   8   PLP               ; Restore the saved status before pulling registers.
```

### 00:B5C9

Recover the original byte indexes on the event path.

```asm
; Source    M   X   Instruction       Interpretation
00:B5C9   8   8   PLY               ; Pull Y with the saved index width.
00:B5CA   8   8   PLX               ; Pull X with the same width.
00:B5CB   8   8   RTS               ; Resume the long-call wrapper.
```

### 00:B5CC

Resolve stage and selector when the scheduler starts the tile task.

```asm
; Source    M   X   Instruction       Interpretation
00:B5CC   8   8   REP #$30          ; The fresh-task jump at $00:8148 enters with byte widths. Widen both registers on entry.
00:B5CE  16  16   LDA #$0000
00:B5D1  16  16   TCD               ; Select direct page zero independently of the original event slot.
00:B5D2  16  16   LDA $1F19         ; Load the current shared tile selector. This read occurs in the scheduled task.
00:B5D5  16  16   AND #$00FF        ; Use only the low byte.
00:B5D8  16  16   ASL A
00:B5D9  16  16   STA $00           ; Store twice the selector as a byte offset.
00:B5DB  16  16   LDA $1FAE         ; Read the stage number and its neighbor.
00:B5DE  16  16   AND #$00FF        ; Keep only the stage byte before doubling it.
00:B5E1  16  16   ASL A
00:B5E2  16  16   TAX
00:B5E3  16  16   LDA $A085,X       ; Bank $06 stage directory at $A085. Stage 3 reads $0032 at $06:A08B.
00:B5E6  16  16   CLC
00:B5E7  16  16   ADC $00           ; Add twice the selector. Selector one gives $0034 in stage 3.
00:B5E9  16  16   TAX
00:B5EA  16  16   LDA $A085,X       ; Read the record-list offset relative to the same base. $06:A0B9 yields $0088.
00:B5ED  16  16   TAX
00:B5EE  16  16   LDA $A085,X       ; The list starts at $06:A10D for this pair. Read its byte-count word at each record boundary.
00:B5F1  16  16   BEQ $00:B670      ; A zero word ends the list and branches directly to the flag clear.
00:B5F3  16  16   STA $58           ; Initialize the remaining byte count.
00:B5F5  16  16   STZ $5A           ; Initialize the byte offset within this record.
00:B5F7  16  16   LDA $1F38         ; Poll a shared byte through a word load and mask.
00:B5FA  16  16   AND #$00FF
00:B5FD  16  16   CMP #$0040        ; Compare its low byte with $40.
00:B600  16  16   BCC $00:B607      ; Allow enqueue only below the unsigned threshold.
00:B602  16  16   JSR $8162         ; Yield without changing this record when the shared gate is closed.
```

### 00:B605

Retry the same gate after the scheduler restores status and indexes.

```asm
; Source    M   X   Instruction       Interpretation
00:B605  16  16   BRA $00:B5F7      ; Retry before touching the queue.
```

### 00:B607

Build an eight-byte queue entry and handle a short final chunk.

```asm
; Source    M   X   Instruction       Interpretation
00:B607  16  16   LDY $A4           ; Read the current queue byte offset from $A4.
00:B609  16  16   LDA #$0080
00:B60C  16  16   STA $0500,Y       ; Start the entry with mode $80. The following zero byte is overwritten by the destination word.
00:B60F  16  16   LDA $58           ; Read the unprocessed byte count.
00:B611  16  16   SEC
00:B612  16  16   SBC #$0400        ; Subtract the maximum chunk of $0400 bytes.
00:B615  16  16   STA $00           ; Keep the candidate remainder, including underflow on a short final chunk.
00:B617  16  16   BCS $00:B620      ; Carry set includes exactly $0400 remaining.
00:B619  16  16   LDA $58
00:B61B  16  16   STA $0503,Y       ; For a short final chunk use the original remaining byte count.
00:B61E  16  16   BRA $00:B626      ; Join destination and source setup.
```

### 00:B620

Use the full chunk size for every chunk in stage 3 selector one.

```asm
; Source    M   X   Instruction       Interpretation
00:B620  16  16   LDA #$0400        ; Each full chunk is 1024 bytes.
00:B623  16  16   STA $0503,Y       ; Write the two-byte length at queue offset three.
```

### 00:B626

Queue one transfer per iteration, yield and advance by the nine-byte record stride.

```asm
; Source    M   X   Instruction       Interpretation
00:B626  16  16   LDA $00
00:B628  16  16   STA $58           ; Save the subtracted remainder.
00:B62A  16  16   LDA $5A           ; Read the byte displacement from the start of the transfer.
00:B62C  16  16   LSR A             ; Divide by two for the destination's VRAM word units.
00:B62D  16  16   CLC
00:B62E  16  16   ADC $A087,X       ; Add the base VRAM word from record offset two.
00:B631  16  16   STA $0501,Y       ; For this stage the four queued destinations are $5800, $5A00, $5C00 and $5E00.
00:B634  16  16   LDA $A089,X       ; Read the low word of the source address at record offset four.
00:B637  16  16   CLC
00:B638  16  16   ADC $5A           ; Add the byte displacement within the same source bank.
00:B63A  16  16   STA $0505,Y       ; Store the computed source word at queue offset five.
00:B63D  16  16   LDA $5A
00:B63F  16  16   CLC
00:B640  16  16   ADC #$0400        ; Advance the displacement by $0400 irrespective of the final chunk size.
00:B643  16  16   STA $5A           ; Persist the displacement before yielding.
00:B645  16  16   SEP #$20          ; Switch to byte A to copy the source bank and advance the queue.
00:B647   8  16   LDA $A08B,X       ; Fetch the bank at record offset six independently of the address addition.
00:B64A   8  16   STA $0507,Y       ; Store the bank in the last byte of the queue entry.
00:B64D   8  16   TYA
00:B64E   8  16   CLC
00:B64F   8  16   ADC #$08          ; Advance by eight bytes in byte arithmetic.
00:B651   8  16   STA $A4           ; Only the low byte of the queue cursor is written here.
00:B653   8  16   REP #$20          ; Restore word A before the scheduler call.
00:B655  16  16   JSR $8162         ; Yield after every chunk, including the fourth and final one for this selector.
00:B658  16  16   LDA $58           ; Reload remaining size after resumption.
00:B65A  16  16   BEQ $00:B65E      ; Exact exhaustion proceeds to the trailing action.
00:B65C  16  16   BPL $00:B5F7      ; Positive remainder retries the queue gate. A negative remainder from a short chunk falls through.
00:B65E  16  16   LDY $A08C,X       ; Read the final two-byte palette service argument. Stage 3 selector one supplies $000C.
00:B661  16  16   PHX               ; Preserve the record offset across the long call.
00:B662  16  16   JSL $01805B       ; Submit the palette request once per completed record.
00:B666  16  16   PLX               ; Recover the directory offset with restored word indexes.
00:B667  16  16   TXA
00:B668  16  16   CLC
00:B669  16  16   ADC #$0009        ; Advance by nine bytes to the next record.
00:B66C  16  16   TAX               ; For the reviewed pair, the next size word at $06:A116 is zero.
```

### 00:B66D

Test the next entry in the selected list.

```asm
; Source    M   X   Instruction       Interpretation
00:B66D  16  16   JMP $B5EE         ; Loop through the size test with the incremented directory offset.
```

### 00:B670

Release the event's transfer gate at list termination.

```asm
; Source    M   X   Instruction       Interpretation
00:B670  16  16   SEP #$20          ; Shrink A only for the byte flag operation.
00:B672   8  16   LDA #$04
00:B674   8  16   TRB $1F5D         ; Clear bit 2 of $1F5D. The event can now leave secondary offset four on its next dispatch.
00:B677   8  16   JMP $815A         ; Tail jump to the scheduler's task retirement path.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x3-event-review.md`
- `docs/levels/x3-open-event-audit.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp/Engine/Entities/Logical/BackgroundFollow.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Entities/Logical/ScrollingOverlay.cs`
- `XSharp.Tests/NativeLevelAnimationTests.cs`
- `docs/levels/native-level-animation.md`
- `docs/levels/entity-proximity-activation.md`

## Open questions

- Static code and package review only. No live traversal establishes camera admission times, availability of a free slot, the number of scheduler delays, visual output or the tick parity on entry.
- The handler never writes primary offset four. Its external trigger remains unresolved. Duplicate rejection jumps past the $1F61 clear. The code saves the old object selector but does not restore it along either local exit path.
- The duplicate helper at $04:D3E8 checks whether the two-byte word containing status and state is nonzero, then compares byte +$0A against the caller and excludes its own direct page. It does not require that the other controller has completed loading. The retirement path at $02:D917 may rearm a nonzero marker pointer at +$0C and clears slot words at offsets zero, two and fourteen.
- The exported Gravity Beetle follower has checkpoint modes Half, Hold, Hold. BackgroundFollow returns the previous position in Hold, while the packaged ScrollingOverlay uses a fixed step of minus two. Neither reproduces this handler's parity-dependent correction. MMXCore.LoadX3StagedTiles already resolves stage 3 selector one to object $13. The existing staging test was inspected without running it.
