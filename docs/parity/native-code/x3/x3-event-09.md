# X3 — Buffalo BG3 transfer and re-entry timing

Static X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The 15-stream inventory has two type 2 ID $09 markers, both in Blizzard Buffalo stage 02. The package event digest matches the inventory. Records 49 and 71 at (3200,1408) and (3968,1472) have parameter, match and flags zero. Duplicate detection precedes initialization. One slot samples Triad Thunder once and then owns two transfer requests, a 64-visit rise, a 30-visit hold and sustain. Stage 02 descriptors request one 512-byte chunk and four 1024-byte chunks respectively. Selector three is reached without a third request. The first outside sustain sample updates scroll, then a 30-visit exit hold and 64-visit descent run without scroll updates. Re-entry spends 60 visits only inside activation. Leaving presence during waiting schedules cleanup on the next outer dispatch.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| 16-byte event direct page, $1D18 through $1E08 at stride $10 | +$00 | 1 | A nonzero byte admits a regular dispatch. The duplicate scan tests the adjacent state and this byte as a word. | `80:DB65`, `04:D3F0`, `02:D92A` |
| 16-byte event direct page, $1D18 through $1E08 at stride $10 | +$01 | 1 | Outer byte displacement $00, $02 or $04 for initialize, update or teardown. | `03:C5A5`, `03:C5B9`, `03:C640` |
| 16-byte event direct page, $1D18 through $1E08 at stride $10 | +$02 | 1 | Nested displacement from $00 to $10 in steps of two. Two consecutive entries use one polling routine. | `03:C5BB`, `03:C61F`, `03:C687`, `03:C689`, `03:C737` |
| 16-byte event direct page, $1D18 through $1E08 at stride $10 | +$03 | 1 | Byte timer reused for activation credit, upward count, two 30-visit holds, descending count and 60 eligible re-entry visits. | `03:C5DB`, `03:C64A`, `03:C69D`, `03:C6D6`, `03:C6F4`, `03:C720`, `03:C73B` |
| 16-byte event direct page, $1D18 through $1E08 at stride $10 | +$0A | 1 | Selector $09 for both placements. Other active slots are compared by this byte alone. | `80:DB69`, `04:D3FA` |
| 16-byte event direct page, $1D18 through $1E08 at stride $10 | +$0B | 1 | Source parameter $00 in both records. Replaced on initialization. Zero follows the camera, one fixes BG3 at (0,256). | `03:C5C2`, `03:C5C9`, `03:C743` |
| 16-byte event direct page, $1D18 through $1E08 at stride $10 | +$0C | 2 | Optional little-endian WRAM marker offset in bank $7E. Rearm only when nonzero. | `02:D91B`, `02:D924` |
| Shared absolute memory | $1FC0 | 1 | Bit 6 is sampled once for scroll behavior. The exit and re-entry loop retains the sample. | `03:C5C4` |
| Shared absolute memory | $1E5D | 2 | Integer camera X, used both for unsigned region tests and wrapped scroll arithmetic. | `03:C74A`, `03:C76E`, `03:C77B` |
| Shared absolute memory | $1E60 | 2 | Integer camera Y, used both for fixed-offset scroll and unsigned region tests. | `03:C754`, `03:C780`, `03:C78D` |
| ROM under DB=$06 | $E013 | 24 | Three records of four unsigned little-endian words in maximum X, minimum X, maximum Y, minimum Y order. Both bounds are strict. Integer ranges are activation X [2817,7936), Y [1282,2048), sustain X [2801,7952), Y [1266,2064), presence X [2497,8000), Y [962,2112). | `03:C772`, `03:C777`, `03:C784`, `03:C789` |
| Shared absolute memory | $00BD | 4 | BG3 X and Y words, two bytes each. Camera-follow mode computes X minus 3072 modulo 65536 and copies Y. | `03:C5E2`, `03:C5E5`, `03:C751`, `03:C75B`, `03:C760`, `03:C766` |
| Shared absolute memory | $00C1 | 2 | Main and secondary layer mask bytes. The active hold uses $14 and $13. Exit uses $13 and zero. | `03:C5BF`, `03:C6C6`, `03:C6CB`, `03:C715`, `03:C718` |
| Shared absolute memory | $00C9 | 2 | CGWSEL and CGADSUB shadows. Activation also writes $2130 and $2131 immediately. | `03:C654`, `03:C657`, `03:C65C`, `03:C65F`, `03:C6BC`, `03:C6C1`, `03:C73D` |
| Shared absolute memory | $00CB | 3 | Three fixed-color component bytes. Both ramps write equal values from zero through seven. Cleanup writes only the first. | `03:C6AC`, `03:C6AF`, `03:C6B2`, `03:C72B`, `03:C72E`, `03:C731`, `03:C618` |
| Shared absolute memory | $00CE | 1 | Display control byte set to $0A during initialization and cleanup. | `03:C5CD`, `03:C60D` |
| Shared absolute memory | $0300 | 8 | Four consecutive word stores repeated at initialization and activation. | `03:C5E8`, `03:C5FA`, `03:C79B`, `03:C7AD` |
| Shared absolute memory | $0040 | 1 | Nonzero defers the first transfer request, even after activation. | `03:C668` |
| Shared absolute memory | $1F19 | 1 | Transfer selector set to one, incremented after each wait. Absent external changes the routine requests one and two only. | `03:C66F`, `03:C68B`, `03:C68E` |
| Shared absolute memory | $1F5D | 1 | Bit 2 marks a pending transfer. The first request and the conditional second request both set it. | `03:C680`, `00:B5B1` |
| Shared absolute memory | $1F60 | 1 | Written with $3A following request one and cleared by outer cleanup. The duplicate exit bypasses both writes. | `03:C678`, `03:C600` |
| Shared absolute memory | $0050 | 4 | Transfer task header word and continuation word. Registration stores $0101 and $B5CC with D zero and X=$20. | `00:B5C1`, `00:81A6`, `00:81AB` |
| Shared absolute memory | $1F38 | 1 | A value at least $40 defers preparation of the next transfer chunk. | `00:B5F7`, `00:B5FD` |
| ROM under DB=$06 | $A085 + 2 * stage | 2 | Stage two resolves the relative word $002A. Add twice the selector for a second relative word under the same base. | `00:B5E3`, `00:B5E7`, `00:B5EA` |
| ROM under DB=$06 | $A085 + descriptor offset | 9 | Length in bytes, destination in words, low source address, bank byte and trailing word. A zero length ends the list. | `00:B5EE`, `00:B62E`, `00:B634`, `00:B647`, `00:B65E`, `00:B669` |
| Worker direct page zero | $58 | 4 | Remaining transfer byte count at $58 and source byte displacement at $5A. | `00:B5F3`, `00:B5F5`, `00:B628`, `00:B643` |
| Shared absolute memory | $0500 + queue displacement | 8 | Header byte, destination word, length word, source word and source bank byte. The low displacement byte advances by eight. | `00:B60C`, `00:B623`, `00:B631`, `00:B63A`, `00:B64A`, `00:B651` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6E1` | `3D F7` | `80` | `80:F73D` | `80:DB6D` | Directory word for selector $09. The index is a byte offset, not an event count. |
| `80:F73E` | `A5 C5 03` | encoded | `03:C5A5` | `80:F73D` | The three-byte JSL operand gives the handler bank and address. |
| `03:C5AA` | `B0 C5` | `03` | `03:C5B0` | `03:C5A7` | Outer byte displacement $00. Initialize unless an equal ID is already running. |
| `03:C5AC` | `1F C6` | `03` | `03:C61F` | `03:C5A7` | Outer byte displacement $02. Run exactly one nested phase. |
| `03:C5AE` | `00 C6` | `03` | `03:C600` | `03:C5A7` | Outer byte displacement $04. Restore display state and rearm the placement. |
| `03:C625` | `37 C6` | `03` | `03:C637` | `03:C621` | Nested byte displacement $00. Presence, activation and conditional countdown. |
| `03:C627` | `68 C6` | `03` | `03:C668` | `03:C621` | Nested byte displacement $02. Wait for the first request gate. |
| `03:C629` | `80 C6` | `03` | `03:C680` | `03:C621` | Nested byte displacement $04. Wait for selector one and request selector two. |
| `03:C62B` | `80 C6` | `03` | `03:C680` | `03:C621` | Nested byte displacement $06. Wait for selector two and leave selector three unrequested. |
| `03:C62D` | `9A C6` | `03` | `03:C69A` | `03:C621` | Nested byte displacement $08. Rise. |
| `03:C62F` | `D3 C6` | `03` | `03:C6D3` | `03:C621` | Nested byte displacement $0A. Initial hold. |
| `03:C631` | `E1 C6` | `03` | `03:C6E1` | `03:C621` | Nested byte displacement $0C. Sustain. |
| `03:C633` | `F4 C6` | `03` | `03:C6F4` | `03:C621` | Nested byte displacement $0E. Exit hold. |
| `03:C635` | `20 C7` | `03` | `03:C720` | `03:C621` | Nested byte displacement $10. Descend and reset. |
| `03:C5B1` | `E8 D3 04` | encoded | `04:D3E8` | `03:C5B0` | Exclude duplicate controller IDs. |
| `03:C61C` | `17 D9 02` | encoded | `02:D917` | `03:C61B` | Rearm and retire through the long tail jump. |
| `03:C63A` | `6C C7` | `03` | `03:C76C` | `03:C639` | Presence rectangle. |
| `03:C646` | `6C C7` | `03` | `03:C76C` | `03:C645` | Activation rectangle. |
| `03:C6E7` | `6C C7` | `03` | `03:C76C` | `03:C6E6` | Sustain rectangle. |
| `03:C663` | `99 C7` | `03` | `03:C799` | `03:C662` | Refresh four color words. |
| `03:C673` | `A5 B5 00` | encoded | `00:B5A5` | `03:C672` | Request the first transfer. |
| `03:C696` | `A5 B5 00` | encoded | `00:B5A5` | `03:C695` | Request the next transfer below selector three. |
| `03:C69B` | `41 C7` | `03` | `03:C741` | `03:C69A` | Rise scroll sample. |
| `03:C6D4` | `41 C7` | `03` | `03:C741` | `03:C6D3` | Hold scroll sample. |
| `03:C6E2` | `41 C7` | `03` | `03:C741` | `03:C6E1` | Sustain scroll sample. |
| `00:B5A6` | `A9 B5` | `00` | `00:B5A9` | `00:B5A5` | Local request setup. |
| `00:B5C5` | `A3 81` | `00` | `00:81A3` | `00:B5C4` | Register the continuation. |
| `00:B5BD` | `CC B5` | `00` | `00:B5CC` | `00:B5BC` | Immediate callback word passed through A to $81A3 and written to $0052. |
| `00:B66E` | `EE B5` | `00` | `00:B5EE` | `00:B66D` | Continue from the descriptor length read without resetting the stage index. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB63

Regular type 2 dispatch, shown using the same ROM mirror as the directory.

```asm
; Source    M   X   Instruction       Interpretation
80:DB63  16   8   SEP #$30          ; Use byte registers for the slot test and selector.
80:DB65   8   8   LDA $00
80:DB67   8   8   BEQ $80:DB70      ; An inactive slot bypasses the call.
80:DB69   8   8   LDA $0A           ; Read the event ID from the current 16-byte record.
80:DB6B   8   8   ASL A             ; Double it for a program-bank word displacement.
80:DB6C   8   8   TAX
80:DB6D   8   8   JSR ($F6CF,X)     ; ID $09 uses offset $12 into the directory. The $00 and $80 ROM mappings show the same bytes.
```

### 80:F73D

Directory veneer for both Buffalo markers.

```asm
; Source    M   X   Instruction       Interpretation
80:F73D   8   8   JSL $03C5A5       ; Enter bank $03 with D still pointing at the event record.
80:F741   8   8   RTS               ; Return to the slot loop after the long return.
```

### 03:C5A5

Outer state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:C5A5   8   8   LDX $01           ; Read the outer state as an even displacement.
03:C5A7   8   8   JMP ($C5AA,X)     ; Three bank-local words follow. There is no local range check.
```

