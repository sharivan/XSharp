# X2 — Blecker spotlight sweep, alarm retention and slot order

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. Type 3 ID $55 dispatches to $29:9975. Stage 05 contains eleven sources and eight independent type 3 ID $37 receivers, all retained in the package as original_object. The ten moving selectors $00 through $09 occur once each. The automatic placement at $29:E894 has selector $80. Initialization already falls into the scan, including a wrapped table read for $80 before its sign is tested. Successful detection increments a shared byte, suspending the local sweep counter and velocity for 129 eligible recovery updates. Moving sources have distinct presentation and retirement windows. The recovery path does not apply the broad camera retirement window. Recovery completion clears the entire alarm byte, but an exit can release the source while leaving that byte nonzero. Receivers read the current value individually in slot order. No child pointer is needed to signal a particular block.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 actor pool | $0D18 + $40 * n | 64 | Fifteen slots, n zero through fourteen. Normal updates dispatch all nonzero active bytes in ascending order. | `00:D1C3`, `00:D1C9`, `00:D1D8`, `00:D1DB` |
| Spotlight direct page | +$01 | 1 | Even byte phase offset. Zero initializes, two scans, four recovers. | `29:9975`, `00:DA24`, `29:9A04`, `29:9AA0` |
| Spotlight direct page | +$0A | 1 | Type 3 ID $55 used to choose the bank-zero veneer. | `00:D221`, `00:DA2A` |
| Spotlight direct page | +$0B | 1 | Route byte. Multiplication wraps before the sign test. Nonnegative routes scan and negative routes trigger automatically. Moving routes also alternate their presentation attempt by parity. | `29:9989`, `29:998E`, `29:99B6`, `29:9A49`, `29:9AA7` |
| Spotlight direct page | +$0C | 2 | Placement status offset in bank $7E used by retirement if nonzero. | `00:DB4F`, `00:DB58` |
| Spotlight direct page | +$0E | 1 | Presentation flags. Bit seven is cleared on ordinary dispatch and $81 is written on a narrow-window hit before capacity is tested. | `00:D21F`, `00:D87B`, `00:D882` |
| Spotlight direct page | +$12 | 1 | Presentation table byte offset eight, separate from the sweep route. | `29:9987`, `00:D886` |
| Spotlight direct page | +$1A | 4 | Live signed 8.8 velocity pair, X then upward Y. Both words reverse on countdown expiry and remain stored in recovery. | `29:9998`, `29:999F`, `29:9A28`, `29:9A30` |
| Spotlight direct page | +$20 | 2 | Receiver word offset $D88F in inherited DB=$06. Center offsets are zero and radii are sixteen pixels on both axes. | `29:99A4`, `08:D866`, `08:D89E` |
| Spotlight direct page | +$33 | 1 | Remaining missed detections before reversal. Loaded with floor of half the period, later reloaded with the full byte. A successful detection does not decrement it. | `29:99AE`, `29:9A1C`, `29:9A36` |
| Spotlight direct page | +$34 | 1 | Full period byte, independent of the remaining sweep count. | `29:99AB`, `29:9A34` |
| Spotlight direct page | +$35 | 4 | Initial VX and VY copies. The reversal logic updates the live velocity words only. | `29:9996`, `29:999D` |
| Spotlight direct page | +$3A | 1 | Local recovery counter initialized to $0F and incremented until $90. The next alarm overwrites it. | `29:9A18`, `29:9A78`, `29:9A7A` |
| Spotlight direct page | +$3B | 4 | Temporary X and Y integer words used to restore the moved position after testing the player tile. | `29:99CF`, `29:99D3`, `29:99EE`, `29:99F2` |
| Route records in DB=$06 | $D893 + 5 * i | 5 | Signed VX word, signed upward VY word and period byte. The ten placed moving selectors give periods 85, 74, 39, 67, 40, 58, 45, 32, 29 and 39. Only seven and eight move vertically. The automatic read is separate from these ten records. | `29:9993`, `29:999A`, `29:99A8` |
| Low WRAM | $1F57 | 1 | Shared alarm byte incremented on each trigger and entirely cleared on a successful recovery. Both receiver reads test for zero. No owner link or decrement on retirement. | `29:99FF`, `29:9A9B`, `03:A6E3`, `03:A742` |
| Low WRAM | $00CA | 4 | Four shared control bytes. Detection writes $13 and three zeros. Recovery writes the absolute difference from 16 to $CB using the masked operand except after the service. Red runs 0 through 17 then 14 down to 1 four times. Completion clears $CB. | `29:9A0A`, `29:9A0D`, `29:9A10`, `29:9A13`, `29:9A96`, `29:9AA4` |
| Low WRAM | $09CC | 1 | Global counter used with the route low bit to alternate the presentation request. | `29:9A45`, `29:9AAB` |
| Low WRAM | $00ED | 1 | Count for the list selected by offset eight, capped at 32 entries. | `00:D904`, `00:D915` |
| Low WRAM | $0840 + 2 * n | 2 | Word-sized actor slot address, n zero through 31. Source coordinates are not copied into this list. | `00:D90B`, `00:D910` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:D3DB` | `9E E5` | `29` | `29:E59E` | `00:DBA1` | Bank $29 word directory at $D3D1 plus stage five times two. |
| `00:D1CE` | `11 D2` | `00` | `00:D211` | `00:D1CD` | Ordinary actor entry with coordinate backup. |
| `00:FC38` | `03 FE` | `00` | `00:FE03` | `00:D225` | ID $55 selects byte offset $AA in the $FB8E program-bank table. |
| `00:FE04` | `75 99 29` | encoded | `29:9975` | `00:FE03` | Long call into the spotlight dispatcher. |
| `29:997B` | `81 99` | `29` | `29:9981` | `29:9977` | Phase zero, first of three bank-$29 words. |
| `29:997D` | `B6 99` | `29` | `29:99B6` | `29:9977` | Phase two, shared scan entry also reached by initialization fallthrough. |
| `29:997F` | `6C 9A` | `29` | `29:9A6C` | `29:9977` | Phase four, recovery without scan motion. |
| `29:9982` | `22 DA 00` | encoded | `00:DA22` | `29:9981` | Shared actor setup selects phase two. |
| `29:99BB` | `AF D9 00` | encoded | `00:D9AF` | `29:99BA` | Signed movement before overlap. |
| `29:99C4` | `65 D8 08` | encoded | `08:D865` | `29:99C3` | Shared receiver test with X=$09D8. |
| `29:99E6` | `5C CB 08` | encoded | `08:CB5C` | `29:99E5` | Terrain query with temporarily substituted player coordinates. |
| `29:9A41` | `BA 9A` | `29` | `29:9ABA` | `29:9A40` | Broad camera retirement check on scan updates. |
| `29:9A50` | `59 D8 00` | encoded | `00:D859` | `29:9A4F` | Narrow-window presentation attempt during a scan. |
| `29:9AB6` | `59 D8 00` | encoded | `00:D859` | `29:9AB5` | The same presentation attempt during recovery. |
| `00:D897` | `04 D9` | `00` | `00:D904` | `00:D88C` | Program-bank table $D88F plus eight. This selects list $0840, not the receiver at $06:D88F. |
| `29:9A68` | `4B DB 00` | encoded | `00:DB4B` | `29:9A67` | Placement-aware release without a shared alarm reset. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Reset sets the inherited data bank after a descending word copy entered with REP #$30 at $801E.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Return to byte operands and indices.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; DB becomes $06. JSL into bank $29 selects code independently.
```

