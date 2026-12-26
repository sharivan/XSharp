# X3 — Actor $41 patches five vertical bands in Doppler I

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The sole indexed type 3 placement of $41 is stage $0A, event 33 at $3C:F2F2, subtype zero, X 2352, Y 1936, flags 4. The matching X3/10.xlevel record follows $38 at (2360,1727). Actor $41 checks the sign of player X minus 2352 and shared bit 0 at $1F53 on admission only. At room coordinates it proceeds when X is strictly left of 2352 and the bit is set. Either rejection goes directly to retirement on the next dispatch and preserves the latch. On acceptance, dispatches 1 through 5 after admission request alternating patches 5 and 6 at opposite ends of successive bands. Dispatch 6 resets the counters. Dispatches 7 through 46 request patch $0B across eight interior columns in each of five bands. Dispatch 47 clears the bit and dispatch 48 releases the slot. These 45 requests expand to 360 foreground map stores under the stage $0A scripts. The adjacent $38 controller can set the bit. XSharp stores the record as original_object and resolves that class through the level loader. An implementation should keep the fixed world anchors, the transition without a write and the source rearm distinct from the stage variant patches 7 and 8.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor $41 direct page | +$00 | 1 | Slot occupancy. The release routine clears this and the state in a single word store. | `02:D92A` |
| Actor $41 direct page | +$01 | 1 | Byte offset into the local word table. Zero checks admission, two alternates ends, four fills the interior and six retires. | `3C:B52A`, `3C:B551`, `3C:B55E`, `3C:B595`, `3C:B5D4`, `02:D92A` |
| Actor $41 direct page | +$05 | 2 | Integer world X in pixels. Both passes replace the placement coordinate with fixed room positions. | `80:DD12`, `3C:B574`, `3C:B5BD`, `3C:B5E3` |
| Actor $41 direct page | +$08 | 2 | Integer world Y before the 56-pixel adjustment. The event Y of 1936 is not the first band anchor. | `80:DD16`, `3C:B57D`, `3C:B5C6`, `3C:B5E9` |
| Actor $41 direct page | +$0A | 1 | Ordinary object selector $41, doubled by the bank $80 dispatcher. | `80:DD20`, `80:DD22` |
| Actor $41 direct page | +$0C | 2 | Optional word offset of the source marker in bank $7E. Zero bypasses rearming. | `02:D91B`, `02:D91D`, `02:D924` |
| Actor $41 direct page | +$34 | 1 | Interior column counter. Values 7 down to 0 index eight words, then $FF advances the band. | `3C:B59B`, `3C:B5A0`, `3C:B5AA`, `3C:B5AC` |
| Actor $41 direct page | +$35 | 1 | Band countdown in both passes. A seed of 5 yields five valid indices 4 down to 0. Negative ends the pass. | `3C:B556`, `3C:B563`, `3C:B599`, `3C:B5A4`, `3C:B5B0` |
| Actor $41 direct page | +$3D | 1 | Previous and current script selector. Seed 6 produces 5, 6, 5, 6, 5 in the first pass. Every interior request uses $0B. | `3C:B55A`, `3C:B581`, `3C:B58D`, `3C:B5CC`, `3C:B5F6` |
| Absolute work RAM | $09DD | 2 | Player integer X in pixels. The branch uses the sign bit of a 16-bit subtraction, so equality rejects activation. | `3C:B53B`, `3C:B53F`, `3C:B542` |
| Absolute work RAM | $1F53 | 1 | Bit 0 links controllers. Actor $38 can set it when its own countdown byte is zero. Actor $41 tests once on entry and clears only after the last band. | `05:BCFF`, `3C:B546`, `3C:B549`, `3C:B5D8` |
| Absolute work RAM | $002C | 2 | Absolute horizontal origin in pixels. The patch interpreter reads the same word with direct page zero. | `3C:B5E5`, `02:C496` |
| Absolute work RAM | $002E | 2 | Absolute vertical origin in pixels. The corresponding starting cell rows are 104, 96, 88, 80 and 72. | `3C:B5EE`, `02:C49F` |
| Absolute work RAM | $1FAE | 1 | Stage byte widened and doubled. Stage $0A selects the relative entry at $05:E74D. | `02:C426`, `02:C429`, `02:C42C`, `02:C42F` |
| World offsets in data bank $06 | $06:C8B2 | 10 | Five words in ascending storage order, 0, 144, 0, 144 and 0 pixels. Indexed backward from the base X of 2360. | `3C:B571` |
| World offsets in data bank $06 | $06:C8BC | 10 | Five word displacements 512, 384, 256, 128 and 0 pixels, subtracted from 1727 using descending indices. | `3C:B57A`, `3C:B5C3` |
| World offsets in data bank $06 | $06:C8C6 | 16 | Eight words decrease from 112 to 0 by 16 in storage order. Reverse indexing produces interior cell columns 148 through 155. | `3C:B5BA` |
| Patch directory | $05:E74D | 2 | Relative word $0082 from $05:E739 locates $05:E7BB. The next stage offset $00AA leaves twenty words before its table. There is no local bounds test. | `02:C42F`, `02:C433` |
| Patch scratch at direct page zero | +$20 | 2 | Selected script address in data bank $05. Three nine-byte scripts use foreground byte 1, control $91, two zero deltas, a relative run pointer and a zero terminator. | `02:C436`, `02:C473`, `02:C4A5`, `02:C4A8` |
| Patch scratch at direct page zero | +$24 | 2 | Bank $05 word-stream pointer. It advances two bytes per foreground cell. | `02:C4AA`, `02:C4C2`, `02:C4CB`, `02:C4CD` |
| Patch scratch at direct page zero | +$0A | 2 | Remaining cell count. Control $91 requests eight cells, each one map word, with a vertical step of 16 pixels. | `02:C47A`, `02:C488`, `02:C4DC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAB1` | `4C FC` | `80` | `80:FC4C` | `80:DD24` | Type 3 ID $41 selects the long-call bridge using the doubled byte ID. |
| `3C:B530` | `39 B5` | `3C` | `3C:B539` | `3C:B52C` | Test player X and the shared bit. |
| `3C:B532` | `61 B5` | `3C` | `3C:B561` | `3C:B52C` | Issue alternating end patches. |
| `3C:B534` | `9E B5` | `3C` | `3C:B59E` | `3C:B52C` | Fill five bands of eight interior columns. |
| `3C:B536` | `DC B5` | `3C` | `3C:B5DC` | `3C:B52C` | Release the linked slot. |
| `80:FC4D` | `2A B5 3C` | encoded | `3C:B52A` | `80:FC4C` | Call the four-state terrain controller with the actor direct page intact. |
| `3C:B590` | `E1 B5` | `3C` | `3C:B5E1` | `3C:B58F` | Submit the current end column to the local coordinate adapter. |
| `3C:B5CF` | `E1 B5` | `3C` | `3C:B5E1` | `3C:B5CE` | Submit one interior column to the same coordinate adapter. |
| `3C:B5DD` | `17 D9 02` | encoded | `02:D917` | `3C:B5DC` | Clear the linked source marker if present and retire the slot. The service leaves X16. |
| `3C:B5F9` | `11 C4 02` | encoded | `02:C411` | `3C:B5F8` | Call the patch interpreter with both offsets retained. Its saved status, data bank and direct page are restored on return. |
| `05:BD07` | `31 BD` | `05` | `05:BD31` | `05:BD06` | Invoke the other controller's own patch adapter. |
| `02:C4B4` | `1B BF 04` | encoded | `04:BF1B` | `02:C4B3` | Resolve a scene and a word offset for the current world coordinates. |
| `02:C4C9` | `EF C4` | `02` | `02:C4EF` | `02:C4C8` | Test whether the write should also contribute to the display update. |
| `05:E7C5` | `32 EE` | `05` | `05:EE32` | `02:C433` | Stage $0A selector 5 chooses one eight-cell vertical foreground run. The script-relative data address resolves to $05:EF24. |
| `05:E7C7` | `3B EE` | `05` | `05:EE3B` | `02:C433` | Stage $0A selector 6 chooses one eight-cell vertical foreground run. The script-relative data address resolves to $05:EF34. |
| `05:E7D1` | `8B EE` | `05` | `05:EE8B` | `02:C433` | Stage $0A selector 11 chooses one eight-cell vertical foreground run. The script-relative data address resolves to $05:EFD4. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD10

