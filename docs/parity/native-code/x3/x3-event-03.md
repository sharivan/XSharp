# X3 — Blizzard Buffalo snowfall and turbine shutdown

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Type 2 ID $03 occurs only in stage 02 among all 15 verified streams. The three seven-byte records at $3C:D6E4, $3C:D7AD and $3C:D7B4 match package indices 62, 89 and 90 at (3968,800), (5120,640) and (5120,896). All parameters are zero. Admission uses the camera stream, then a same-ID check and three distinct camera rectangles. A normal first activation requests selectors one through three, darkens for 64 admitted visits and rises for 30. Steady exit scrolls once before starting the 30-step fade and 64-step brightness restoration. Waiting then tests the turbine first. Without shutdown a new cycle requires 60 qualifying visits, which need not be consecutive. The bank $80 directory uses the same LoROM bytes as bank $00. The slot scans force byte widths, and the handler locally widens A for coordinates and channel arithmetic. Normal DB $06 supplies the bounds and controller tables.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot at D | +$00 | 1 | Activity is initially one. The ordinary scan checks any nonzero byte. The restricted scan requires bit 7. The allocator and duplicate scan instead check the first word, which also includes mode. | `00:DF75`, `80:DB65`, `80:DB88`, `02:D892`, `04:D3F0`, `02:D92A` |
| Type 2 slot at D | +$01 | 1 | Outer mode is the byte offset 0, 2 or 4 into the three-word table. Mode four performs cleanup on the next admitted visit. | `03:C17B`, `03:C18F`, `03:C22D`, `03:C25D` |
| Type 2 slot at D | +$02 | 1 | Even substate byte offset $00..$10 into nine entries. Two adjacent transfer entries share code. | `03:C191`, `03:C205`, `03:C23D`, `03:C275`, `03:C27F`, `03:C2AD`, `03:C2E0`, `03:C2FA`, `03:C309`, `03:C350` |
| Type 2 slot at D | +$03 | 1 | Multipurpose byte timer. Activation counts down one or 60 qualifying visits. Darkening counts up to 64. Rise and fade count down from 30. Restoration decrements 63 through underflow. | `03:C1AD`, `03:C237`, `03:C292`, `03:C2D1`, `03:C2DA`, `03:C2F6`, `03:C303`, `03:C336`, `03:C339`, `03:C354` |
| Type 2 slot at D | +$05 | 2 | Integer X from the marker. The upper source byte is masked to five position bits. Camera rectangles are absolute and independent of this coordinate. | `00:DF6B`, `00:DF70`, `00:DF72` |
| Type 2 slot at D | +$08 | 2 | Little-endian marker Y, in pixels. It does not supply the vertical scroll. | `00:DF53`, `00:DF59` |
| Type 2 slot at D | +$0A | 1 | Event ID $03 determines the veneer and duplicate group. The duplicate helper does not compare coordinates. | `00:DF5F`, `80:DB69`, `04:D3F7`, `04:D3FA` |
| Type 2 slot at D | +$0B | 1 | Parameter byte copied by the loader. All three source records have zero. None of the reviewed snow modes consults it. | `00:DF65` |
| Type 2 slot at D | +$0C | 2 | Offset of the marker byte in bank $7E. Direct retirement preserves it while the rearming path clears the pointed-to byte. | `00:DF7C`, `02:D91B`, `02:D924`, `03:C201` |
| Low WRAM mirror | $1F53 | 1 | Bit 0 is the turbine shutdown signal. Only the waiting, steady and outer cleanup tests read it in this controller. | `07:E271`, `03:C21D`, `03:C2E6`, `03:C1F6` |
| Low WRAM mirror | $0040 | 1 | A nonzero byte defers the first transfer. Later transfer waits test a different location. | `03:C260`, `03:C263` |
| Low WRAM mirror | $1F19 | 1 | Shared transfer selector. Normally progresses through one, two and three. It is not private slot storage. | `03:C267`, `03:C283`, `03:C286` |
| Low WRAM mirror | $1F5D | 1 | Bit 2 is set by task registration. Substates four and six wait for it to clear. | `00:B5B1`, `03:C278`, `03:C27D` |
| Low WRAM mirror | $1F60 | 1 | Shared byte set to $3C after requesting the first transfer and zeroed at cleanup. Its downstream meaning is unresolved. | `03:C270`, `03:C1F3` |
| Low WRAM mirror | $1E5D | 2 | Current camera X in integer pixels. Both bounds and overlay motion use this coordinate. | `03:C35F`, `03:C394`, `03:C3A1` |
| Low WRAM mirror | $1E60 | 2 | Current camera Y in integer pixels. Both bounds and overlay motion use this coordinate. | `03:C377`, `03:C3A6`, `03:C3B3` |
| Low WRAM mirror | $1E7A | 4 | Reference camera X and Y words, subtracted from the current coordinates before adding scroll drift. | `03:C363`, `03:C37B` |
| Low WRAM mirror | $00BD | 4 | Two word scroll shadows for the overlay. For each rising, steady and fading visit add the camera delta and drift by +1 horizontally and -1 vertically, wrapping modulo 65536. | `03:C1B1`, `03:C1B4`, `03:C374`, `03:C38C` |
| Low WRAM mirror | $030A | 6 | Three consecutive channel-packed words. Each begins at $0421. Each component increments to its aligned target and then decrements toward one on exit. | `03:C1BD`, `03:C1C0`, `03:C1C3`, `03:C3D7`, `03:C3F2`, `03:C40D`, `03:C431`, `03:C44C`, `03:C467` |
| Low WRAM mirror | $00C9 | 2 | Shadows for $2130 and $2131. The controller updates them and the corresponding hardware controls on phase changes. | `03:C249`, `03:C251`, `03:C2B1`, `03:C2B9`, `03:C318`, `03:C320`, `03:C356` |
| Low WRAM mirror | $00CB | 3 | The phase transitions write the fixed-color command or replicate a three-bit level across these adjacent bytes during the ramps. | `03:C241`, `03:C2A1`, `03:C2A4`, `03:C2A7`, `03:C30D`, `03:C344` |
| ROM data bank $06 | $DF70 | 24 | Three rectangles of four little-endian words in maximum X, minimum X, maximum Y, minimum Y order. Strict tests give activation [3841,5088) by [513,769), sustain [3825,5104) by [497,785), presence [3521,5152) by [193,833). Units are camera top-left pixels. | `03:C224`, `03:C230`, `03:C2ED`, `03:C398`, `03:C39D`, `03:C3AA`, `03:C3AF` |
| ROM data bank $06 | $DF88 | 18 | Nine prealigned component targets. One group of three words per working word. All targets represent component values from 1 through 31, reachable in at most 30 increments from one. | `03:C3CB`, `03:C3E6`, `03:C401` |
| ROM data bank $06 | $DF9A | 18 | Nine word masks in three groups covering bits 0..4, 5..9 and 10..14 respectively. X selects byte offsets zero through 16 in steps of two. | `03:C3C8`, `03:C3E3`, `03:C3FE`, `03:C422`, `03:C43D`, `03:C458` |
| ROM data bank $06 | $DFAC | 18 | Corresponding aligned units 1, $20 and $400 for each group. Also serve as fade stopping values. | `03:C3D4`, `03:C3EF`, `03:C40A`, `03:C425`, `03:C42E`, `03:C449`, `03:C464` |
| ROM data bank $06 | $A089 | 2 | Stage two directory word at base $A085 + 4 points by relative offset $002A to the selector list. Selectors one through three resolve via +$2C, +$2E and +$30 to +$5C, +$67 and +$72 respectively. No bounds guard appears here. | `00:B5E3`, `00:B5E7`, `00:B5EA`, `00:B5EE` |
| Stage 02 transfer descriptor | +$00 | 9 | Word byte count, word destination in words, word source in bytes, bank byte, then a follow-up argument word. Zero length ends the list. The three selectors contain one, one and two records, requiring one, four and three packets respectively when uninterrupted. | `00:B5EE`, `00:B62E`, `00:B634`, `00:B647`, `00:B65E`, `00:B669` |
| Transfer task, D = 0 | +$58 | 4 | Word remaining byte count and word byte cursor. A final partial packet deliberately leaves a negative subtraction result that exits the inner loop. | `00:B5F3`, `00:B5F5`, `00:B628`, `00:B643`, `00:B65C` |
| Low WRAM mirror | $0500 + Y | 8 | Queue record with control at zero, destination word at one, byte count at three, source word at five and source bank at seven. The low cursor byte advances by eight after filling the record. | `00:B60C`, `00:B61B`, `00:B623`, `00:B631`, `00:B63A`, `00:B64A`, `00:B651` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6D5` | `24 F7` | `80` | `80:F724` | `80:DB6D` | Directory word at $F6CF + 2 * $03. The restricted scan also uses this word. |
| `80:F725` | `7B C1 03` | encoded | `03:C17B` | `80:F724` | Long operand of the type 2 ID $03 veneer. |
| `03:C180` | `86 C1` | `03` | `03:C186` | `03:C17D` | Initialize and reject duplicates. |
| `03:C182` | `05 C2` | `03` | `03:C205` | `03:C17D` | Run the inner state machine. |
| `03:C184` | `C9 C1` | `03` | `03:C1C9` | `03:C17D` | Reset display settings and retire. |
| `03:C20B` | `1D C2` | `03` | `03:C21D` | `03:C207` | Substate $00 checks presence and activation. |
| `03:C20D` | `60 C2` | `03` | `03:C260` | `03:C207` | Substate $02 waits to start selector one. |
| `03:C20F` | `78 C2` | `03` | `03:C278` | `03:C207` | Substate $04 waits to request selector two. |
| `03:C211` | `78 C2` | `03` | `03:C278` | `03:C207` | Substate $06 waits to request selector three. |
| `03:C213` | `92 C2` | `03` | `03:C292` | `03:C207` | Substate $08 darkens the scene. |
| `03:C215` | `D4 C2` | `03` | `03:C2D4` | `03:C207` | Substate $0A raises the three working words. |
| `03:C217` | `E3 C2` | `03` | `03:C2E3` | `03:C207` | Substate $0C maintains the overlay. |
| `03:C219` | `FD C2` | `03` | `03:C2FD` | `03:C207` | Substate $0E lowers the three working words. |
| `03:C21B` | `39 C3` | `03` | `03:C339` | `03:C207` | Substate $10 restores brightness. |
| `02:D83B` | `8D D8` | `02` | `02:D88D` | `02:D834` | Type two allocation, vector at $D837 + 4. |
| `03:C187` | `E8 D3 04` | encoded | `04:D3E8` | `03:C186` | Long call to compare the active slot with the other records. |
| `03:C1FE` | `17 D9 02` | encoded | `02:D917` | `03:C1FD` | Tail transfer through source rearming for duplicates or normal retirement. |
| `03:C202` | `28 D9 02` | encoded | `02:D928` | `03:C201` | Tail transfer skipping the marker clear when the turbine bit is set. |
| `03:C227` | `92 C3` | `03` | `03:C392` | `03:C226` | Local call with the presence record offset $10. |
| `03:C233` | `92 C3` | `03` | `03:C392` | `03:C232` | Local call with the activation offset $00. |
| `03:C2F0` | `92 C3` | `03` | `03:C392` | `03:C2EF` | Local call with the sustain offset $08. |
| `03:C2D5` | `5D C3` | `03` | `03:C35D` | `03:C2D4` | Scroll helper during rise. Steady and falling states also call it. |
| `03:C2D8` | `BF C3` | `03` | `03:C3BF` | `03:C2D7` | Channel increment helper during the 30-update rise. |
| `03:C301` | `19 C4` | `03` | `03:C419` | `03:C300` | Channel decrement helper during the 30-update fade. |
| `03:C26B` | `A5 B5 00` | encoded | `00:B5A5` | `03:C26A` | First selector enters the transfer wrapper. |
| `03:C28E` | `A5 B5 00` | encoded | `00:B5A5` | `03:C28D` | Both later selector states call the same wrapper. |
| `00:B5C5` | `A3 81` | `00` | `00:81A3` | `00:B5C4` | Local call registering the transfer entry. |
| `00:B5BD` | `CC B5` | `00` | `00:B5CC` | `00:B5BC` | Word immediate registered at $0052 for the bank $00 task dispatcher. |
| `00:B678` | `5A 81` | `00` | `00:815A` | `00:B677` | Local task completion path after clearing the shared busy flag. |
| `00:B656` | `62 81` | `00` | `00:8162` | `00:B655` | Yield after adding each queued transfer packet. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Establish the ordinary data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; REP #$30 at $00:801E leaves A and indexes at 16 bits throughout the $00:802B..8034 copy loop. SEP #$30 now narrows both to eight bits.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; DB = $06 provides the low WRAM and register mirrors as well as the camera data tables above $8000.
```