### 00:DB96

The stream loader has installed D=0 and SEP #$30.

```asm
; Source    M   X   Instruction       Interpretation
00:DB96   8   8   LDA #$29
00:DB98   8   8   PHA
00:DB99   8   8   PLB               ; Select DB=$29 for the event stream.
00:DB9A   8   8   LDA $1FAD         ; Read the stage ID. Double it as a byte offset.
00:DB9D   8   8   ASL A
00:DB9E   8   8   TAX
00:DB9F   8   8   REP #$20
00:DBA1  16   8   LDA $D3D1,X       ; Stage 05 selects the word at $29:D3DB.
00:DBA4  16   8   STA $10           ; The stream starts at $29:E59E. Source records are seven bytes each within their column groups.
```

### 00:D1C1

Ordinary type 3 pass. Slots are visited in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18        ; Start at $0D18.
00:D1C6  16   8   TCD               ; The current slot becomes the actor direct page.
00:D1C7  16   8   SEP #$30          ; Normalize widths for each dispatch, including after an actor retires with X16.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Skip an inactive slot.
00:D1CD   8   8   JSR $D211         ; Record previous coordinates before the ID dispatch.
```

### 00:D1D0

The ordinary continuation is shown after an M8/X8 return. A retirement can leave X16 until the next SEP.

```asm
; Source    M   X   Instruction       Interpretation
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; Nonzero $1F27 switches to the restricted pass continuation.
00:D1D5   8   8   REP #$21          ; Select word A and clear carry for the stride.
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Advance by 64 bytes.
00:D1DB  16   8   CMP #$10D8        ; The exclusive end is $10D8, giving fifteen slots.
00:D1DE  16   8   BCC $00:D1C6      ; An alarm write by an earlier slot is available to a later receiver in this pass.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D1E3