### 03:C5B0

Reject duplicate effects before changing the initial display state.

```asm
; Source    M   X   Instruction       Interpretation
03:C5B0   8   8   JSL $04D3E8       ; Scan the type 2 pool for other occupied records with this ID.
03:C5B4   8   8   TYA               ; The scan returns byte registers. Y is twice the number of other matches.
03:C5B5   8   8   BNE $03:C61B      ; A duplicate jumps directly to rearm and release, skipping the display reset.
03:C5B7   8   8   LDA #$02
03:C5B9   8   8   STA $01           ; Use the nested state machine on subsequent passes.
03:C5BB   8   8   STZ $02           ; Start in the presence and activation test.
03:C5BD   8   8   LDA #$17
03:C5BF   8   8   STA $00C1         ; Write the initial layer mask.
03:C5C2   8   8   STZ $0B           ; Replace the incoming parameter with the camera-follow choice.
03:C5C4   8   8   BIT $1FC0         ; Test bit 6 of the Triad Thunder state once.
03:C5C7   8   8   BVS $03:C5CB      ; With the bit set, keep +$0B at zero for camera-relative motion.
03:C5C9   8   8   INC $0B           ; Otherwise latch one for fixed scroll.
03:C5CB   8   8   LDA #$0A
03:C5CD   8   8   STA $00CE         ; Set the shared display byte to $0A.
03:C5D0   8   8   STZ $00CB         ; Clear red.
03:C5D3   8   8   STZ $00CC         ; Clear green.
03:C5D6   8   8   STZ $00CD         ; Clear blue.
03:C5D9   8   8   LDA #$01
03:C5DB   8   8   STA $03           ; Require one qualifying visit for the first activation.
03:C5DD   8   8   REP #$20          ; Use word stores for the scroll pair and four shared color words.
03:C5DF  16   8   LDA #$0100
03:C5E2  16   8   STA $00BF         ; Start BG3 Y at 256 even in camera-follow mode.
03:C5E5  16   8   STZ $00BD         ; Start BG3 X at zero.
03:C5E8  16   8   STZ $0300         ; Clear the first color word.
03:C5EB  16   8   LDA #$39CE
03:C5EE  16   8   STA $0302         ; Set the second word.
03:C5F1  16   8   LDA #$318C
03:C5F4  16   8   STA $0304         ; Set the third word.
03:C5F7  16   8   LDA #$294A
03:C5FA  16   8   STA $0306         ; Set the fourth word. Activation reasserts this group.
03:C5FD  16   8   SEP #$20          ; Return with byte A.
03:C5FF   8   8   RTL
```