### 00:813C

Start the registered task with byte A and indexes.

```asm
; Source    M   X   Instruction       Interpretation
00:813C   8   8   STX $A0           ; Select the active task and mark it running.
00:813E   8   8   LDA #$03
00:8140   8   8   STA $30,X
00:8142   8   8   LDA $37,X
00:8144   8   8   XBA
00:8145   8   8   LDA $36,X
00:8147   8   8   TCS               ; Load the task stack pointer assembled from the two stack bytes.
00:8148   8   8   JMP ($0032,X)     ; Program-bank jump via $0032 + X. For X = $20 the operand word resides at $0052.
```

### 00:814B

Resume a previously yielded task.

```asm
; Source    M   X   Instruction       Interpretation
00:814B   8   8   STX $A0
00:814D   8   8   LDA #$03
00:814F   8   8   STA $30,X         ; Mark the task running.
00:8151   8   8   REP #$30
00:8153  16  16   LDA $34,X
00:8155  16  16   TCS               ; Switch to its saved stack pointer.
00:8156  16  16   PLP               ; Restore status before pulling registers at the saved widths.
```

### 00:8157

Resume the snow transfer task after yielding.

```asm
; Source    M   X   Instruction       Interpretation
00:8157  16  16   PLY               ; The two transfer call sites save word indexes and word A.
00:8158  16  16   PLX
00:8159  16  16   RTS               ; Return to the instruction after the yield.
```

### 00:815A

Finish a task.

```asm
; Source    M   X   Instruction       Interpretation
00:815A   8  16   SEP #$30
00:815C   8   8   LDX $A0
00:815E   8   8   STZ $30,X         ; Clear the low task state byte.
00:8160   8   8   BRA $00:811B      ; Return to the scheduler scan.
```

### 00:8162

Save transfer registers before yielding.