Restricted passes still dispatch slots with bit 7 of the active byte set.

```asm
; Source    M   X   Instruction       Interpretation
00:D1E3   8   8   REP #$20
00:D1E5  16   8   LDA #$0D18
00:D1E8  16   8   TCD               ; Install the restricted slot direct page.
00:D1E9  16   8   SEP #$30
00:D1EB   8   8   LDA $00
00:D1ED   8   8   BEQ $00:D1FE      ; Skip an empty slot.
00:D1EF   8   8   BPL $00:D1F6      ; A positive active byte skips this controller call.
00:D1F1   8   8   JSR $D21B         ; The negative-byte route enters the common dispatch after the coordinate backup.
00:D1F4   8   8   BRA $00:D1FE      ; Continue with the next slot decision.
```

### 00:D211

Resolve type 3 ID $55 through a program-bank word indexed by twice the ID.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Save the integer X before controller work.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Save the integer Y.
00:D21B  16   8   SEP #$20          ; Both paths join with byte A and byte indices.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear bit 7 of the presentation byte before invoking the actor.
00:D221   8   8   LDA $0A           ; Read the ID, separate from the route byte.
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; $55 times two gives $AA, so the selected word is at $00:FC38. No local range check.
```

### 00:FE03

Short-call veneer for the alarm source.

```asm
; Source    M   X   Instruction       Interpretation
00:FE03   8   8   JSL $299975       ; Long call to the spotlight controller with the slot still in D.
```

### 00:FE07

Veneer return.

```asm
; Source    M   X   Instruction       Interpretation
00:FE07   8   8   RTS               ; RTS is width independent. Ordinary completion returns M8/X8 and retirement can return M8/X16.
```

### 29:9975

The controller dispatches by a byte offset, not by route number.

```asm
; Source    M   X   Instruction       Interpretation
29:9975   8   8   LDX $01           ; Load phase $00, $02 or $04 from the actor.
29:9977   8   8   JSR ($997B,X)     ; Index three contiguous program-bank words. No phase bound check.
```

### 29:997A

Return from the controller.

```asm
; Source    M   X   Instruction       Interpretation
29:997A   8   8   RTL               ; RTL follows the local phase RTS. X may be sixteen bits after retirement.
```

### 29:9981

Entry selects the regular phase and installs velocity, receiver and timing before scanning immediately.

```asm
; Source    M   X   Instruction       Interpretation
29:9981   8   8   JSL $00DA22       ; The shared type 3 initializer sets +$01 to two and clears existing movement words.
29:9985   8   8   LDA #$08
29:9987   8   8   STA $12           ; Store byte offset eight for the presentation list dispatcher.
29:9989   8   8   LDA $0B           ; Read the unmasked subtype before any sign test.
29:998B   8   8   ASL A
29:998C   8   8   ASL A
29:998D   8   8   CLC               ; Discard the carry after shifting twice.
29:998E   8   8   ADC $0B           ; A8 wraps 5 times the subtype modulo 256. $80 therefore gives offset $80, not zero.
29:9990   8   8   TAX
29:9991   8   8   REP #$20          ; Widen A only. X retains the byte offset.
29:9993  16   8   LDA $D893,X       ; Load native signed VX from DB:$D893+X. For $80 this reads $06:D913.
29:9996  16   8   STA $35           ; Save the original X velocity separately from the working value.
29:9998  16   8   STA $1A           ; Write the live horizontal velocity.
29:999A  16   8   LDA $D895,X       ; Load signed upward VY from the next word.
29:999D  16   8   STA $37           ; Keep a separate initial Y velocity.
29:999F  16   8   STA $1C           ; Write live VY.
29:99A1  16   8   LDA #$D88F
29:99A4  16   8   STA $20           ; Install the centered receiver offset $D88F.
29:99A6  16   8   SEP #$20          ; Narrow A before the single period byte.
29:99A8   8   8   LDA $D897,X
29:99AB   8   8   STA $34           ; Save the full period.
29:99AD   8   8   LSR A
29:99AE   8   8   STA $33           ; Logical shift divides by two with truncation for the first sweep.
29:99B0   8   8   LDA #$00
29:99B2   8   8   JSL $08C690       ; Initialize the animation service. Its status restore permits byte input on fallthrough to $99B6.
```

### 29:99B6

Scan. Detection occurs after motion. The automatic source branches around motion and both tests.

```asm
; Source    M   X   Instruction       Interpretation
29:99B6   8   8   LDA $0B
29:99B8   8   8   BMI $29:99FF      ; Any negative subtype takes the automatic route. The only placed example is $80.
29:99BA   8   8   JSL $00D9AF       ; Integrate X by adding VX and Y by subtracting VY. Both fractional bytes participate.
29:99BE   8   8   REP #$10          ; Select 16-bit indices to address the player.
29:99C0   8  16   LDX #$09D8
29:99C3   8  16   JSL $08D865       ; Use the player slot at $09D8 as the other receiver. A missing descriptor returns carry clear.
29:99C7   8  16   SEP #$10          ; Restore byte indices without changing carry.
29:99C9   8   8   BCC $29:9A1C      ; No overlap takes the decrement path.
29:99CB   8   8   REP #$20
29:99CD  16   8   LDA $05
29:99CF  16   8   STA $3B           ; Save the moved source X word.
29:99D1  16   8   LDA $08
29:99D3  16   8   STA $3D           ; Save the moved source Y word.
29:99D5  16   8   LDA $09DD
29:99D8  16   8   STA $05           ; Substitute player integer X in the actor. The source fraction is unchanged.
29:99DA  16   8   LDA $09E0
29:99DD  16   8   STA $08           ; Substitute player integer Y.
29:99DF  16   8   SEP #$20
29:99E1   8   8   STZ $29           ; Zero both probe offsets.
29:99E3   8   8   STZ $2A
29:99E5   8   8   JSL $08CB5C       ; Read the terrain code at the substituted location.
29:99E9   8   8   STA $0000         ; Save the code while restoring the source position.
29:99EC   8   8   REP #$20
29:99EE  16   8   LDA $3B
29:99F0  16   8   STA $05           ; Restore the post-movement X.
29:99F2  16   8   LDA $3D
29:99F4  16   8   STA $08           ; Restore the post-movement Y.
29:99F6  16   8   SEP #$20
29:99F8   8   8   LDA $0000
29:99FB   8   8   CMP #$0F
29:99FD   8   8   BEQ $29:9A1C      ; An exact unmasked code $0F suppresses detection and consumes a sweep count.
29:99FF   8   8   INC $1F57         ; Increment the shared alarm as an eight-bit value. A second source can raise one to two.
29:9A02   8   8   LDA #$04
29:9A04   8   8   STA $01           ; Select recovery next time this slot is dispatched.
29:9A06   8   8   STZ $02           ; Clear the secondary state.
29:9A08   8   8   LDA #$13
29:9A0A   8   8   STA $00CA         ; Set global control byte $CA to $13.
29:9A0D   8   8   STZ $00CB         ; Clear $CB, $CC and $CD independently.
29:9A10   8   8   STZ $00CC
29:9A13   8   8   STZ $00CD
29:9A16   8   8   LDA #$0F
29:9A18   8   8   STA $3A           ; Begin local recovery at 15.
29:9A1A   8   8   BRA $29:9A38      ; Skip decrement and reversal on an alarm, even if the previous remaining count was one.
```

### 29:9A1C

Failed detection and common scan tail. The alarm branch joins at $9A38.

```asm
; Source    M   X   Instruction       Interpretation
29:9A1C   8   8   DEC $33           ; Decrement the local sweep countdown after a miss or excluded tile.
29:9A1E   8   8   BNE $29:9A38      ; A nonzero remainder keeps the current velocity.
29:9A20   8   8   REP #$20
29:9A22  16   8   LDA $1A
29:9A24  16   8   EOR #$FFFF
29:9A27  16   8   INC A
29:9A28  16   8   STA $1A           ; Complement and increment the working VX word. The initial copy is not changed.
29:9A2A  16   8   LDA $1C
29:9A2C  16   8   EOR #$FFFF
29:9A2F  16   8   INC A
29:9A30  16   8   STA $1C           ; Negate the working VY word too.
29:9A32  16   8   SEP #$20
29:9A34   8   8   LDA $34
29:9A36   8   8   STA $33           ; Reload the full period after a reversal.
29:9A38   8   8   LDA $0B
29:9A3A   8   8   BMI $29:9A53      ; Automatic sources bypass animation advance, the broad camera test and the presentation attempt.
29:9A3C   8   8   JSL $08C673       ; Advance animation before checking whether the moving slot remains in range.
29:9A40   8   8   JSR $9ABA         ; Check the broad camera window. This also runs on a moving source detection update.
29:9A43   8   8   BCS $29:9A60      ; Carry set retires the source without executing a recovery clear.
29:9A45   8   8   LDA $09CC
29:9A48   8   8   CLC
29:9A49   8   8   ADC $0B           ; Combine global counter and route parity.
29:9A4B   8   8   AND #$01
29:9A4D   8   8   BEQ $29:9A53      ; Only odd sums request presentation.
29:9A4F   8   8   JSL $00D859       ; Call the separate narrow window and priority queue service.
29:9A53   8   8   REP #$20
29:9A55  16   8   LDA $09DD
29:9A58  16   8   CMP #$1BC0        ; Compare the player integer X with $1BC0 after all scan work.
29:9A5B  16   8   SEP #$20
29:9A5D   8   8   BPL $29:9A60      ; BPL uses bit 15 of X minus $1BC0. On stage coordinates at or above the threshold retire.
29:9A5F   8   8   RTS
```

### 29:9A60

Shared retirement reached from the scan tail or at the start of recovery.

```asm
; Source    M   X   Instruction       Interpretation
29:9A60   8   8   LDA $0B
29:9A62   8   8   BPL $29:9A67      ; Nonnegative selectors skip the global $CB reset.
29:9A64   8   8   STZ $00CB         ; Automatic sources clear $CB. This does not change $1F57.
29:9A67   8   8   JSL $00DB4B       ; Release the slot and its placement. The helper returns M8/X16.
```

### 29:9A6B

Return after placement release with word indices.

```asm
; Source    M   X   Instruction       Interpretation
29:9A6B   8  16   RTS               ; Return to the phase dispatcher without normalizing X.
```

### 29:9A6C

Recovery checks exit before incrementing its own timer. It performs no sweep or alarm detection.

```asm
; Source    M   X   Instruction       Interpretation
29:9A6C   8   8   REP #$20
29:9A6E  16   8   LDA $09DD
29:9A71  16   8   CMP #$1BC0        ; Compare player X before the first possible recovery side effect.
29:9A74  16   8   SEP #$20
29:9A76   8   8   BPL $29:9A60      ; If the subtraction has a clear sign, retire before even the final shared clear.
29:9A78   8   8   INC $3A           ; Increment the local timer. The initial $0F becomes $10.
29:9A7A   8   8   LDA $3A
29:9A7C   8   8   CMP #$90
29:9A7E   8   8   BEQ $29:9A9B      ; At $90, exactly 129 increments after detection, jump to completion.
29:9A80   8   8   AND #$1F          ; Mask A to the five low timer bits. CMP preserves this masked value.
29:9A82   8   8   CMP #$01
29:9A84   8   8   BNE $29:9A8E      ; Skip both the service and the full timer reload unless A equals one.
29:9A86   8   8   LDA #$7A
29:9A88   8   8   JSL $00851E       ; Submit a CPU-side request on recovery updates 18, 50, 82 and 114.
29:9A8C   8   8   LDA $3A           ; Only timers $21, $41, $61 and $81 reload the full byte here.
29:9A8E   8   8   SEC
29:9A8F   8   8   SBC #$10          ; Subtract 16 with carry set from this masked or reloaded operand.
29:9A91   8   8   BPL $29:9A96      ; Masked operands 0 and 2 through 15 take the negative path.
29:9A93   8   8   EOR #$FF          ; Complement the negative byte. The following increment gives its magnitude.
29:9A95   8   8   INC A
29:9A96   8   8   STA $00CB         ; Publish the derived byte in $CB. Multiple recovering sources can write this byte in slot order.
29:9A99   8   8   BRA $29:9AA7      ; Continue to the presentation parity test.
```

### 29:9A9B

Completion clears shared state without polling the other sources. Earlier recovery updates join at $9AA7.

```asm
; Source    M   X   Instruction       Interpretation
29:9A9B   8   8   STZ $1F57         ; Clear the entire alarm byte, not just one contribution.
29:9A9E   8   8   LDA #$02
29:9AA0   8   8   STA $01           ; Select scan phase for a later invocation. No immediate rescan here.
29:9AA2   8   8   STZ $02           ; Reset the secondary state.
29:9AA4   8   8   STZ $00CB         ; Reset $CB. The local timer remains $90 until the next detection.
29:9AA7   8   8   LDA $0B
29:9AA9   8   8   BMI $29:9AB9      ; Automatic sources return without presentation.
29:9AAB   8   8   LDA $09CC
29:9AAE   8   8   CLC
29:9AAF   8   8   ADC $0B           ; Combine the current global counter and route parity.
29:9AB1   8   8   AND #$01
29:9AB3   8   8   BEQ $29:9AB9      ; Even sums skip presentation.
29:9AB5   8   8   JSL $00D859       ; Only the narrow window is checked here. No call to $9ABA and no movement during recovery.
29:9AB9   8   8   RTS
```

### 29:9ABA

The broad retirement window uses unsigned comparisons on wrapped 16-bit differences.

```asm
; Source    M   X   Instruction       Interpretation
29:9ABA   8   8   REP #$20
29:9ABC  16   8   SEC
29:9ABD  16   8   LDA $05
29:9ABF  16   8   SBC $1E5D         ; Subtract camera X from source X.
29:9AC2  16   8   CLC
29:9AC3  16   8   ADC #$00A0
29:9AC6  16   8   CMP #$0240        ; After adding 160, compare against 576. Accepted relative X is -160 through 415.
29:9AC9  16   8   BCS $29:9AD8      ; Out-of-range X returns carry set immediately.
29:9ACB  16   8   SEC
29:9ACC  16   8   LDA $08
29:9ACE  16   8   SBC $1E60         ; Subtract camera Y from source Y.
29:9AD1  16   8   CLC
29:9AD2  16   8   ADC #$00A0
29:9AD5  16   8   CMP #$0220        ; After adding 160, compare against 544. Accepted relative Y is -160 through 383.
29:9AD8  16   8   SEP #$20          ; Narrow A while retaining the comparison carry.
29:9ADA   8   8   RTS
```

### 00:DA22

Shared type 3 defaults on the spotlight entry path.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01           ; Set main phase two. The spotlight continues its own initialization after this return.
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28           ; Set the generic slot field to three.
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A
00:DA2D   8   8   ASL A
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; The doubled ID minus two selects the actor metadata record.
00:DA32   8   8   STA $16           ; Save the first record byte.
00:DA34   8   8   LDA $A34E,X
00:DA37   8   8   TAX               ; Use the second byte as the index into two WRAM tables.
00:DA38   8   8   LDA $7F8200,X
00:DA3C   8   8   STA $18           ; Save the first table result.
00:DA3E   8   8   LDA $7F8300,X
00:DA42   8   8   STA $11           ; Save the initial flags.
00:DA44   8   8   STZ $30           ; Clear local byte +$30.
00:DA46   8   8   REP #$20
00:DA48  16   8   STZ $1A           ; Clear the three word pairs at +$1A, +$1C and +$1E before the actor-specific movement load.
00:DA4A  16   8   STZ $1C
00:DA4C  16   8   STZ $1E
00:DA4E  16   8   SEP #$20          ; Return with a byte accumulator.
00:DA50   8   8   RTL
```