### 03:C600

Outer state $04 restores the shared display fields before releasing the slot.

```asm
; Source    M   X   Instruction       Interpretation
03:C600   8   8   STZ $1F60         ; Clear the latch written on the first transfer request.
03:C603   8   8   LDA #$13
03:C605   8   8   STA $00C1         ; Restore the main mask to $13.
03:C608   8   8   STZ $00C2         ; Clear the secondary mask.
03:C60B   8   8   LDA #$0A
03:C60D   8   8   STA $00CE         ; Set $CE to $0A.
03:C610   8   8   STZ $00C9         ; Clear the first color-math shadow.
03:C613   8   8   STZ $00CA         ; Clear the second shadow.
03:C616   8   8   LDA #$E0
03:C618   8   8   STA $00CB         ; Write $E0 to $CB only. This path does not reset the scroll pair.
03:C61B   8   8   JML $02D917       ; Tail jump to the rearming release routine. Duplicate rejection enters at this instruction alone.
```

### 03:C61F

Nine nested substate entries share one long return.

```asm
; Source    M   X   Instruction       Interpretation
03:C61F   8   8   LDX $02           ; Use +$02 as a byte offset without scaling.
03:C621   8   8   JSR ($C625,X)     ; Call one of nine word pointers. Offsets $04 and $06 alias the transfer polling routine.
03:C624   8   8   RTL               ; Return to the veneer after one nested update.
```