```asm
; Source    M   X   Instruction       Interpretation
00:8162  16  16   PHX
00:8163  16  16   PHY
00:8164  16  16   PHP               ; Save status after the two word index pushes.
00:8165  16  16   REP #$20
00:8167  16  16   SEP #$10
00:8169  16   8   LDA #$0102        ; Use resume state two with a one-count delay.
00:816C  16   8   BRA $00:8178      ; Join the shared scheduler suspension path.
```

### 00:8178

Yield the running task.

```asm
; Source    M   X   Instruction       Interpretation
00:8178  16   8   LDX $A0
00:817A  16   8   STA $30,X         ; Write the resume state and delay to the current task.
00:817C  16   8   TSC
00:817D  16   8   STA $34,X         ; Save the stack pointer for $00:8153.
00:817F  16   8   SEP #$30
00:8181   8   8   BRA $00:811B      ; Continue the task scan with byte registers.
```

### 00:81A3

Install a scheduler entry.

```asm
; Source    M   X   Instruction       Interpretation
00:81A3  16   8   PHP
00:81A4  16   8   REP #$20
00:81A6  16   8   STA $32,X         ; Store the supplied word at +$32,X. For this request that resolves to $0052.
00:81A8  16   8   LDA #$0101
00:81AB  16   8   STA $30,X         ; Write $0101 at +$30,X, here $0050.
00:81AD  16   8   PLP               ; Restore caller flags.
```

### 00:81AE

Return from scheduler registration.

```asm
; Source    M   X   Instruction       Interpretation
00:81AE  16   8   RTS               ; The transfer task has a separate execution path.
```

### 00:B5A5

Request a transfer task from the snow controller.

```asm
; Source    M   X   Instruction       Interpretation
00:B5A5   8   8   JSR $B5A9         ; The two snow call sites reach the same local wrapper.
00:B5A8   8   8   RTL               ; Return to the active event after scheduling.
```

### 00:B5A9

Set the shared busy bit and register the transfer entry.

```asm
; Source    M   X   Instruction       Interpretation
00:B5A9   8   8   PHX
00:B5AA   8   8   PHY
00:B5AB   8   8   PHP
00:B5AC   8   8   PHD
00:B5AD   8   8   SEP #$20
00:B5AF   8   8   LDA #$04
00:B5B1   8   8   TSB $1F5D         ; OR bit 2 into $1F5D.
00:B5B4   8   8   REP #$20
00:B5B6  16   8   SEP #$10
00:B5B8  16   8   LDA #$0000
00:B5BB  16   8   TCD               ; Temporarily set D to zero.
00:B5BC  16   8   LDA #$B5CC        ; Load the entry offset $B5CC.
00:B5BF  16   8   LDX #$20          ; Use a task position of $20.
00:B5C1  16   8   STX $0050         ; Store $20 at $0050 before invoking the task initializer.
00:B5C4  16   8   JSR $81A3         ; Install the task header using D = 0 and byte X.
00:B5C7  16   8   PLD               ; Restore the event direct page.
00:B5C8  16   8   PLP               ; Restore the saved argument widths.
```

### 00:B5C9

Return to the wrapper with the caller indexes.

```asm
; Source    M   X   Instruction       Interpretation
00:B5C9   8   8   PLY               ; The snow requests saved byte Y and X.
00:B5CA   8   8   PLX
00:B5CB   8   8   RTS
```

### 00:B5CC

Resolve a stage and selector into a list of transfer descriptors.

```asm
; Source    M   X   Instruction       Interpretation
00:B5CC   8   8   REP #$30          ; Select word A and indexes.
00:B5CE  16  16   LDA #$0000
00:B5D1  16  16   TCD               ; Use direct page zero in this scheduled task.
00:B5D2  16  16   LDA $1F19         ; Mask the selector to a byte and double it for a word directory.
00:B5D5  16  16   AND #$00FF
00:B5D8  16  16   ASL A
00:B5D9  16  16   STA $00           ; Save the selector byte offset.
00:B5DB  16  16   LDA $1FAE         ; Similarly double the stage byte.
00:B5DE  16  16   AND #$00FF
00:B5E1  16  16   ASL A
00:B5E2  16  16   TAX
00:B5E3  16  16   LDA $A085,X       ; Read an offset relative to $06:A085. Stage 02 supplies $002A.
00:B5E6  16  16   CLC
00:B5E7  16  16   ADC $00           ; Add the doubled selector.
00:B5E9  16  16   TAX
00:B5EA  16  16   LDA $A085,X       ; Read a second relative offset, again based at $06:A085.
00:B5ED  16  16   TAX
00:B5EE  16  16   LDA $A085,X       ; Read the current descriptor length.
00:B5F1  16  16   BEQ $00:B670      ; A zero word terminates the entire list.
00:B5F3  16  16   STA $58           ; Set remaining byte count and clear the per-record cursor.
00:B5F5  16  16   STZ $5A
00:B5F7  16  16   LDA $1F38
00:B5FA  16  16   AND #$00FF
00:B5FD  16  16   CMP #$0040
00:B600  16  16   BCC $00:B607      ; Proceed when the low byte of $1F38 is below $40.
00:B602  16  16   JSR $8162         ; Otherwise yield to the task scheduler.
00:B605  16  16   BRA $00:B5F7      ; Recheck the gate on resumption.
```

### 00:B607

Choose the size of the next queue record.

```asm
; Source    M   X   Instruction       Interpretation
00:B607  16  16   LDY $A4           ; Read the queue cursor in word Y with D zero.
00:B609  16  16   LDA #$0080
00:B60C  16  16   STA $0500,Y       ; Set the low record control byte to $80. The next field later overwrites the high byte.
00:B60F  16  16   LDA $58
00:B611  16  16   SEC
00:B612  16  16   SBC #$0400        ; Subtract the chunk limit of 1024 bytes.
00:B615  16  16   STA $00
00:B617  16  16   BCS $00:B620      ; No borrow means the packet can use the full limit.
00:B619  16  16   LDA $58
00:B61B  16  16   STA $0503,Y       ; Otherwise queue only the remaining bytes.
00:B61E  16  16   BRA $00:B626      ; Join the shared packet path with the pending subtraction result at $00.
```

### 00:B620

Publish an eight-byte transfer packet, yield, then decide how to continue.