### 08:D865

Overlap early-out with byte A and word indices from $29:99BE.

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY
08:D866   8  16   LDY $20           ; Read the full spotlight descriptor offset.
08:D868   8  16   BNE $08:D86D      ; A nonzero descriptor continues to the player pointer check.
08:D86A   8  16   PLY
08:D86B   8  16   CLC               ; A missing source descriptor returns carry clear.
08:D86C   8  16   RTL
```

### 08:D86D

Player descriptor check.

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X       ; X points to the player slot. Read its receiver word.
08:D870   8  16   BNE $08:D875      ; A nonzero descriptor reaches the shared geometry code.
08:D872   8  16   PLY
08:D873   8  16   CLC               ; A missing player descriptor also rejects detection.
08:D874   8  16   RTL
```

### 08:D89B

Receiver radii are read with X and Y as 16-bit offsets in the inherited data bank.

```asm
; Source    M   X   Instruction       Interpretation
08:D89B   8  16   LDY $0020,X       ; Place the player descriptor offset in Y.
08:D89E   8  16   LDX $20           ; Put the spotlight descriptor $D88F in X.
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD               ; Use D=0 for scratch.
08:D8A5   8  16   LDA $0002,X
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; Add the spotlight half-width 16 to the horizontal player radius.
08:D8AC   8  16   STA $00           ; Save the byte sum and zero its high byte.
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y       ; Repeat for the vertical radius.
08:D8B7   8  16   STA $02           ; Save the vertical sum as a zero-extended word.
08:D8B9   8  16   STZ $03
```