### 03:C637

The outer presence rectangle controls slot lifetime only in the waiting phase.

```asm
; Source    M   X   Instruction       Interpretation
03:C637   8   8   LDX #$10          ; Choose the third rectangle, offset 16.
03:C639   8   8   JSR $C76C         ; Test presence using camera coordinates.
03:C63C   8   8   BCC $03:C643      ; Inside, proceed to the smaller activation rectangle.
03:C63E   8   8   LDA #$04
03:C640   8   8   STA $01           ; Outside, schedule outer cleanup for the next dispatch.
03:C642   8   8   RTS
```

### 03:C643

Count only updates inside the activation rectangle.

```asm
; Source    M   X   Instruction       Interpretation
03:C643   8   8   LDX #$00          ; Choose rectangle zero.
03:C645   8   8   JSR $C76C         ; Use the same strict comparison helper.
03:C648   8   8   BCS $03:C667      ; Outside activation, preserve the outstanding countdown.
03:C64A   8   8   DEC $03           ; Consume one eligible visit.
03:C64C   8   8   BNE $03:C667      ; A nonzero remainder stays in waiting.
03:C64E   8   8   LDA #$02
03:C650   8   8   STA $02           ; Select first transfer preparation for the next pass.
03:C652   8   8   LDA #$00
03:C654   8   8   STA $00C9         ; Set the first color-math shadow to zero.
03:C657   8   8   STA $2130         ; Update CGWSEL immediately as well.
03:C65A   8   8   LDA #$BF
03:C65C   8   8   STA $00CA         ; Set the second shadow to $BF.
03:C65F   8   8   STA $2131         ; Update CGADSUB directly.
03:C662   8   8   JSR $C799         ; Reassert the same four shared words used at initialization.
03:C665   8   8   STZ $03           ; Start the rise counter at zero.
03:C667   8   8   RTS
```

### 03:C668

Request transfer selector one when the global gate is clear.

```asm
; Source    M   X   Instruction       Interpretation
03:C668   8   8   LDA $0040
03:C66B   8   8   BNE $03:C67F      ; A nonzero $0040 stalls this first request.
03:C66D   8   8   LDA #$01
03:C66F   8   8   STA $1F19         ; Write selector one.
03:C672   8   8   JSL $00B5A5       ; The request service sets $1F5D bit 2.
03:C676   8   8   LDA #$3A
03:C678   8   8   STA $1F60         ; Record $3A in the shared latch.
03:C67B   8   8   LDA #$04
03:C67D   8   8   STA $02           ; Advance to the first transfer wait.
03:C67F   8   8   RTS
```

### 03:C680

Two waits share one selector increment and threshold test.

```asm
; Source    M   X   Instruction       Interpretation
03:C680   8   8   LDA $1F5D
03:C683   8   8   BIT #$04          ; Check only transfer bit 2.
03:C685   8   8   BNE $03:C699      ; While busy, neither offset nor selector changes.
03:C687   8   8   INC $02           ; Advance +$02 by one.
03:C689   8   8   INC $02           ; The second increment completes the two-byte step.
03:C68B   8   8   INC $1F19         ; Increment the global selector after each clear observation.
03:C68E   8   8   LDA $1F19
03:C691   8   8   CMP #$03
03:C693   8   8   BCS $03:C699      ; At three or above return without requesting another transfer. Normally this leaves +$02 at $08.
03:C695   8   8   JSL $00B5A5       ; On the first completion the new selector is two. Reissue the request.
03:C699   8   8   RTS
```

### 03:C69A

The rise phase updates scroll and computes the channel value from the incremented timer.

```asm
; Source    M   X   Instruction       Interpretation
03:C69A   8   8   JSR $C741         ; Refresh BG3 before any counter test.
03:C69D   8   8   INC $03           ; Advance +$03 before sampling it.
03:C69F   8   8   LDA $03
03:C6A1   8   8   LSR A             ; Three shifts produce floor(counter / 8).
03:C6A2   8   8   LSR A
03:C6A3   8   8   LSR A
03:C6A4   8   8   AND #$1F
03:C6A6   8   8   CMP #$08
03:C6A8   8   8   BCS $03:C6B6      ; On visit 64 the quotient reaches eight. Skip all three channel writes.
03:C6AA   8   8   AND #$07
03:C6AC   8   8   STA $00CB         ; Write red. Zero lasts visits 1 through 7.
03:C6AF   8   8   STA $00CC         ; Green follows the same value.
03:C6B2   8   8   STA $00CD         ; Blue matches. Seven lasts visits 56 through 63.
03:C6B5   8   8   RTS
```