```asm
; Source    M   X   Instruction       Interpretation
00:B620  16  16   LDA #$0400
00:B623  16  16   STA $0503,Y       ; Store the full 1024-byte count.
00:B626  16  16   LDA $00
00:B628  16  16   STA $58           ; Save remaining minus 1024 as a wrapping word. A partial last packet produces a negative value.
00:B62A  16  16   LDA $5A
00:B62C  16  16   LSR A
00:B62D  16  16   CLC
00:B62E  16  16   ADC $A087,X       ; Add half the byte cursor to the descriptor destination word.
00:B631  16  16   STA $0501,Y       ; Store the destination at queue offset one.
00:B634  16  16   LDA $A089,X
00:B637  16  16   CLC
00:B638  16  16   ADC $5A           ; Add the byte cursor to the source offset without propagating to a different bank.
00:B63A  16  16   STA $0505,Y       ; Store the source word at queue offset five.
00:B63D  16  16   LDA $5A
00:B63F  16  16   CLC
00:B640  16  16   ADC #$0400
00:B643  16  16   STA $5A           ; Advance the local cursor by 1024 bytes.
00:B645  16  16   SEP #$20
00:B647   8  16   LDA $A08B,X
00:B64A   8  16   STA $0507,Y       ; Copy the bank byte without modification.
00:B64D   8  16   TYA
00:B64E   8  16   CLC
00:B64F   8  16   ADC #$08
00:B651   8  16   STA $A4           ; Advance the queue byte cursor by eight.
00:B653   8  16   REP #$20
00:B655  16  16   JSR $8162         ; Yield after each packet.
00:B658  16  16   LDA $58
00:B65A  16  16   BEQ $00:B65E      ; An exact final packet leaves zero and completes the descriptor.
00:B65C  16  16   BPL $00:B5F7      ; A positive remainder revisits the queue gate. A negative remainder finishes.
00:B65E  16  16   LDY $A08C,X       ; Pass the descriptor final word to the follow-up service.
00:B661  16  16   PHX
00:B662  16  16   JSL $01805B       ; Call once per completed descriptor with X saved.
00:B666  16  16   PLX
00:B667  16  16   TXA
00:B668  16  16   CLC
00:B669  16  16   ADC #$0009        ; Advance to the next nine-byte descriptor.
00:B66C  16  16   TAX
00:B66D  16  16   JMP $B5EE         ; Loop through the length test.
```

### 00:B670

Signal completion and exit the transfer task.

```asm
; Source    M   X   Instruction       Interpretation
00:B670  16  16   SEP #$20
00:B672   8  16   LDA #$04
00:B674   8  16   TRB $1F5D         ; Clear bit 2 to release a waiting snow transfer substate.
00:B677   8  16   JMP $815A         ; Return control through the task finalizer.
```

### 00:DF1E

From a camera-band hit, test the WRAM marker and request a slot by native type.

```asm
; Source    M   X   Instruction       Interpretation
00:DF1E  16  16   LDA ($14)
00:DF20  16  16   AND #$00FF
00:DF23  16  16   BNE $00:DF82      ; Skip an already marked source. The caller selected DB $7E.
00:DF25  16  16   INY
00:DF26  16  16   INY
00:DF27  16  16   LDA ($14),Y       ; Read the source offset at marker +3.
00:DF29  16  16   STA $18
00:DF2B  16  16   PHB
00:DF2C  16  16   SEP #$20
00:DF2E   8  16   LDA #$3C
00:DF30   8  16   PHA
00:DF31   8  16   PLB               ; Temporarily set data bank $3C for event records.
00:DF32   8  16   REP #$20
00:DF34  16  16   LDA ($18)
00:DF36  16  16   AND #$000F        ; Use only the low four bits of the first source byte.
00:DF39  16  16   ASL A             ; Double the type to select a word vector.
00:DF3A  16  16   TAX
00:DF3B  16  16   JSL $02D832       ; For type two, resolve the allocator at $02:D88D. It returns with byte A and word indexes.
```

### 00:DF3F

Mark a successful allocation and attach the source coordinates to it.

```asm
; Source    M   X   Instruction       Interpretation
00:DF3F   8  16   BNE $00:DF7F      ; Pool full returns Z clear. In that case skip every marker and slot write.
00:DF41   8  16   SEP #$20
00:DF43   8  16   PHB
00:DF44   8  16   LDA #$7E
00:DF46   8  16   PHA
00:DF47   8  16   PLB               ; Select $7E only while marking the source.
00:DF48   8  16   LDA #$01
00:DF4A   8  16   STA ($14)         ; Set the WRAM marker to one.
00:DF4C   8  16   PLB               ; Restore $3C for the remaining source reads.
00:DF4D   8  16   LDY #$0001
00:DF50   8  16   LDA ($18),Y
00:DF52   8  16   INY
00:DF53   8  16   STA $0008,X       ; Copy the two Y bytes to +$08 and +$09.
00:DF56   8  16   LDA ($18),Y
00:DF58   8  16   INY
00:DF59   8  16   STA $0009,X
00:DF5C   8  16   LDA ($18),Y
00:DF5E   8  16   INY
00:DF5F   8  16   STA $000A,X       ; Store event ID at +$0A.
00:DF62   8  16   LDA ($18),Y
00:DF64   8  16   INY
00:DF65   8  16   STA $000B,X       ; Copy the parameter to +$0B. The snow handler never reads it.
00:DF68   8  16   LDA ($18),Y
00:DF6A   8  16   INY
00:DF6B   8  16   STA $0005,X       ; Copy the low X byte.
00:DF6E   8  16   LDA ($18),Y
00:DF70   8  16   AND #$1F          ; Keep only five high position bits.
00:DF72   8  16   STA $0006,X
00:DF75   8  16   INC $0000,X       ; Turn zero activity into one. The restricted scan skips such slots.
00:DF78   8  16   REP #$20
00:DF7A  16  16   LDA $14
00:DF7C  16  16   STA $000C,X       ; Save a word pointing to the WRAM source marker.
```

### 02:D832

Use a program-bank word table for slot selection.

```asm
; Source    M   X   Instruction       Interpretation
02:D832  16  16   REP #$30          ; Force word A and indexes.
02:D834  16  16   JMP ($D837,X)     ; Type two enters with X = 4.
```

### 02:D88D

Find the first slot with both activity and mode zero.

```asm
; Source    M   X   Instruction       Interpretation
02:D88D  16  16   REP #$30
02:D88F  16  16   LDX #$1D18        ; Start at $1D18.
02:D892  16  16   LDA $0000,X
02:D895  16  16   BEQ $02:D8C1      ; A zero first word admits this slot, preserving X.
02:D897  16  16   TXA
02:D898  16  16   CLC
02:D899  16  16   ADC #$0010        ; Advance 16 bytes.
02:D89C  16  16   TAX
02:D89D  16  16   CPX #$1E18
02:D8A0  16  16   BCC $02:D892      ; Stop at the exclusive limit $1E18.
02:D8A2  16  16   SEP #$20
02:D8A4   8  16   LDA #$01          ; On exhaustion return one with Z clear and byte A.
02:D8A6   8  16   RTL
```

### 02:D8C1

Return the available slot in X.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z together, preserving the 16-bit slot address in X.
02:D8C3   8  16   RTL
```

### 02:D917

Optionally clear the source marker.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10
02:D91B   8  16   LDX $0C           ; Read the slot marker offset as a word.
02:D91D   8  16   BEQ $02:D928      ; A null pointer skips the WRAM store.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Temporarily select DB $7E.
02:D924   8  16   STZ $0000,X       ; Clear the addressed marker byte to allow a future admission.
02:D927   8  16   PLB               ; Restore the previous bank and fall through.
```

### 02:D928