### 00:D859

The narrow presentation test has different margins from the controller retirement test.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D         ; Compute source X relative to camera X.
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Unsigned X plus 32 must be below 320, giving -32 through 287.
00:D868  16   8   BCS $00:D879      ; Horizontal failure clears presentation immediately.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60         ; Compute source Y relative to camera Y.
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Unsigned Y plus 16 must be below 256, giving -16 through 239.
00:D877  16   8   BCC $00:D87E      ; Passing both tests allows the list request.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; A miss clears only the presentation byte. The source is still live.
00:D87D   8   8   RTL
```

### 00:D87E

Choose the presentation list only after the narrow test passes.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E   8   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Mark presentation as $81 before checking list capacity.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Read the selector installed at $29:9987.
00:D888   8   8   BPL $00:D88C      ; Offset eight is nonnegative and bypasses the negative fallback.
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; The word at $00:D897 selects $D904. This table is in code bank zero, distinct from the shape in DB=$06.
```

### 00:D904

Bounded presentation list for priority byte offset eight.

```asm
; Source    M   X   Instruction       Interpretation
00:D904   8   8   LDA $00ED
00:D907   8   8   CMP #$20          ; Up to 32 actor addresses can be stored here.
00:D909   8   8   BCS $00:D918      ; Full list returns without undoing the earlier $81 write.
00:D90B   8   8   ASL A             ; Double the byte count for a word index.
00:D90C   8   8   TAX
00:D90D   8   8   REP #$20
00:D90F  16   8   TDC               ; Read the active slot direct page.
00:D910  16   8   STA $0840,X       ; Append this slot address at $0840 plus twice the count.
00:D913  16   8   SEP #$20
00:D915   8   8   INC $00ED         ; Increase count only after a successful append.
00:D918   8   8   RTL
```