### 03:C6B6

Enter the hold without a further fixed-color sample.

```asm
; Source    M   X   Instruction       Interpretation
03:C6B6   8   8   LDA #$0A
03:C6B8   8   8   STA $02           ; Select offset $0A.
03:C6BA   8   8   LDA #$02
03:C6BC   8   8   STA $00C9         ; Set the first color shadow to two.
03:C6BF   8   8   LDA #$7F
03:C6C1   8   8   STA $00CA         ; Set the second to $7F.
03:C6C4   8   8   LDA #$14
03:C6C6   8   8   STA $00C1         ; Select the main mask $14.
03:C6C9   8   8   LDA #$13
03:C6CB   8   8   STA $00C2         ; Select the secondary mask $13.
03:C6CE   8   8   LDA #$1E
03:C6D0   8   8   STA $03           ; Start a 30-visit hold.
03:C6D2   8   8   RTS
```

### 03:C6D3

Hold before testing sustain.

```asm
; Source    M   X   Instruction       Interpretation
03:C6D3   8   8   JSR $C741         ; Keep scroll current even on the last hold tick.
03:C6D6   8   8   DEC $03           ; Count down one visit.
03:C6D8   8   8   BEQ $03:C6DC      ; Zero selects steady state.
03:C6DA   8   8   BRA $03:C6E0      ; Otherwise leave the offset alone and return.
```

### 03:C6DC

Finish the hold.

```asm
; Source    M   X   Instruction       Interpretation
03:C6DC   8   8   LDA #$0C
03:C6DE   8   8   STA $02           ; Set offset $0C. The first sustain test belongs to the next visit.
03:C6E0   8   8   RTS
```

### 03:C6E1

Steady state samples scroll before checking the sustain rectangle.

```asm
; Source    M   X   Instruction       Interpretation
03:C6E1   8   8   JSR $C741         ; The first outside visit still refreshes scroll.
03:C6E4   8   8   LDX #$08          ; Select the second eight-byte rectangle.
03:C6E6   8   8   JSR $C76C         ; Check sustain.
03:C6E9   8   8   BCC $03:C6F3      ; Remain in this phase while inside.
03:C6EB   8   8   LDA #$0E
03:C6ED   8   8   STA $02           ; Outside, select the exit hold.
03:C6EF   8   8   LDA #$1E
03:C6F1   8   8   STA $03           ; Set a new countdown of 30.
03:C6F3   8   8   RTS
```

### 03:C6F4

Exit hold no longer calls the scroll or rectangle routines.

```asm
; Source    M   X   Instruction       Interpretation
03:C6F4   8   8   DEC $03           ; Decrement even if the camera has returned.
03:C6F6   8   8   BEQ $03:C6FA      ; Zero starts the exit transition setup.
03:C6F8   8   8   BRA $03:C71F      ; Earlier visits simply return.
```

### 03:C6FA

Prepare the downward channel ramp.

```asm
; Source    M   X   Instruction       Interpretation
03:C6FA   8   8   LDA #$10
03:C6FC   8   8   STA $02           ; Use substate $10 next.
03:C6FE   8   8   LDA #$07
03:C700   8   8   STA $00CB         ; Set red to seven.
03:C703   8   8   STA $00CC         ; Set green to seven.
03:C706   8   8   STA $00CD         ; Set blue to seven.
03:C709   8   8   LDA #$00
03:C70B   8   8   STA $00C9         ; Clear the first color-math shadow.
03:C70E   8   8   LDA #$83
03:C710   8   8   STA $00CA         ; Set the second to $83.
03:C713   8   8   LDA #$13
03:C715   8   8   STA $00C1         ; Restore the main mask to $13.
03:C718   8   8   STZ $00C2         ; Disable the secondary mask.
03:C71B   8   8   LDA #$3F
03:C71D   8   8   STA $03           ; Set the descent counter to 63.
03:C71F   8   8   RTS
```

### 03:C720

The descending ramp samples 62 down through zero, followed by a separate underflow visit.

```asm
; Source    M   X   Instruction       Interpretation
03:C720   8   8   DEC $03           ; Predecrement the byte.
03:C722   8   8   BMI $03:C735      ; The $00 to $FF transition ends descent before another color write.
03:C724   8   8   LDA $03
03:C726   8   8   LSR A             ; Shift right three bits.
03:C727   8   8   LSR A
03:C728   8   8   LSR A
03:C729   8   8   AND #$07
03:C72B   8   8   STA $00CB         ; Copy the quotient to red.
03:C72E   8   8   STA $00CC         ; Copy it to green.
03:C731   8   8   STA $00CD         ; Copy it to blue. Zero is written for counters seven through zero.
03:C734   8   8   RTS
```

### 03:C735

Reset the inner machine while retaining the slot and the weapon sample.

```asm
; Source    M   X   Instruction       Interpretation
03:C735   8   8   LDA #$00
03:C737   8   8   STA $02           ; Return to waiting without reinitializing the outer state.
03:C739   8   8   LDA #$3C
03:C73B   8   8   STA $03           ; Require 60 eligible activation visits. Time outside activation does not consume them.
03:C73D   8   8   STZ $00CA         ; Clear only the second color-math shadow here.
03:C740   8   8   RTS
```