Free the slot independently of the marker.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear activity and mode.
02:D92C  16   8   STZ $02           ; Clear substate and timer.
02:D92E  16   8   STZ $0E           ; Zero the final two bytes. The full 16-byte slot is not erased.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL               ; Direct entry uses byte indexes here. Via $02:D917, indexes are words and this tail has no width-dependent index operands.
```

### 03:C17B

Dispatch the outer slot mode.

```asm
; Source    M   X   Instruction       Interpretation
03:C17B   8   8   LDX $01           ; Read the byte at +$01 directly as the table offset.
03:C17D   8   8   JMP ($C180,X)     ; Jump through three program-bank words for modes $00, $02 and $04. No range check.
```

### 03:C186

Reject another matching slot before installing the initial display state.

```asm
; Source    M   X   Instruction       Interpretation
03:C186   8   8   JSL $04D3E8       ; Scan type 2 slots for the same ID. The helper restores byte widths.
03:C18A   8   8   TYA               ; Use Y as a byte count of other matching word addresses.
03:C18B   8   8   BNE $03:C1FD      ; Any duplicate takes the source-rearming exit directly, bypassing display reset and the turbine check.
03:C18D   8   8   LDA #$02
03:C18F   8   8   STA $01           ; Select outer mode $02.
03:C191   8   8   STZ $02           ; Select waiting substate $00.
03:C193   8   8   LDA #$13
03:C195   8   8   STA $00C1         ; Mirror main-screen mask $13 and write $212C.
03:C198   8   8   STA $212C
03:C19B   8   8   LDA #$04
03:C19D   8   8   STA $00C2         ; Mirror sub-screen mask $04 and write $212D.
03:C1A0   8   8   STA $212D
03:C1A3   8   8   LDA #$08
03:C1A5   8   8   STA $00CE         ; Select BG3SC $08 in the shadow and hardware register.
03:C1A8   8   8   STA $2109
03:C1AB   8   8   LDA #$01
03:C1AD   8   8   STA $03           ; Require one qualifying activation visit.
03:C1AF   8   8   REP #$20
03:C1B1  16   8   STZ $00BF         ; Clear both 16-bit overlay scroll words.
03:C1B4  16   8   STZ $00BD
03:C1B7  16   8   STZ $0300         ; Clear the first palette word.
03:C1BA  16   8   LDA #$0421
03:C1BD  16   8   STA $030A         ; Initialize three channel-packed working words with all components equal to one.
03:C1C0  16   8   STA $030C
03:C1C3  16   8   STA $030E
03:C1C6  16   8   SEP #$20          ; Return in byte mode.
03:C1C8   8   8   RTL
```

### 03:C1C9

Reset display state and choose whether the source can rearm.

```asm
; Source    M   X   Instruction       Interpretation
03:C1C9   8   8   LDA #$13
03:C1CB   8   8   STA $00C1         ; Restore main-screen mask $13 and write the live register.
03:C1CE   8   8   STA $212C
03:C1D1   8   8   STZ $00C2         ; Disable the sub-screen layers.
03:C1D4   8   8   STZ $212D
03:C1D7   8   8   LDA #$0A
03:C1D9   8   8   STA $00CE         ; Restore BG3SC $0A.
03:C1DC   8   8   STA $2109
03:C1DF   8   8   STZ $2130         ; Clear color-math controls and their shadows.
03:C1E2   8   8   STZ $00C9
03:C1E5   8   8   STZ $2131
03:C1E8   8   8   STZ $00CA
03:C1EB   8   8   LDA #$E0
03:C1ED   8   8   STA $00CB         ; Set the fixed-color command to $E0 in the shadow and register.
03:C1F0   8   8   STA $2132
03:C1F3   8   8   STZ $1F60         ; Clear the shared byte set by the first transfer.
03:C1F6   8   8   LDA $1F53
03:C1F9   8   8   BIT #$01
03:C1FB   8   8   BNE $03:C201      ; A set turbine bit skips the source-clear path. This is a fresh test at cleanup.
03:C1FD   8   8   JML $02D917       ; Rearm by clearing the optional source byte before freeing the slot.
```

### 03:C201

Retire after turbine shutdown.

```asm
; Source    M   X   Instruction       Interpretation
03:C201   8   8   JML $02D928       ; Go directly to slot reset. The source byte is preserved.
```

### 03:C205

Run one snow substate per admitted update.

```asm
; Source    M   X   Instruction       Interpretation
03:C205   8   8   LDX $02           ; Load the raw even byte offset from +$02.
03:C207   8   8   JSR ($C20B,X)     ; Call one of nine word entries. Offsets $04 and $06 alias a single handler.
03:C20A   8   8   RTL               ; Return to the long-call veneer after the selected RTS.
```

### 03:C21D

While waiting, check turbine state and the outermost camera region.

```asm
; Source    M   X   Instruction       Interpretation
03:C21D   8   8   LDA $1F53
03:C220   8   8   BIT #$01
03:C222   8   8   BNE $03:C25B      ; Bit 0 requests cleanup before any rectangle test.
03:C224   8   8   LDX #$10          ; X = $10 selects presence, the third eight-byte bounds record.
03:C226   8   8   JSR $C392         ; Check the camera top-left.
03:C229   8   8   BCC $03:C230      ; Carry clear means present. Test activation next.
03:C22B   8   8   LDA #$04
03:C22D   8   8   STA $01           ; Outside presence schedules mode $04, so cleanup occurs on a later dispatch.
03:C22F   8   8   RTS
```

### 03:C230

Count only visits inside the activation bounds.

```asm
; Source    M   X   Instruction       Interpretation
03:C230   8   8   LDX #$00          ; X = 0 selects the first rectangle.
03:C232   8   8   JSR $C392         ; Test the smaller activation region.
03:C235   8   8   BCS $03:C25F      ; Outside activation leaves the local counter unchanged. This does not require consecutive qualifying visits.
03:C237   8   8   DEC $03           ; Count down from one initially or 60 on a later cycle.
03:C239   8   8   BNE $03:C25F      ; Retain the waiting state until zero.
03:C23B   8   8   LDA #$02
03:C23D   8   8   STA $02           ; Schedule substate $02.
03:C23F   8   8   LDA #$E0
03:C241   8   8   STA $00CB         ; Send fixed-color command $E0 to the shadow and register.
03:C244   8   8   STA $2132
03:C247   8   8   LDA #$00
03:C249   8   8   STA $00C9         ; Clear $2130 and its shadow.
03:C24C   8   8   STA $2130
03:C24F   8   8   LDA #$BF
03:C251   8   8   STA $00CA         ; Install color-math control $BF in both places.
03:C254   8   8   STA $2131
03:C257   8   8   STZ $03           ; Start the darkening counter at zero.
03:C259   8   8   BRA $03:C25F      ; Return without falling into the turbine branch.
```

### 03:C25B

Handle a stopped waiting controller.

```asm
; Source    M   X   Instruction       Interpretation
03:C25B   8   8   LDA #$04
03:C25D   8   8   STA $01           ; Select outer cleanup mode $04. No transfer or fade begins.
03:C25F   8   8   RTS               ; Other waiting branches share this return.
```

### 03:C260

Wait for the first transfer request to be admitted.

```asm
; Source    M   X   Instruction       Interpretation
03:C260   8   8   LDA $0040
03:C263   8   8   BNE $03:C277      ; Any nonzero $0040 holds this substate. No turbine or camera test occurs here.
03:C265   8   8   LDA #$01
03:C267   8   8   STA $1F19         ; Initialize the shared selector to one.
03:C26A   8   8   JSL $00B5A5       ; Start the transfer service, which sets bit 2 of $1F5D.
03:C26E   8   8   LDA #$3C
03:C270   8   8   STA $1F60         ; Store $3C at $1F60. This is separate from the slot countdown.
03:C273   8   8   LDA #$04
03:C275   8   8   STA $02           ; Advance to transfer substate $04.
03:C277   8   8   RTS
```

### 03:C278

Handle the two subsequent transfer requests.

```asm
; Source    M   X   Instruction       Interpretation
03:C278   8   8   LDA $1F5D
03:C27B   8   8   BIT #$04
03:C27D   8   8   BNE $03:C291      ; Stay on the current selector while bit 2 is set.
03:C27F   8   8   INC $02           ; Advance the substate by two before issuing the next request.
03:C281   8   8   INC $02
03:C283   8   8   INC $1F19         ; Advance the shared selector by one.
03:C286   8   8   LDA $1F19
03:C289   8   8   CMP #$04
03:C28B   8   8   BCS $03:C291      ; Values four or greater skip the call after the substate already advanced.
03:C28D   8   8   JSL $00B5A5       ; Normal entries issue selectors two and three. No further busy check intervenes before the darkening substate.
03:C291   8   8   RTS
```

### 03:C292

Darken over 64 admitted visits.

```asm
; Source    M   X   Instruction       Interpretation
03:C292   8   8   INC $03           ; Preincrement the byte counter.
03:C294   8   8   LDA $03
03:C296   8   8   LSR A
03:C297   8   8   LSR A
03:C298   8   8   LSR A
03:C299   8   8   AND #$1F          ; The three shifts give floor(counter / 8).
03:C29B   8   8   CMP #$08
03:C29D   8   8   BCS $03:C2AB      ; At counter 64, switch display configuration instead of writing eight.
03:C29F   8   8   AND #$07
03:C2A1   8   8   STA $00CB         ; Copy the common value 0..7 to $00CB, $00CC and $00CD.
03:C2A4   8   8   STA $00CC
03:C2A7   8   8   STA $00CD
03:C2AA   8   8   RTS
```

### 03:C2AB

Prepare the rising overlay.

```asm
; Source    M   X   Instruction       Interpretation
03:C2AB   8   8   LDA #$0A
03:C2AD   8   8   STA $02           ; Select substate $0A.
03:C2AF   8   8   LDA #$02
03:C2B1   8   8   STA $00C9         ; Install $02 in $2130 and its shadow.
03:C2B4   8   8   STA $2130
03:C2B7   8   8   LDA #$7F
03:C2B9   8   8   STA $00CA         ; Set $2131 to $7F and mirror it.
03:C2BC   8   8   STA $2131
03:C2BF   8   8   LDA #$04
03:C2C1   8   8   STA $00C1         ; Move mask $04 onto the main screen.
03:C2C4   8   8   STA $212C
03:C2C7   8   8   LDA #$13
03:C2C9   8   8   STA $00C2         ; Use mask $13 on the sub-screen.
03:C2CC   8   8   STA $212D
03:C2CF   8   8   LDA #$1E
03:C2D1   8   8   STA $03           ; Start a 30-visit rise.
03:C2D3   8   8   RTS
```

### 03:C2D4

Advance scroll and raise the channels on every rising visit.

```asm
; Source    M   X   Instruction       Interpretation
03:C2D4   8   8   JSR $C35D         ; Move the overlay first.
03:C2D7   8   8   JSR $C3BF         ; Step all nine components toward their targets.
03:C2DA   8   8   DEC $03
03:C2DC   8   8   BNE $03:C2E2      ; Stay until 30 visits have completed, regardless of shutdown or camera departure.
03:C2DE   8   8   LDA #$0C
03:C2E0   8   8   STA $02           ; Enter steady substate $0C.
03:C2E2   8   8   RTS
```

### 03:C2E3

In steady operation, scroll before testing whether to fade.

```asm
; Source    M   X   Instruction       Interpretation
03:C2E3   8   8   JSR $C35D         ; One more scroll step occurs even on the exit decision.
03:C2E6   8   8   LDA $1F53
03:C2E9   8   8   BIT #$01
03:C2EB   8   8   BNE $03:C2F4      ; Turbine bit 0 starts the fade unconditionally.
03:C2ED   8   8   LDX #$08          ; X = eight selects sustain.
03:C2EF   8   8   JSR $C392         ; Check the camera against the middle rectangle.
03:C2F2   8   8   BCC $03:C2FC      ; Inside sustain, keep steady state.
03:C2F4   8   8   LDA #$1E
03:C2F6   8   8   STA $03           ; Both exit paths set a 30-update fade counter.
03:C2F8   8   8   LDA #$0E
03:C2FA   8   8   STA $02           ; Select substate $0E.
03:C2FC   8   8   RTS
```

### 03:C2FD

Complete the 30 descending steps before restoring the screen masks.

```asm
; Source    M   X   Instruction       Interpretation
03:C2FD   8   8   JSR $C35D         ; Apply scroll, including the last descending step.
03:C300   8   8   JSR $C419         ; Decrease the nine channels toward one.
03:C303   8   8   DEC $03
03:C305   8   8   BNE $03:C338      ; Return while more visits remain.
03:C307   8   8   LDA #$10
03:C309   8   8   STA $02           ; Select brightness restoration substate $10.
03:C30B   8   8   LDA #$07
03:C30D   8   8   STA $00CB         ; Set all three control bytes to seven.
03:C310   8   8   STA $00CC
03:C313   8   8   STA $00CD
03:C316   8   8   LDA #$00
03:C318   8   8   STA $00C9         ; Clear $2130 and its shadow.
03:C31B   8   8   STA $2130
03:C31E   8   8   LDA #$83
03:C320   8   8   STA $00CA         ; Select $83 for $2131 and its shadow.
03:C323   8   8   STA $2131
03:C326   8   8   LDA #$13
03:C328   8   8   STA $00C1         ; Restore main mask $13.
03:C32B   8   8   STA $212C
03:C32E   8   8   STZ $00C2         ; Disable the sub-screen in both places.
03:C331   8   8   STZ $212D
03:C334   8   8   LDA #$3F
03:C336   8   8   STA $03           ; Seed the decrement-before-test counter with 63.
03:C338   8   8   RTS
```

### 03:C339

Restore brightness until byte underflow.

```asm
; Source    M   X   Instruction       Interpretation
03:C339   8   8   DEC $03           ; Decrement before sampling.
03:C33B   8   8   BMI $03:C34E      ; The 64th visit changes zero to $FF and exits.
03:C33D   8   8   LDA $03
03:C33F   8   8   LSR A
03:C340   8   8   LSR A
03:C341   8   8   LSR A
03:C342   8   8   AND #$07          ; Values 62 down through zero produce steps seven down through zero.
03:C344   8   8   STA $00CB         ; Copy the result to the three adjacent control bytes.
03:C347   8   8   STA $00CC
03:C34A   8   8   STA $00CD
03:C34D   8   8   RTS
```

### 03:C34E

Return to waiting before resampling the turbine flag.

```asm
; Source    M   X   Instruction       Interpretation
03:C34E   8   8   LDA #$00
03:C350   8   8   STA $02           ; Set substate zero while retaining outer mode $02.
03:C352   8   8   LDA #$3C
03:C354   8   8   STA $03           ; Require 60 qualifying activation visits for another cycle.
03:C356   8   8   STZ $00CA         ; Disable $2131 and clear its shadow. No shutdown test until another waiting visit.
03:C359   8   8   STZ $2131
03:C35C   8   8   RTS
```

### 03:C35D

Update both BG3 scroll shadows in modulo-65536 arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
03:C35D   8   8   REP #$20          ; Select 16-bit accumulator.
03:C35F  16   8   LDA $1E5D
03:C362  16   8   SEC
03:C363  16   8   SBC $1E7A         ; Compute current X minus the camera reference X.
03:C366  16   8   STA $0000         ; Save this difference at absolute scratch $0000.
03:C369  16   8   LDA $00BD
03:C36C  16   8   CLC
03:C36D  16   8   ADC #$0001        ; Advance horizontal scroll by one.
03:C370  16   8   CLC               ; Clear the carry from that addition before adding the camera difference.
03:C371  16   8   ADC $0000
03:C374  16   8   STA $00BD         ; Store old X scroll plus one plus the camera delta.
03:C377  16   8   LDA $1E60
03:C37A  16   8   SEC
03:C37B  16   8   SBC $1E7C         ; Compute the vertical camera delta.
03:C37E  16   8   STA $0000
03:C381  16   8   LDA $00BF
03:C384  16   8   SEC
03:C385  16   8   SBC #$0001        ; Subtract one from the vertical scroll.
03:C388  16   8   CLC               ; Clear carry before applying the delta.
03:C389  16   8   ADC $0000
03:C38C  16   8   STA $00BF         ; Store old Y scroll minus one plus the camera delta.
03:C38F  16   8   SEP #$20          ; Restore byte A.
03:C391   8   8   RTS
```