### 00:DB4B

Placement-aware retirement of a source.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10          ; Use X16 for the placement offset.
00:DB4F   8  16   LDX $0C
00:DB51   8  16   BEQ $00:DB5C      ; Without a placement pointer, skip the external status write.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Temporarily use DB=$7E.
00:DB58   8  16   STZ $0000,X       ; Clear the one-byte placement status.
00:DB5B   8  16   PLB               ; Restore the data bank.
00:DB5C   8  16   REP #$20
00:DB5E  16  16   STZ $00           ; Clear the active and phase bytes together.
00:DB60  16  16   STZ $02           ; Clear the two secondary state bytes.
00:DB62  16  16   STZ $0E           ; Clear +$0E and +$0F. No write reaches the shared alarm.
00:DB64  16  16   SEP #$20          ; Narrow A only. The caller receives X16.
00:DB66   8  16   RTL
```

### 03:A6E3

Suspended ID $37 samples the global alarm in its own slot.

```asm
; Source    M   X   Instruction       Interpretation
03:A6E3   8   8   LDA $1F57
03:A6E6   8   8   BEQ $03:A6EA      ; A zero byte leaves the release substate unchanged.
03:A6E8   8   8   INC $03           ; A nonzero byte increments the local substate for the next dispatch.
03:A6EA   8   8   RTS
```

### 03:A742

The firing receiver samples the same alarm before the separate reload decision.

```asm
; Source    M   X   Instruction       Interpretation
03:A742   8   8   LDA $1F57
03:A745   8   8   BEQ $03:A750      ; Zero leaves the cadence tier unchanged.
03:A747   8   8   LDA $34
03:A749   8   8   CMP #$03
03:A74B   8   8   BEQ $03:A750      ; Stop advancing the ordinary tier at three.
03:A74D   8   8   INC A
03:A74E   8   8   STA $34           ; Increase the tier on this alarm update.
03:A750   8   8   LDA $03
03:A752   8   8   BNE $03:A760      ; An active timer takes the existing countdown path, without changing the latched duration.
03:A754   8   8   LDX $34
03:A756   8   8   LDA $D040,X       ; For a new reload, DB=$06 supplies 60, 50, 40 or 30 updates at offsets zero through three.
03:A759   8   8   STA $35           ; Latch the duration into this receiver, not the spotlight.
03:A75B   8   8   LDA #$02
03:A75D   8   8   STA $03           ; Select countdown substate two and return.
03:A75F   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X2-BleckerSpotlight.md`
- `docs/enemies/native/review/X2-Blecker.md`
- `XSharp.Enemies.X2/Enemies/Functional/BleckerSpotlight.cs`
- `XSharp.Enemies.X2/Enemies/Functional/Blecker.cs`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp.Tests/X2BleckerSpotlightTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel`

## Open questions

- BleckerSpotlight.Create accepts 0 through 9 and $80. For $80 it assigns a default zero velocity, which the automatic-placement test expects. Native byte indexing still loads $2624 and $0004 into the velocity words and period eight from DB:$D913 on entry. The signed-selector branch then bypasses motion, so this stored-state difference alone predicts no displacement. No unplaced selector is assumed valid.
- BleckerSpotlight.OnThink checks player X before every scan. The ROM checks that exit after the scan and any alarm increment, but before a recovery increment. With the automatic selector and X=$1BC0 on entry, the native scan can raise the byte and retire in the same invocation. The adapter returns before raising it. Its AlarmRaised also excludes removed sources, while the native retirement routine does not clear $1F57. The existing automatic test explicitly expects an inactive alarm after removal. A complete stage trace would be needed to establish the lifetime of the retained byte or a later external reset.
- Static inspection only. The stage stream and emitted entities were checked, not executed. Ascending native slots establish conditional read-after-write ordering, not the exact live slot assignment, host iteration order, pose-dependent player hitbox or scheduling during locks. The logical adapter disables visibility. The two nested camera tests and the bounded presentation list are CPU-side evidence only. No graphics, audio output or gameplay were tested.