### 03:C741

Camera-follow mode wraps both BG3 scroll words.

```asm
; Source    M   X   Instruction       Interpretation
03:C741   8   8   REP #$20
03:C743  16   8   LDA $0B
03:C745  16   8   AND #$00FF        ; Use only the low byte of the local word at +$0B. The adjacent marker pointer does not participate.
03:C748  16   8   BNE $03:C760      ; A nonzero latch selects fixed scroll.
03:C74A  16   8   LDA $1E5D
03:C74D  16   8   CLC
03:C74E  16   8   ADC #$F400        ; Add -3072 modulo 65536.
03:C751  16   8   STA $00BD         ; Write camera X minus 3072.
03:C754  16   8   LDA $1E60
03:C757  16   8   CLC
03:C758  16   8   ADC #$0000        ; The Y offset is zero.
03:C75B  16   8   STA $00BF         ; Write camera Y.
03:C75E  16   8   BRA $03:C769      ; Join the common byte-mode return.
```

### 03:C760

Fixed mode reasserts (0,256) on every scroll call.

```asm
; Source    M   X   Instruction       Interpretation
03:C760  16   8   STZ $00BD         ; Set X to zero.
03:C763  16   8   LDA #$0100
03:C766  16   8   STA $00BF         ; Write 256 to Y.
03:C769  16   8   SEP #$20          ; Restore byte A for either path.
03:C76B   8   8   RTS
```

### 03:C76C

Strict unsigned rectangle comparison. X is a byte offset into DB:$E013.

```asm
; Source    M   X   Instruction       Interpretation
03:C76C   8   8   REP #$20          ; Widen A, leaving the index byte-sized.
03:C76E  16   8   LDA $1E5D
03:C771  16   8   SEC
03:C772  16   8   SBC $E013,X       ; Subtract the exclusive upper X bound from camera X.
03:C775  16   8   BCS $03:C795      ; Reject camera X at or above the maximum.
03:C777  16   8   LDA $E015,X
03:C77A  16   8   SEC
03:C77B  16   8   SBC $1E5D         ; Subtract camera X from the lower X bound.
03:C77E  16   8   BCS $03:C795      ; Reject equality at the lower side too.
03:C780  16   8   LDA $1E60
03:C783  16   8   SEC
03:C784  16   8   SBC $E017,X       ; Check camera Y against the exclusive upper bound.
03:C787  16   8   BCS $03:C795      ; Reject camera Y at or above the maximum.
03:C789  16   8   LDA $E019,X
03:C78C  16   8   SEC
03:C78D  16   8   SBC $1E60         ; Subtract camera Y from the lower Y bound.
03:C790  16   8   BCS $03:C795      ; Reject when the minimum is greater than or equal to Y.
03:C792  16   8   SEP #$20          ; Restore byte A. Carry remains clear for inside.
03:C794   8   8   RTS
```

### 03:C795

Outside return.

```asm
; Source    M   X   Instruction       Interpretation
03:C795  16   8   SEP #$20          ; SEP changes M without clearing the rejection carry.
03:C797   8   8   RTS
```

### 03:C799

Reapply the four initialized words on every successful activation.

```asm
; Source    M   X   Instruction       Interpretation
03:C799   8   8   REP #$20
03:C79B  16   8   STZ $0300         ; Clear the first word.
03:C79E  16   8   LDA #$39CE
03:C7A1  16   8   STA $0302         ; Update the second word.
03:C7A4  16   8   LDA #$318C
03:C7A7  16   8   STA $0304         ; Update the third word.
03:C7AA  16   8   LDA #$294A
03:C7AD  16   8   STA $0306         ; Update the fourth word.
03:C7B0  16   8   SEP #$20          ; Restore byte A.
03:C7B2   8   8   RTS
```

### 04:D3E8

Duplicate scan counts other matching records in units of two bytes.

```asm
; Source    M   X   Instruction       Interpretation
04:D3E8   8   8   REP #$30          ; Use 16-bit indexes and accumulator.
04:D3EA  16  16   LDY #$0000        ; Start output byte displacement at zero.
04:D3ED  16  16   LDX #$1D18        ; Scan from $1D18.
04:D3F0  16  16   LDA $0000,X
04:D3F3  16  16   BEQ $04:D40F      ; A zero occupancy word skips this record.
04:D3F5  16  16   SEP #$20          ; Compare the ID as a byte.
04:D3F7   8  16   LDA $000A,X
04:D3FA   8  16   CMP $0A           ; Match the current controller's event ID, independent of the parameter.
04:D3FC   8  16   REP #$20
04:D3FE  16  16   BNE $04:D40F      ; Skip unrelated occupied records.
04:D400  16  16   TXA
04:D401  16  16   STA $0000,Y       ; Write the matching address to absolute scratch at Y before excluding self.
04:D404  16  16   TDC
04:D405  16  16   STA $002C         ; Save the caller's direct-page base.
04:D408  16  16   CPX $002C
04:D40B  16  16   BEQ $04:D40F      ; Do not count the caller. A later match can overwrite its tentative scratch entry.
04:D40D  16  16   INY               ; Advance the other-match output by one byte.
04:D40E  16  16   INY               ; Complete the two-byte step.
04:D40F  16  16   TXA
04:D410  16  16   CLC
04:D411  16  16   ADC #$0010        ; Advance by a 16-byte slot.
04:D414  16  16   TAX
04:D415  16  16   CMP #$1E18        ; Exclusive limit $1E18 gives sixteen records.
04:D418  16  16   BCC $04:D3F0      ; Continue while in range.
04:D41A  16  16   SEP #$30          ; Return with A, X and Y in byte mode.
04:D41C   8   8   RTL
```