### 03:C392

Test an open rectangle using four unsigned word comparisons.

```asm
; Source    M   X   Instruction       Interpretation
03:C392   8   8   REP #$20          ; Index remains a byte. A becomes a word. The normal data bank is $06.
03:C394  16   8   LDA $1E5D
03:C397  16   8   SEC
03:C398  16   8   SBC $DF70,X       ; Subtract the exclusive X maximum from scroll X.
03:C39B  16   8   BCS $03:C3BB      ; Reject X greater than or equal to the maximum.
03:C39D  16   8   LDA $DF72,X       ; Load the X minimum from word two.
03:C3A0  16   8   SEC
03:C3A1  16   8   SBC $1E5D
03:C3A4  16   8   BCS $03:C3BB      ; Reject when minimum X is greater than or equal to X.
03:C3A6  16   8   LDA $1E60
03:C3A9  16   8   SEC
03:C3AA  16   8   SBC $DF74,X       ; Compare Y against the exclusive maximum.
03:C3AD  16   8   BCS $03:C3BB      ; Reject equality or greater.
03:C3AF  16   8   LDA $DF76,X       ; Load the Y minimum from word four.
03:C3B2  16   8   SEC
03:C3B3  16   8   SBC $1E60
03:C3B6  16   8   BCS $03:C3BB      ; Reject equality or smaller camera Y.
03:C3B8  16   8   SEP #$20          ; SEP changes M without disturbing the final clear carry.
03:C3BA   8   8   RTS
```