Select a type 3 handler with the slot direct page and byte indices from the actor loop.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20          ; Widen A to save both integer coordinates before dispatch.
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24
80:DD1A  16   8   SEP #$20          ; Restore byte A. X is already eight bits at the slot call.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear bit 7 of the slot flags.
80:DD20   8   8   LDA $0A           ; Read the ID at +$0A.
80:DD22   8   8   ASL A             ; Double $41 to byte offset $82.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Fetch the bank $80 target at $FA2F plus X. The $41 word is at $FAB1.
```

### 80:FC4C

Cross from the ordinary actor table into bank $3C.

```asm
; Source    M   X   Instruction       Interpretation
80:FC4C   8   8   JSL $3CB52A       ; Call the four-state terrain controller with the actor direct page intact.
80:FC50   8   8   RTS               ; Return to the slot loop. Its next slot setup restores byte indices even after release.
```

### 3C:B52A

Dispatch by the even state byte without another shift.

```asm
; Source    M   X   Instruction       Interpretation
3C:B52A   8   8   LDX $01           ; Load X8 from +$01.
3C:B52C   8   8   JSR ($B530,X)     ; Index four bank $3C words by 0, 2, 4 or 6. There is no bounds test.
3C:B52F   8   8   RTL               ; The selected local routine returns here before the long return to the bridge.
```

### 3C:B539

Check the player boundary first and the shared latch second.

```asm
; Source    M   X   Instruction       Interpretation
3C:B539   8   8   REP #$20
3C:B53B  16   8   LDA $09DD         ; Read the integer player X as a word.
3C:B53E  16   8   SEC
3C:B53F  16   8   SBC #$0930        ; Compute a wrapping difference from $0930 with no incoming borrow.
3C:B542  16   8   BPL $3C:B54D      ; Reject a clear sign bit, including equality. The branch arrives with A16.
3C:B544  16   8   SEP #$20          ; On a negative difference switch to byte access.
3C:B546   8   8   LDA $1F53
3C:B549   8   8   BIT #$01          ; Test only bit 0 of the absolute work byte.
3C:B54B   8   8   BNE $3C:B554      ; Admit when set. The clear path falls through with A8.
```

### 3C:B54D

Reject this activation without consuming the shared bit.

```asm
; Source    M   X   Instruction       Interpretation
3C:B54D   8   8   SEP #$20          ; Both incoming widths normalize to A8 here. This listing follows the latch test.
3C:B54F   8   8   LDA #$06
3C:B551   8   8   STA $01           ; State 6 will release the slot on its next update.
3C:B553   8   8   RTS
```

### 3C:B554

Initialize both the countdown and the previous selector.

```asm
; Source    M   X   Instruction       Interpretation
3C:B554   8   8   LDA #$05
3C:B556   8   8   STA $35           ; Preload five bands. The first active index will be four.
3C:B558   8   8   LDA #$06
3C:B55A   8   8   STA $3D           ; Seed selector 6 so that the first request uses 5.
3C:B55C   8   8   LDA #$02
3C:B55E   8   8   STA $01           ; Schedule state 2. Admission itself issues no patch.
3C:B560   8   8   RTS
```

### 3C:B561

Walk the five staggered end columns with descending band indices.

```asm
; Source    M   X   Instruction       Interpretation
3C:B561   8   8   SEP #$20
3C:B563   8   8   DEC $35           ; Decrement the byte before using it.
3C:B565   8   8   BMI $3C:B593      ; Underflow skips all coordinate reads and enters the transition.
3C:B567   8   8   LDA $35
3C:B569   8   8   ASL A             ; Scale index 4 through 0 to word offsets 8 through 0.
3C:B56A   8   8   TAY
3C:B56B   8   8   REP #$20
3C:B56D  16   8   LDA #$0938
3C:B570  16   8   CLC
3C:B571  16   8   ADC $C8B2,Y       ; Add the bank $06 offset to X 2360. The ends alternate between 2360 and 2504.
3C:B574  16   8   STA $05           ; Replace the slot integer X.
3C:B576  16   8   LDA #$06BF
3C:B579  16   8   SEC
3C:B57A  16   8   SBC $C8BC,Y       ; Subtract the band displacement from Y 1727. Successive bands move upward by 128.
3C:B57D  16   8   STA $08           ; Store the unadjusted band anchor.
3C:B57F  16   8   SEP #$20
3C:B581   8   8   LDA $3D
3C:B583   8   8   CMP #$05
3C:B585   8   8   BNE $3C:B58B      ; A previous selector other than 5 produces 5.
3C:B587   8   8   LDA #$06
3C:B589   8   8   BRA $3C:B58D      ; A previous 5 produces 6 and skips the other immediate.
```

### 3C:B58B

Apply one alternating end patch and return.

```asm
; Source    M   X   Instruction       Interpretation
3C:B58B   8   8   LDA #$05          ; Choose selector 5 for the first, third and fifth bands.
3C:B58D   8   8   STA $3D           ; Save the selected byte for the next comparison.
3C:B58F   8   8   JSR $B5E1         ; Submit the current end column to the local coordinate adapter.
3C:B592   8   8   RTS
```

### 3C:B593

Switch passes in an update with no map request.

```asm
; Source    M   X   Instruction       Interpretation
3C:B593   8   8   LDA #$04
3C:B595   8   8   STA $01           ; State 4 walks the interior.
3C:B597   8   8   LDA #$05
3C:B599   8   8   STA $35           ; Reset the outer countdown to five.
3C:B59B   8   8   STZ $34           ; Zero makes the first column decrement wrap and immediately select band four.
3C:B59D   8   8   RTS
```

### 3C:B59E

Issue one interior request per invocation in row order from bottom to top.

```asm
; Source    M   X   Instruction       Interpretation
3C:B59E   8   8   SEP #$30          ; Force byte counters and indices before decrementing.
3C:B5A0   8   8   DEC $34           ; Decrement the column before use.
3C:B5A2   8   8   BPL $3C:B5AC      ; A nonnegative result keeps the same band.
3C:B5A4   8   8   DEC $35           ; The wrapped column advances the band countdown.
3C:B5A6   8   8   BMI $3C:B5D2      ; A negative band terminates before any table lookup.
3C:B5A8   8   8   LDA #$07
3C:B5AA   8   8   STA $34           ; Reload seven and use it immediately.
3C:B5AC   8   8   LDA $34
3C:B5AE   8   8   ASL A
3C:B5AF   8   8   TAX               ; X holds twice the column index.
3C:B5B0   8   8   LDA $35
3C:B5B2   8   8   ASL A
3C:B5B3   8   8   TAY               ; Y holds twice the band index.
3C:B5B4   8   8   REP #$20
3C:B5B6  16   8   LDA #$0948
3C:B5B9  16   8   CLC
3C:B5BA  16   8   ADC $C8C6,X       ; Add the bank $06 displacement to 2376. Descending indices give X 2376 through 2488 by 16.
3C:B5BD  16   8   STA $05           ; Store the interior X coordinate.
3C:B5BF  16   8   LDA #$06BF
3C:B5C2  16   8   SEC
3C:B5C3  16   8   SBC $C8BC,Y       ; Reuse the same band table and base 1727.
3C:B5C6  16   8   STA $08           ; Store the band anchor before adjustment.
3C:B5C8  16   8   SEP #$20
3C:B5CA   8   8   LDA #$0B
3C:B5CC   8   8   STA $3D           ; Set selector $0B for all 40 interior requests.
3C:B5CE   8   8   JSR $B5E1         ; Submit one interior column to the same coordinate adapter.
3C:B5D1   8   8   RTS
```

### 3C:B5D2

Finish the grid without an extra write.

```asm
; Source    M   X   Instruction       Interpretation
3C:B5D2   8   8   LDA #$06
3C:B5D4   8   8   STA $01           ; Schedule release for the following dispatch.
3C:B5D6   8   8   LDA #$01
3C:B5D8   8   8   TRB $1F53         ; Clear only bit 0. The two active states do not recheck the latch before this operation.
3C:B5DB   8   8   RTS
```

### 3C:B5DC

Run the standard linked retirement service.

```asm
; Source    M   X   Instruction       Interpretation
3C:B5DC   8   8   JSL $02D917       ; Clear the linked source marker if present and retire the slot. The service leaves X16.
```

### 3C:B5E0

Return from state 6 with A8 and X16.

```asm
; Source    M   X   Instruction       Interpretation
3C:B5E0   8  16   RTS               ; RTS and the subsequent RTL are independent of index width.
```

### 3C:B5E1

Adapt integer slot coordinates to the stage patch service.

```asm
; Source    M   X   Instruction       Interpretation
3C:B5E1   8   8   REP #$21
3C:B5E3  16   8   LDA $05
3C:B5E5  16   8   STA $002C         ; Copy the full X word to the absolute scratch address, independent of the slot direct page.
3C:B5E8  16   8   SEC
3C:B5E9  16   8   LDA $08
3C:B5EB  16   8   SBC #$0038        ; Subtract 56 pixels from the band anchor.
3C:B5EE  16   8   STA $002E         ; Write the full Y origin. The five values are 1671, 1543, 1415, 1287 and 1159.
3C:B5F1  16   8   AND #$00FF        ; This mask occurs after the word store and cannot truncate the saved origin.
3C:B5F4  16   8   SEP #$20
3C:B5F6   8   8   LDA $3D           ; Load the selector as a byte.
3C:B5F8   8   8   JSL $02C411       ; Call the patch interpreter with both offsets retained. Its saved status, data bank and direct page are restored on return.
3C:B5FC   8   8   RTS
```

### 05:BCF7

Interacting $38 controller at the neighboring placement, conditional latch publication.

```asm
; Source    M   X   Instruction       Interpretation
05:BCF7   8   8   SEP #$20
05:BCF9   8   8   LDA $35           ; This is the other slot's private +$35.
05:BCFB   8   8   BNE $05:BD02      ; A nonzero byte bypasses publication.
05:BCFD   8   8   LDA #$01
05:BCFF   8   8   TSB $1F53         ; Set bit 0 without disturbing the other seven bits of the shared byte.
05:BD02   8   8   LDA #$04
05:BD04   8   8   STA $01           ; Both paths schedule state 4 in the other slot.
05:BD06   8   8   JSR $BD31         ; Invoke the other controller's own patch adapter.
05:BD09   8   8   RTS
```

### 02:C41A

Resolve the stage-specific script, entering with Y8 equal to twice the selector from $02:C418.

```asm
; Source    M   X   Instruction       Interpretation
02:C41A   8   8   PHD               ; Preserve the caller's direct page and data bank.
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Read absolute tables in bank $05.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Use direct page zero for patch scratch.
02:C424   8   8   REP #$31          ; Widen both registers. The masked stage word also leaves carry clear after doubling.
02:C426  16  16   LDA $1FAE         ; Read the stage, then retain only its low byte.
02:C429  16  16   AND #$00FF
02:C42C  16  16   ASL A
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Add the relative stage offset at $05:E74D to twice the selector for stage $0A.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; Fetch a bank $05 script word at $E7BB plus twice the selector.
02:C436  16  16   STA $20           ; Install the script pointer in zero-page scratch.
```

### 02:C444

Start the layer selection with a foreground base of zero.

```asm
; Source    M   X   Instruction       Interpretation
02:C444  16  16   LDX #$0000
02:C447  16  16   LDA ($20)         ; Read the beginning of the script.
02:C449  16  16   BNE $02:C44E      ; Each of the three selected scripts is nonzero.
02:C44B  16  16   JMP $C4EB         ; A zero word would skip processing.
```

### 02:C44E

Check the foreground mask bit.

```asm
; Source    M   X   Instruction       Interpretation
02:C44E  16  16   LSR A             ; Shift the foreground bit into carry.
02:C44F  16  16   BCS $02:C460      ; A set bit keeps the zero base and starts the command list at offset one.
```

### 02:C473

Decode control $91 on the foreground path with Y equal to one.

```asm
; Source    M   X   Instruction       Interpretation
02:C473  16  16   LDA ($20),Y
02:C475  16  16   AND #$007F        ; Mask bit 7 and retain $11.
02:C478  16  16   BEQ $02:C4EB      ; A zero low field ends the script after this run.
02:C47A  16  16   LSR A             ; Split $11 into a count of eight and a set direction bit.
02:C47B  16  16   BCC $02:C486      ; Carry set chooses vertical advancement.
02:C47D  16  16   LDX #$0001
02:C480  16  16   INC $1FEA
02:C483  16  16   INC $1FEA         ; Two increments select scratch word $02 for movement.
02:C486  16  16   STX $08
02:C488  16  16   STA $0A           ; Save eight map writes for this command.
```

### 02:C493

Read the three command words and select foreground lookup.

```asm
; Source    M   X   Instruction       Interpretation
02:C493  16  16   LDA ($20),Y
02:C495  16  16   CLC
02:C496  16  16   ADC $2C           ; The zero horizontal delta retains the supplied X.
02:C498  16  16   STA $00
02:C49A  16  16   INY
02:C49B  16  16   INY
02:C49C  16  16   LDA ($20),Y
02:C49E  16  16   CLC
02:C49F  16  16   ADC $2E           ; The zero vertical delta retains the adjusted Y.
02:C4A1  16  16   STA $02
02:C4A3  16  16   INY
02:C4A4  16  16   INY
02:C4A5  16  16   LDA ($20),Y
02:C4A7  16  16   CLC
02:C4A8  16  16   ADC $20           ; Add a relative displacement to the script address in bank $05.
02:C4AA  16  16   STA $24           ; Store the run data address separately from the script cursor.
02:C4AC  16  16   INY
02:C4AD  16  16   INY
02:C4AE  16  16   PHY
02:C4AF  16  16   LDA $28
02:C4B1  16  16   BNE $02:C4B9      ; Each of these scripts starts with layer byte 1, which selects the foreground path with $28 zero.
02:C4B3  16  16   JSL $04BF1B       ; Resolve a scene and a word offset for the current world coordinates.
02:C4B7  16  16   BRA $02:C4BD      ; Join the map writer with A holding the byte offset.
```

### 02:C4BD

Commit the map word before the display-window test.

```asm
; Source    M   X   Instruction       Interpretation
02:C4BD  16  16   PLY
02:C4BE  16  16   CLC
02:C4BF  16  16   ADC $28
02:C4C1  16  16   TAX
02:C4C2  16  16   LDA ($24)         ; Read a word from the patch data stream.
02:C4C4  16  16   STA $7E2800,X     ; Write the selected scene cell even if it is outside the camera.
02:C4C8  16  16   JSR $C4EF         ; Test whether the write should also contribute to the display update.
02:C4CB  16  16   INC $24
02:C4CD  16  16   INC $24           ; Advance the run pointer by one word.
02:C4CF  16  16   PHX
02:C4D0  16  16   LDX $1FEA         ; Select Y via the direction offset of two.
02:C4D3  16  16   LDA $00,X
02:C4D5  16  16   CLC
02:C4D6  16  16   ADC #$0010        ; Increase world Y by 16 pixels for the next cell.
02:C4D9  16  16   STA $00,X
02:C4DB  16  16   PLX
02:C4DC  16  16   DEC $0A
02:C4DE  16  16   BNE $02:C4AE      ; Repeat until all eight stores have run.
```

### 02:D917

Release a linked type 3 slot and make its source eligible again.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10          ; Use a 16-bit index for the link.
02:D91B   8  16   LDX $0C
02:D91D   8  16   BEQ $02:D928      ; A null link skips the source byte clear.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB
02:D924   8  16   STZ $0000,X       ; Clear one byte at $7E:0000 plus the saved link.
02:D927   8  16   PLB
02:D928   8  16   REP #$20
02:D92A  16  16   STZ $00           ; Clear occupancy and state together.
02:D92C  16  16   STZ $02           ; Clear the next pair of local bytes.
02:D92E  16  16   STZ $0E           ; Clear the slot flag word.
02:D930  16  16   SEP #$20
02:D932   8  16   RTL               ; Return in A8 and X16.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `docs/levels/native-stage-variants.md`
- `docs/parity/native-code/x3/x3-event-1b.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `docs/parity/native-code/x3/x3-actor-hotareeca.md`

## Open questions

- Static dispatch counts assume continuous processing of the same slot and an unchanged stage. Pause, event streaming, reactivation and exact elapsed frames remain untested.
- The neighboring $38 row and the shared bit establish an interaction. Event order alone cannot establish when the bit is first set, all possible writers or the order of active updates.
- The 360 distinct world cells may map through repeated scene numbers. Display updates have their own camera checks. No claim is made about distinct physical words changed, appearance or live collision outcomes.
- No name was inferred from the placement. The reviewed paths use no subtype, combat descriptor or child allocation. The generic XSharp loader does not establish provider coverage or runtime parity.