### 02:D917

Rearm a nonzero source pointer before releasing the controller.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10          ; Use 16-bit index registers for the pointer.
02:D91B   8  16   LDX $0C           ; Load the marker offset from the current slot.
02:D91D   8  16   BEQ $02:D928      ; A zero pointer skips marker access.
02:D91F   8  16   PHB               ; Save the caller's data bank.
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Select WRAM bank $7E.
02:D924   8  16   STZ $0000,X       ; Clear the source marker byte.
02:D927   8  16   PLB               ; Restore DB.
02:D928   8  16   REP #$20
02:D92A  16  16   STZ $00           ; Clear occupancy and outer state together.
02:D92C  16  16   STZ $02           ; Clear the nested state and timer.
02:D92E  16  16   STZ $0E           ; Clear the trailing word. Other fields need not be zero.
02:D930  16  16   SEP #$20          ; Return with byte A and word indexes. The dispatch loop reselects byte indexes at the next slot.
02:D932   8  16   RTL
```

### 00:B5A5

Long request wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:B5A5   8   8   JSR $B5A9         ; Invoke the local request registration.
00:B5A8   8   8   RTL               ; Return to the controller.
```

### 00:B5A9

Set the transfer flag and install the bank-local continuation.

```asm
; Source    M   X   Instruction       Interpretation
00:B5A9   8   8   PHX
00:B5AA   8   8   PHY
00:B5AB   8   8   PHP               ; Save the current caller widths.
00:B5AC   8   8   PHD               ; Preserve the controller's direct page.
00:B5AD   8   8   SEP #$20
00:B5AF   8   8   LDA #$04
00:B5B1   8   8   TSB $1F5D         ; Set bit 2 of $1F5D before the request can run.
00:B5B4   8   8   REP #$20
00:B5B6  16   8   SEP #$10
00:B5B8  16   8   LDA #$0000
00:B5BB  16   8   TCD               ; Switch to direct page zero for registration.
00:B5BC  16   8   LDA #$B5CC        ; Prepare the continuation address in bank $00.
00:B5BF  16   8   LDX #$20          ; Use offset $20.
00:B5C1  16   8   STX $0050         ; Write the byte offset to $0050.
00:B5C4  16   8   JSR $81A3         ; The registration helper stores the word at $32 + X.
00:B5C7  16   8   PLD               ; Restore the event direct page.
00:B5C8  16   8   PLP               ; Restore the saved processor status.
```

### 00:B5C9

Return from registration to the long wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:B5C9   8   8   PLY               ; Restore the byte Y saved for these two event callers.
00:B5CA   8   8   PLX               ; Restore the byte X.
00:B5CB   8   8   RTS
```

### 00:81A3

Store the callback address and header with a zero direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:81A3  16   8   PHP               ; Preserve the caller status.
00:81A4  16   8   REP #$20
00:81A6  16   8   STA $32,X         ; Write $B5CC at $0052 for X=$20.
00:81A8  16   8   LDA #$0101
00:81AB  16   8   STA $30,X         ; Activate the record with $0101 at $0050.
00:81AD  16   8   PLP               ; Restore the request caller's word A and byte indexes.
```

### 00:81AE

Return after PLP.

```asm
; Source    M   X   Instruction       Interpretation
00:81AE  16   8   RTS               ; Return to the request registration in bank $00.
```

### 00:B5CC

Transfer worker resolves stage and selector offsets against DB:$A085. REP selects word registers irrespective of incoming widths.

```asm
; Source    M   X   Instruction       Interpretation
00:B5CC   8   8   REP #$30
00:B5CE  16  16   LDA #$0000
00:B5D1  16  16   TCD               ; Use direct page zero.
00:B5D2  16  16   LDA $1F19
00:B5D5  16  16   AND #$00FF        ; Take the low selector byte and double it.
00:B5D8  16  16   ASL A
00:B5D9  16  16   STA $00           ; Save its word-table displacement.
00:B5DB  16  16   LDA $1FAE
00:B5DE  16  16   AND #$00FF        ; Keep the stage number and double it for a word index.
00:B5E1  16  16   ASL A
00:B5E2  16  16   TAX
00:B5E3  16  16   LDA $A085,X       ; With DB=$06, stage two reads relative offset $002A at $06:A089.
00:B5E6  16  16   CLC
00:B5E7  16  16   ADC $00           ; Add twice the selector.
00:B5E9  16  16   TAX
00:B5EA  16  16   LDA $A085,X       ; Selectors one and two read relative offsets $005C and $0067 at $06:A0B1 and $06:A0B3.
00:B5ED  16  16   TAX
00:B5EE  16  16   LDA $A085,X       ; Read the current descriptor length via the same base. The first lengths are $0200 and $1000.
00:B5F1  16  16   BEQ $00:B670      ; A zero length ends the list and clears the pending flag.
00:B5F3  16  16   STA $58           ; Set remaining bytes.
00:B5F5  16  16   STZ $5A           ; Zero the per-descriptor source displacement.
00:B5F7  16  16   LDA $1F38
00:B5FA  16  16   AND #$00FF
00:B5FD  16  16   CMP #$0040
00:B600  16  16   BCC $00:B607      ; Queue a chunk below the $40 threshold.
00:B602  16  16   JSR $8162         ; Otherwise yield before retrying.
00:B605  16  16   BRA $00:B5F7      ; Resample the threshold field.
```