### 03:C3BB

Return outside the selected region.

```asm
; Source    M   X   Instruction       Interpretation
03:C3BB   8   8   SEP #$20          ; Each rejection branch arrives with carry set. Preserve it when restoring byte A.
03:C3BD   8   8   RTS
```

### 03:C3BF

Increase three components of each of three packed words independently.

```asm
; Source    M   X   Instruction       Interpretation
03:C3BF   8   8   REP #$20
03:C3C1  16   8   SEP #$10          ; Use byte X for table offsets with word A for packed arithmetic.
03:C3C3  16   8   LDX #$00
03:C3C5  16   8   LDA $030A
03:C3C8  16   8   AND $DF9A,X       ; Mask one component using $06:DF9A + X.
03:C3CB  16   8   CMP $DF88,X       ; Compare to the aligned component target at $06:DF88 + X.
03:C3CE  16   8   BEQ $03:C3DA      ; Equality skips the addition. The code does not perform a greater-than clamp.
03:C3D0  16   8   LDA $030A
03:C3D3  16   8   CLC
03:C3D4  16   8   ADC $DFAC,X       ; Add the aligned one-unit step at $06:DFAC + X to the full word.
03:C3D7  16   8   STA $030A         ; Store the updated first word.
03:C3DA  16   8   INX
03:C3DB  16   8   INX
03:C3DC  16   8   CPX #$06
03:C3DE  16   8   BNE $03:C3C5      ; Repeat for offsets 0, 2 and 4.
03:C3E0  16   8   LDA $030C
03:C3E3  16   8   AND $DF9A,X
03:C3E6  16   8   CMP $DF88,X
03:C3E9  16   8   BEQ $03:C3F5      ; Skip the update for a matching second-word component.
03:C3EB  16   8   LDA $030C
03:C3EE  16   8   CLC
03:C3EF  16   8   ADC $DFAC,X
03:C3F2  16   8   STA $030C         ; Store the second word.
03:C3F5  16   8   INX
03:C3F6  16   8   INX
03:C3F7  16   8   CPX #$0C
03:C3F9  16   8   BNE $03:C3E0      ; Use offsets 6, 8 and 10.
03:C3FB  16   8   LDA $030E
03:C3FE  16   8   AND $DF9A,X
03:C401  16   8   CMP $DF88,X
03:C404  16   8   BEQ $03:C410      ; Skip a matching third-word component.
03:C406  16   8   LDA $030E
03:C409  16   8   CLC
03:C40A  16   8   ADC $DFAC,X
03:C40D  16   8   STA $030E         ; Store the third word.
03:C410  16   8   INX
03:C411  16   8   INX
03:C412  16   8   CPX #$12
03:C414  16   8   BNE $03:C3FB      ; Use offsets 12, 14 and 16. Stop when X reaches 18 bytes.
03:C416  16   8   SEP #$20          ; Return with byte A.
03:C418   8   8   RTS
```

### 03:C419

Decrease the same component fields toward a value of one.

```asm
; Source    M   X   Instruction       Interpretation
03:C419   8   8   REP #$20
03:C41B  16   8   SEP #$10          ; Byte X indexes three groups of three little-endian words.
03:C41D  16   8   LDX #$00
03:C41F  16   8   LDA $030A
03:C422  16   8   AND $DF9A,X       ; Use the same component mask as the rise.
03:C425  16   8   CMP $DFAC,X       ; Compare with the step itself, which represents component value one.
03:C428  16   8   BEQ $03:C434      ; Equality preserves that component.
03:C42A  16   8   LDA $030A
03:C42D  16   8   SEC
03:C42E  16   8   SBC $DFAC,X       ; Subtract exactly one aligned unit with carry set.
03:C431  16   8   STA $030A         ; Store the first packed word.
03:C434  16   8   INX
03:C435  16   8   INX
03:C436  16   8   CPX #$06
03:C438  16   8   BNE $03:C41F      ; Advance by two through offsets 0, 2 and 4.
03:C43A  16   8   LDA $030C
03:C43D  16   8   AND $DF9A,X
03:C440  16   8   CMP $DFAC,X
03:C443  16   8   BEQ $03:C44F      ; Preserve each matching component of the second word.
03:C445  16   8   LDA $030C
03:C448  16   8   SEC
03:C449  16   8   SBC $DFAC,X
03:C44C  16   8   STA $030C         ; Store the second word after subtraction.
03:C44F  16   8   INX
03:C450  16   8   INX
03:C451  16   8   CPX #$0C
03:C453  16   8   BNE $03:C43A      ; Repeat with offsets 6, 8 and 10.
03:C455  16   8   LDA $030E
03:C458  16   8   AND $DF9A,X
03:C45B  16   8   CMP $DFAC,X
03:C45E  16   8   BEQ $03:C46A      ; Preserve each matching component of the third word.
03:C460  16   8   LDA $030E
03:C463  16   8   SEC
03:C464  16   8   SBC $DFAC,X
03:C467  16   8   STA $030E         ; Store the third word after subtraction.
03:C46A  16   8   INX
03:C46B  16   8   INX
03:C46C  16   8   CPX #$12
03:C46E  16   8   BNE $03:C455      ; Stop after offset 16 when the index reaches 18.
03:C470  16   8   SEP #$20          ; Return in byte mode.
03:C472   8   8   RTS
```