### 00:B607

Prepare a transfer chunk of at most $400 bytes.

```asm
; Source    M   X   Instruction       Interpretation
00:B607  16  16   LDY $A4           ; Use the current output queue displacement.
00:B609  16  16   LDA #$0080
00:B60C  16  16   STA $0500,Y       ; Set the entry header. The next field starts one byte later.
00:B60F  16  16   LDA $58
00:B611  16  16   SEC
00:B612  16  16   SBC #$0400        ; Subtract 1024 from the remaining length.
00:B615  16  16   STA $00           ; Retain the wrapped remainder.
00:B617  16  16   BCS $00:B620      ; No borrow selects a full chunk.
00:B619  16  16   LDA $58
00:B61B  16  16   STA $0503,Y       ; A short final chunk uses the pre-subtraction length.
00:B61E  16  16   BRA $00:B626      ; Join the common update.
```

### 00:B620

Build the queue record and continue until the list terminator.

```asm
; Source    M   X   Instruction       Interpretation
00:B620  16  16   LDA #$0400
00:B623  16  16   STA $0503,Y       ; Store a full 1024-byte transfer length.
00:B626  16  16   LDA $00
00:B628  16  16   STA $58           ; Record the wrapped remaining count.
00:B62A  16  16   LDA $5A
00:B62C  16  16   LSR A             ; Convert the current byte displacement to words.
00:B62D  16  16   CLC
00:B62E  16  16   ADC $A087,X       ; Add the descriptor destination word.
00:B631  16  16   STA $0501,Y       ; Write the destination at queue offset one.
00:B634  16  16   LDA $A089,X
00:B637  16  16   CLC
00:B638  16  16   ADC $5A           ; Add the byte displacement to the source low word.
00:B63A  16  16   STA $0505,Y       ; Write the low source word at offset five.
00:B63D  16  16   LDA $5A
00:B63F  16  16   CLC
00:B640  16  16   ADC #$0400
00:B643  16  16   STA $5A           ; Advance the source displacement by 1024.
00:B645  16  16   SEP #$20
00:B647   8  16   LDA $A08B,X
00:B64A   8  16   STA $0507,Y       ; Store the descriptor bank byte unchanged at offset seven.
00:B64D   8  16   TYA
00:B64E   8  16   CLC
00:B64F   8  16   ADC #$08
00:B651   8  16   STA $A4           ; Advance the low queue displacement byte by eight.
00:B653   8  16   REP #$20
00:B655  16  16   JSR $8162         ; Yield between chunks.
00:B658  16  16   LDA $58
00:B65A  16  16   BEQ $00:B65E      ; An exact zero completes this descriptor.
00:B65C  16  16   BPL $00:B5F7      ; A positive remainder needs another chunk. Negative means the final chunk was short.
00:B65E  16  16   LDY $A08C,X       ; Read the trailing word.
00:B661  16  16   PHX
00:B662  16  16   JSL $01805B       ; Pass that word in Y to a separate service. Its effects are outside this review.
00:B666  16  16   PLX
00:B667  16  16   TXA
00:B668  16  16   CLC
00:B669  16  16   ADC #$0009        ; Advance to the next nine-byte descriptor.
00:B66C  16  16   TAX
00:B66D  16  16   JMP $B5EE         ; Read its length or the zero terminator.
```

### 00:B670

End of descriptor list.

```asm
; Source    M   X   Instruction       Interpretation
00:B670  16  16   SEP #$20          ; Switch to byte A.
00:B672   8  16   LDA #$04
00:B674   8  16   TRB $1F5D         ; Clear bit 2 of $1F5D. This releases the controller's polling branch.
00:B677   8  16   JMP $815A         ; Transfer to task teardown.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x3-event-review.md`
- `docs/levels/native-level-animation.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/02.xlevel`

## Open questions

- The $00:8038 bank setup supplies DB=$06 for the ROM tables. The regular dispatch is shown at its $80 mirror. The earlier camera-band admission scan, exact scheduling between tasks and competing writes to shared transfer state were not replayed.
- The stage 02 type 2 exporter explicitly binds $03 to snowfall. The inspected package has a checkpoint and two palette actors at (3200,1408), no actor at (3968,1472) and no separate $09 controller identified. Those placements do not demonstrate runtime support for this effect.
- Timing counts refer to uninterrupted visits of the named phases. The initial $0040 gate, transfer polling and queue scheduling can add visits. The trailing descriptor service, DMA completion, ultimate display register timing and rendered output remain unverified.