### 04:D3E8

Count other matching records in the type 2 pool.

```asm
; Source    M   X   Instruction       Interpretation
04:D3E8   8   8   REP #$30          ; Use word A and indexes for the scan.
04:D3EA  16  16   LDY #$0000
04:D3ED  16  16   LDX #$1D18
04:D3F0  16  16   LDA $0000,X
04:D3F3  16  16   BEQ $04:D40F      ; Only a zero first word skips the ID comparison. This includes mode in the occupancy test.
04:D3F5  16  16   SEP #$20
04:D3F7   8  16   LDA $000A,X       ; Read the candidate ID as one byte.
04:D3FA   8  16   CMP $0A
04:D3FC   8  16   REP #$20
04:D3FE  16  16   BNE $04:D40F      ; Skip IDs different from the caller. Position, mode value and parameter do not otherwise distinguish matches.
04:D400  16  16   TXA
04:D401  16  16   STA $0000,Y       ; Write the candidate slot to absolute scratch indexed by Y before testing for self.
04:D404  16  16   TDC
04:D405  16  16   STA $002C         ; Save the caller direct page for comparison.
04:D408  16  16   CPX $002C
04:D40B  16  16   BEQ $04:D40F      ; Do not advance Y for the caller.
04:D40D  16  16   INY               ; Advance Y twice for each other match, so the maximum result is 30 bytes.
04:D40E  16  16   INY
04:D40F  16  16   TXA
04:D410  16  16   CLC
04:D411  16  16   ADC #$0010        ; Walk by $10 bytes.
04:D414  16  16   TAX
04:D415  16  16   CMP #$1E18
04:D418  16  16   BCC $04:D3F0      ; Continue below $1E18.
04:D41A  16  16   SEP #$30          ; Return byte widths. The snow initializer uses TYA to set Z.
04:D41C   8   8   RTL
```

### 07:E26F

Publish shutdown from the turbine death path.

```asm
; Source    M   X   Instruction       Interpretation
07:E26F   8   8   LDA #$01
07:E271   8   8   STA $1F53         ; Store exactly one to $1F53, replacing the entire byte. Snow tests only bit 0.
07:E274   8   8   LDA #$01
07:E276   8   8   TRB $0A14         ; Clear bit 0 in $0A14.
07:E279   8   8   JSL $02D928       ; Reset the turbine slot itself. The snow controller retires on its own schedule.
07:E27D   8   8   RTS
```

### 80:DA23

Choose the type 2 scheduler on the bank $80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:DA23   8   8   LDX $1F2A
80:DA26   8   8   BEQ $80:DA2D      ; With $1F2A clear run the ordinary scan.
80:DA28   8   8   JSR $DB7E         ; Otherwise use the restricted scan.
80:DA2B   8   8   BRA $80:DA30      ; Do not scan the same slots again.
```

### 80:DA2D

Take the ordinary route.

```asm
; Source    M   X   Instruction       Interpretation
80:DA2D   8   8   JSR $DB5D         ; Call the type 2 scan with no high-bit requirement.
```

### 80:DB5D

Visit 16 ordinary slots in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
80:DB5D   8   8   REP #$20
80:DB5F  16   8   LDA #$1D18        ; Start at $1D18.
80:DB62  16   8   TCD               ; Set D to the slot base.
80:DB63  16   8   SEP #$30          ; Force eight-bit A, X and Y before reading slot data.
80:DB65   8   8   LDA $00
80:DB67   8   8   BEQ $80:DB70      ; Skip a zero activity byte.
80:DB69   8   8   LDA $0A           ; Read the event ID.
80:DB6B   8   8   ASL A             ; Double it for a word pointer.
80:DB6C   8   8   TAX
80:DB6D   8   8   JSR ($F6CF,X)     ; ID $03 uses word $80:F6D5. The table shares the program bank, shown on the inventory mirror.
80:DB70   8   8   REP #$21          ; Select word A and clear carry for the stride.
80:DB72  16   8   TDC
80:DB73  16   8   ADC #$0010
80:DB76  16   8   CMP #$1E18
80:DB79  16   8   BCC $80:DB62      ; Continue below the exclusive end $1E18.
80:DB7B  16   8   SEP #$30          ; Return in byte mode.
80:DB7D   8   8   RTS
```

### 80:DB7E

Restrict dispatch to slots whose activity has bit 7 set.

```asm
; Source    M   X   Instruction       Interpretation
80:DB7E   8   8   REP #$20
80:DB80  16   8   LDA #$1D18
80:DB83  16   8   TCD               ; Use the same 16-byte direct pages.
80:DB84  16   8   SEP #$30          ; Force byte widths before dispatch.
80:DB86   8   8   LDA $00
80:DB88   8   8   BPL $80:DB91      ; Skip both zero and positive activity bytes, including a fresh $01 snow slot.
80:DB8A   8   8   LDA $0A
80:DB8C   8   8   ASL A
80:DB8D   8   8   TAX
80:DB8E   8   8   JSR ($F6CF,X)     ; Use the identical ID-indexed directory.
80:DB91   8   8   REP #$21
80:DB93  16   8   TDC
80:DB94  16   8   ADC #$0010
80:DB97  16   8   CMP #$1E18
80:DB9A  16   8   BCC $80:DB83      ; Advance through $1E08 inclusive.
80:DB9C  16   8   SEP #$30
80:DB9E   8   8   RTS
```

### 80:F724

Call the snow handler through the type 2 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F724   8   8   JSL $03C17B       ; Long call to bank $03.
80:F728   8   8   RTS               ; Return to the scanning loop with the local return address.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x3-event-review.md`
- `docs/levels/native-level-animation.md`
- `docs/enemies/native/review/X3-WindTurbine.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `XSharp/Engine/Entities/Logical/ScrollingOverlay.cs`
- `XSharp.Tests/X3SnowfallSlotTests.cs`
- `docs/parity/native-code/x3/x3-proximity.md`
- `docs/parity/native-code/x3/x3-camera-scroll.md`

## Open questions

- Static review and package validation only. Exact camera-band entry frames, task contention, visible color values, register timing and complete scene parity were not tested. The acquisition code shown starts after a camera-band hit.
- All 14 primary package event lists and the compact events array in X3/11.xlevel events/vile-alive.json matched the inventory hashes. Stage 02 contains three buffalo_snow overlays and an immediate turbine OnKilled to StopSnowfall connection. The native shutdown flag is shared. XSharp groups snow by target name.
- ScrollingOverlay.AdvanceSnow uses a three-update preloaded transfer phase. Native $0040 and $1F5D gates can stall and selector three can still be pending on entry to darkening. Queue packet counts do not prove a frame duration. The downstream use of $1F60 was not determined.
- In waiting, XSharp calls Kill or RetireForProximity on the failing visit. The native code sets outer mode four and reaches its cleanup on a subsequent eligible dispatch. The visible effect of this distinction depends on scheduler and removal order.
