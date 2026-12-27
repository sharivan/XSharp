# X1 — Spark Mandrill attack decisions and post-action interrupts

X1 USA revision 1.0. The enemy sweep sets byte accumulator and index widths at $80:D506. Type $31 enters the body through $80:F955. A 30-update release delay ends in a two-bit uniform mapping over four attacks. All six combat exits instead use one low-five-bit sample and three descending comparisons. The first weight in each four-byte row is implicit in the remainder. Recoil and freeze enter through hit processing and both use equal weights on exit. Since the chooser returns to the post-action hit test, a freeze can replace a freshly drawn action without undoing the seed step. Arithmetic checks against the six XSharp threshold rows cover 1536 previous-action and sample pairs. The two seed formulas agree for all 65536 input words. No live frames or engine tests were run.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Mandrill direct page | +$00 | 1 | Nonzero permits processing in this enemy sweep. Records span $40 bytes. | `80:D508` |
| Mandrill direct page | +$0A | 1 | Type byte $31 selects the Mandrill body in the bank $80 directory. | `80:D556` |
| Mandrill direct page | +$01 | 1 | Even phase offset. $02 is introduction, $04 is combat and $06 is defeat. | `88:9BE1`, `88:9D46`, `88:9DAF` |
| Mandrill direct page | +$02 | 1 | Introduction subphase, then a combat byte offset. Combat values 0, 2, 4, 6, 8, 10 mean discharge, climb, punch, leap, recoil, freeze. Only the first four can be drawn. | `88:9C5C`, `88:9D2E`, `88:9D51`, `88:9D76`, `88:9DD7`, `88:9DF4`, `88:9E0D`, `88:A362`, `88:A37D` |
| Mandrill direct page | +$03 | 1 | Usually an even substate offset. Recoil instead increments zero to one and tests for any nonzero value. A choice resets this byte before hit handling. | `88:9D53`, `88:9DDD`, `88:9E38`, `88:9F24`, `88:A059`, `88:A16E`, `88:A20B`, `88:A20F`, `88:A266`, `88:A37F` |
| Mandrill direct page | +$27 | 1 | Meter amount in bits 0 through 6. Bit 7 is set again even on ticks skipped by the fill test. | `88:9D21`, `88:9D26`, `88:9D36` |
| Mandrill direct page | +$28 | 1 | Receiver row $0A if the hit timer is zero and $05 otherwise. | `88:9D8D` |
| Mandrill direct page | +$34 | 1 | Countdown in handler updates. Opening starts at 30. Recoil starts at 32 and decrements on its first update. All six exits test the decremented byte for zero. | `88:9D32`, `88:9D3C`, `88:9F1C`, `88:A051`, `88:A166`, `88:A203`, `88:A22D`, `88:A256`, `88:A32A` |
| Mandrill direct page | +$35 | 1 | Hit countdown. A nonlethal hit stores 60, then the common tail immediately decrements to 59. | `88:9D59`, `88:9D87`, `88:9DCF`, `88:9E11`, `88:9E16` |
| Mandrill direct page | +$36 | 1 | A nonzero latch prevents periodic flag clearing. Thaw recovery clears it before drawing. | `88:9D5D`, `88:9E1C`, `88:A32E` |
| Low WRAM mirror | $1F1D | 1 | Weapon column. Values 1 through 3 interrupt an active running punch. $0E and $17 trigger freeze unless already frozen. | `88:9DE3`, `88:9DFA` |
| Low WRAM mirror | $0BA6 | 2 | Little-endian shared random state. H = high byte of 3*S modulo 65536, L = (H + old L) modulo 256. The selected sample is L. | `84:9089`, `84:908E`, `84:9094`, `84:9098`, `84:909B` |
| ROM data bank $86 | $CFDB | 24 | Six rows of four bytes indexed by previous action ordinal. Columns are discharge, climb, punch and leap. Exclusive thresholds in leap, punch, climb order are (6,12,28), (6,22,26), (16,20,26), (4,10,16), (8,16,24), (8,16,24). The fallback discharge takes the unassigned remainder. | `88:A362`, `88:A366`, `88:A372`, `88:A379` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Normal sweep call for a nonempty slot. |
| `80:F955` | `BC FA` | `80` | `80:FABC` | `80:D55A` | Event $31 selects word $F8F3 + 2*$31 in bank $80. |
| `80:FABD` | `E1 9B 88` | encoded | `88:9BE1` | `80:FABC` | Long body entry from the event stub. |
| `88:9BE8` | `5C 9C` | `88` | `88:9C5C` | `88:9BE3` | Phase byte offset $02 into the table at $9BE6. |
| `88:9BEA` | `6E 9D` | `88` | `88:9D6E` | `88:9BE3` | Phase byte offset $04 into the table at $9BE6. |
| `88:9C6B` | `15 9D` | `88` | `88:9D15` | `88:9C5E` | Introduction byte offset $0A into the table at $9C61. |
| `88:9C6D` | `3C 9D` | `88` | `88:9D3C` | `88:9C5E` | Introduction byte offset $0C into the table at $9C61. |
| `88:9E2C` | `38 9E` | `88` | `88:9E38` | `88:9D78` | Discharge at offset $00 in the six-word action directory. Eligible for both random decisions. |
| `88:9E2E` | `24 9F` | `88` | `88:9F24` | `88:9D78` | Climb at offset $02 in the six-word action directory. Eligible for both random decisions. |
| `88:9E30` | `59 A0` | `88` | `88:A059` | `88:9D78` | Dash at offset $04 in the six-word action directory. Eligible for both random decisions. |
| `88:9E32` | `6E A1` | `88` | `88:A16E` | `88:9D78` | Leap at offset $06 in the six-word action directory. Eligible for both random decisions. |
| `88:9E34` | `0B A2` | `88` | `88:A20B` | `88:9D78` | Recoil at offset $08 in the six-word action directory. Selected by a hit, outside random outcomes. |
| `88:9E36` | `5E A2` | `88` | `88:A25E` | `88:9D78` | Freeze at offset $0A in the six-word action directory. Selected by a hit, outside random outcomes. |
| `88:9E43` | `14 9F` | `88` | `88:9F14` | `88:9E3A` | Recovery substate $06 in a program-bank word table. |
| `88:9F35` | `49 A0` | `88` | `88:A049` | `88:9F26` | Recovery substate $0C in a program-bank word table. |
| `88:A066` | `5E A1` | `88` | `88:A15E` | `88:A05B` | Recovery substate $08 in a program-bank word table. |
| `88:A17B` | `FB A1` | `88` | `88:A1FB` | `88:A170` | Recovery substate $08 in a program-bank word table. |
| `88:A273` | `22 A3` | `88` | `88:A322` | `88:A268` | Recovery substate $08 in a program-bank word table. |
| `88:9F21` | `62 A3` | `88` | `88:A362` | `88:9F20` | The expired countdown jumps to the shared decision, retaining the combat return address. |
| `88:A056` | `62 A3` | `88` | `88:A362` | `88:A055` | The expired countdown jumps to the shared decision, retaining the combat return address. |
| `88:A16B` | `62 A3` | `88` | `88:A362` | `88:A16A` | The expired countdown jumps to the shared decision, retaining the combat return address. |
| `88:A208` | `62 A3` | `88` | `88:A362` | `88:A207` | The expired countdown jumps to the shared decision, retaining the combat return address. |
| `88:A25B` | `62 A3` | `88` | `88:A362` | `88:A25A` | The expired countdown jumps to the shared decision, retaining the combat return address. |
| `88:A331` | `62 A3` | `88` | `88:A362` | `88:A330` | The expired countdown jumps to the shared decision, retaining the combat return address. |
| `88:9D4B` | `86 90 84` | encoded | `84:9086` | `88:9D4A` | Shared seed step for the first action. |
| `88:A36C` | `86 90 84` | encoded | `84:9086` | `88:A36B` | Shared seed step for the weighted selection. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Visit the fifteen enemy records in the normal sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20          ; The first REP forces a word accumulator before the slot address. Entry widths here are conventional and overwritten before their first width-dependent uses.
80:D502  16   8   LDA #$0E68        ; Start at the first enemy record, $0E68.
80:D505  16   8   TCD               ; Make the current record the direct page.
80:D506  16   8   SEP #$30          ; Force 8-bit accumulator and indices on each slot. The dispatch stub and Mandrill entry inherit these widths.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; A zero first byte skips this record.
80:D50C   8   8   JSR $D546         ; The nonempty record follows the event directory through the local dispatcher.
80:D50F   8   8   REP #$21          ; Clear carry and widen A for the next record address.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; The stride is $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Continue below the exclusive limit $1228. The final record begins at $11E8.
80:D51A  16   8   SEP #$30          ; Restore byte widths for the outer caller.
80:D51C   8   8   RTS
```

### 80:D546

Prepare the current record and dispatch by its type byte.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save the two bytes at +$05 before movement.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save the two bytes at +$08 before movement.
80:D550  16   8   SEP #$20          ; Restore byte A while the index width stays at eight bits.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear flag bit 7 before the handler runs.
80:D556   8   8   LDA $0A           ; Read event type. Spark Mandrill uses $31.
80:D558   8   8   ASL A             ; Double in eight bits to get a word table offset. There is no explicit bounds check here.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Program bank $80 supplies the directory and target. Type $31 selects the word at $F955.
```

### 80:FABC

Bridge the short directory dispatch to the long body call.

```asm
; Source    M   X   Instruction       Interpretation
80:FABC   8   8   JSL $889BE1       ; Call the body in bank $88 without changing D or the operand widths.
80:FAC0   8   8   RTS               ; Return to the sweep after the long body call completes.
```

### 88:9BE1

Dispatch an even phase offset.

```asm
; Source    M   X   Instruction       Interpretation
88:9BE1   8   8   LDX $01           ; Read phase from the active direct page.
88:9BE3   8   8   JMP ($9BE6,X)     ; The four words in program bank $88 select entry, introduction, combat and defeat.
```

### 88:9C5C

Use the introduction table while phase is $02.

```asm
; Source    M   X   Instruction       Interpretation
88:9C5C   8   8   LDX $02           ; The same byte later used for attacks still holds an introduction offset.
88:9C5E   8   8   JMP ($9C61,X)     ; Offsets $0A and $0C select health fill and the opening countdown.
```

### 88:9D15

Finish the meter and schedule the opening decision.

```asm
; Source    M   X   Instruction       Interpretation
88:9D15   8   8   LDA $0B9C
88:9D18   8   8   LSR A             ; Move bit zero of $0B9C into carry.
88:9D19   8   8   BCC $88:9D34      ; Even samples skip the increment.
88:9D1B   8   8   LDA #$0C
88:9D1D   8   8   JSL $8088CD       ; Issue the fill request with selector $0C.
88:9D21   8   8   LDA $27
88:9D23   8   8   AND #$7F          ; Strip the flag before incrementing the count.
88:9D25   8   8   INC A
88:9D26   8   8   STA $27           ; Write the next amount before testing the threshold.
88:9D28   8   8   CMP #$20
88:9D2A   8   8   BCC $88:9D34      ; Below 32, keep filling.
88:9D2C   8   8   LDA #$0C
88:9D2E   8   8   STA $02           ; At or above 32, switch the introduction offset to $0C.
88:9D30   8   8   LDA #$1E
88:9D32   8   8   STA $34           ; Load 30 updates. The first decrement is in a different handler.
88:9D34   8   8   LDA #$80
88:9D36   8   8   TSB $27           ; Set the high bit on both increment and skip paths.
88:9D38   8   8   JML $8280B4       ; Leave through the common update tail.
```

### 88:9D3C

Choose the first action from two low bits.

```asm
; Source    M   X   Instruction       Interpretation
88:9D3C   8   8   DEC $34           ; Decrement before testing.
88:9D3E   8   8   BNE $88:9D6A      ; While the countdown is nonzero, skip the draw and combat setup.
88:9D40   8   8   JSL $849FFE       ; Call the release helper before entering combat.
88:9D44   8   8   LDA #$04
88:9D46   8   8   STA $01           ; Set phase $04. This update does not call the combat table.
88:9D48   8   8   STZ $03           ; Clear the previous substate.
88:9D4A   8   8   JSL $849086       ; Advance the shared seed once.
88:9D4E   8   8   AND #$03          ; Keep bits 0 and 1 of the returned low byte.
88:9D50   8   8   ASL A             ; Convert ordinal 0 through 3 to even byte offsets 0 through 6.
88:9D51   8   8   STA $02           ; Replace the introduction offset with the first attack.
88:9D53   8   8   STZ $03           ; Force the selected attack to begin at its entry substate.
88:9D55   8   8   LDA #$06
88:9D57   8   8   STA $26           ; Set the contact amount to six.
88:9D59   8   8   STZ $35           ; Clear the hit countdown.
88:9D5B   8   8   STZ $30           ; Clear local scratch at +$30.
88:9D5D   8   8   STZ $36           ; Clear the freeze latch.
88:9D5F   8   8   LDA $1F26
88:9D62   8   8   BEQ $88:9D6A      ; Zero skips the optional request without changing the selected action.
88:9D64   8   8   LDA #$1E
88:9D66   8   8   JSL $8087A2       ; Pass selector $1E to the external request helper.
88:9D6A   8   8   JML $8280B4       ; Exit through the same common tail used on waiting ticks.
```

### 88:9D6E

Run the action before the post-action hit test.

```asm
; Source    M   X   Instruction       Interpretation
88:9D6E   8   8   LDA #$0E
88:9D70   8   8   TRB $11           ; Clear bits 1 through 3 of the current flags.
88:9D72   8   8   LDA $33
88:9D74   8   8   TSB $11           ; Merge the mask read from +$33.
88:9D76   8   8   LDX $02           ; Use the current action as an even byte offset.
88:9D78   8   8   JSR ($9E2C,X)     ; The six little-endian words at $88:9E2C are selected in program bank $88. The action or its chooser returns to $88:9D7B.
88:9D7B   8   8   LDA $0BCF
88:9D7E   8   8   AND #$7F
88:9D80   8   8   BNE $88:9D85      ; Only a nonzero low seven bits of player health enter receiver processing.
88:9D82   8   8   JMP $9E11         ; Skip to the hit timer tail when the player health test fails.
```

### 88:9D85

Resolve contact after an action may have changed +$02 and +$03.

```asm
; Source    M   X   Instruction       Interpretation
88:9D85   8   8   LDA #$0A
88:9D87   8   8   LDX $35
88:9D89   8   8   BEQ $88:9D8D      ; With no hit timer, retain row $0A. Otherwise replace it with $05.
88:9D8B   8   8   LDA #$05
88:9D8D   8   8   STA $28           ; Publish the receiver row.
88:9D8F   8   8   LDA $17
88:9D91   8   8   AND #$7F
88:9D93   8   8   TAX
88:9D94   8   8   LDA $CF75,X       ; Read the pose map using the low seven bits of +$17.
88:9D97   8   8   ASL A
88:9D98   8   8   ASL A
88:9D99   8   8   REP #$20          ; Switch to word A for the descriptor calculation.
88:9D9B  16   8   AND #$00FF
88:9D9E  16   8   ADC #$CF94
88:9DA1  16   8   STA $20           ; Write the descriptor offset before calling the hit service.
88:9DA3  16   8   SEP #$20          ; Restore byte A.
88:9DA5   8   8   JSL $849B43       ; Resolve the collision and consume the returned flags immediately.
88:9DA9   8   8   BEQ $88:9E11      ; Zero bypasses reaction selection.
88:9DAB   8   8   BPL $88:9DCD      ; Nonzero and nonnegative enters the nonlethal path.
88:9DAD   8   8   LDA #$06
88:9DAF   8   8   STA $01           ; Negative selects defeat phase $06.
88:9DB1   8   8   STZ $02           ; Discard the attack offset.
88:9DB3   8   8   STZ $03           ; Discard the substate.
88:9DB5   8   8   LDA #$11
88:9DB7   8   8   JSL $848F07       ; Request selector $11 for defeat.
88:9DBB   8   8   LDA #$13
88:9DBD   8   8   JSL $8088A2       ; Issue the hit request.
88:9DC1   8   8   LDA #$29
88:9DC3   8   8   STA $11           ; Replace the flag byte for defeat.
88:9DC5   8   8   JSL $84AC9B       ; Run the facing helper.
88:9DC9   8   8   JML $8280B4       ; Exit without testing recoil or freeze.
```

### 88:9DCD

Apply the dash interruption only to the running substate.

```asm
; Source    M   X   Instruction       Interpretation
88:9DCD   8   8   LDA #$3C
88:9DCF   8   8   STA $35           ; Reload the hit timer to 60.
88:9DD1   8   8   LDA #$13
88:9DD3   8   8   JSL $8088A2       ; Issue the hit request.
88:9DD7   8   8   LDA $02
88:9DD9   8   8   CMP #$04
88:9DDB   8   8   BNE $88:9DFA      ; Only action $04 can enter recoil through this gate.
88:9DDD   8   8   LDA $03
88:9DDF   8   8   CMP #$02
88:9DE1   8   8   BNE $88:9DFA      ; Require substate $02 after the action update. A just-selected dash at substate zero fails this gate.
88:9DE3   8   8   LDA $1F1D         ; Read the weapon column supplied by the collision service.
88:9DE6   8   8   CMP #$01
88:9DE8   8   8   BEQ $88:9DF2      ; Column 1 interrupts the running punch.
88:9DEA   8   8   CMP #$02
88:9DEC   8   8   BEQ $88:9DF2      ; Column 2 also qualifies.
88:9DEE   8   8   CMP #$03
88:9DF0   8   8   BNE $88:9DFA      ; Anything except column 3 now falls through to the freeze test by branch.
88:9DF2   8   8   LDA #$08
88:9DF4   8   8   STA $02           ; Switch to recoil, offset $08.
88:9DF6   8   8   STZ $03           ; Start recoil at zero.
88:9DF8   8   8   BRA $88:9E11      ; Bypass the freeze test and continue to the common hit timer.
```

### 88:9DFA

Allow ice columns to replace an ordinary action even on a decision tick.

```asm
; Source    M   X   Instruction       Interpretation
88:9DFA   8   8   LDA $1F1D
88:9DFD   8   8   CMP #$0E
88:9DFF   8   8   BEQ $88:9E05      ; Column $0E qualifies.
88:9E01   8   8   CMP #$17
88:9E03   8   8   BNE $88:9E11      ; Otherwise only column $17 qualifies.
88:9E05   8   8   LDA $02
88:9E07   8   8   CMP #$0A
88:9E09   8   8   BEQ $88:9E11      ; Existing freeze keeps its substate.
88:9E0B   8   8   LDA #$0A
88:9E0D   8   8   STA $02           ; Write action $0A, replacing any attack just selected by the timer.
88:9E0F   8   8   STZ $03           ; Enter freeze at substate zero. No second draw is made here.
```

### 88:9E11

Tick the hit timer and process the body.

```asm
; Source    M   X   Instruction       Interpretation
88:9E11   8   8   LDA $35
88:9E13   8   8   BEQ $88:9E24      ; Skip decrement when zero.
88:9E15   8   8   DEC A
88:9E16   8   8   STA $35           ; Commit a decrement even on the tick that reloaded 60.
88:9E18   8   8   AND #$03
88:9E1A   8   8   BNE $88:9E24      ; Only every fourth remaining value reaches the flag test.
88:9E1C   8   8   LDA $36
88:9E1E   8   8   BNE $88:9E24      ; A nonzero freeze latch suppresses this flag clear.
88:9E20   8   8   LDA #$0E
88:9E22   8   8   TRB $11           ; Clear flag bits 1 through 3.
88:9E24   8   8   JSL $849B03       ; Call the shared body contact routine.
88:9E28   8   8   JML $8280B4       ; Tail-call common completion.
```

### 88:9E38

Dispatch the discharge substates.

```asm
; Source    M   X   Instruction       Interpretation
88:9E38   8   8   LDX $03           ; Read the even substate offset.
88:9E3A   8   8   JMP ($9E3D,X)     ; The last reviewed table word at $889E43 selects the recovery countdown.
```

### 88:9F24

Dispatch the climb substates.

```asm
; Source    M   X   Instruction       Interpretation
88:9F24   8   8   LDX $03           ; Read the even substate offset.
88:9F26   8   8   JMP ($9F29,X)     ; The last reviewed table word at $889F35 selects the recovery countdown.
```

### 88:A059

Dispatch the running punch substates.

```asm
; Source    M   X   Instruction       Interpretation
88:A059   8   8   LDX $03           ; Read the even substate offset.
88:A05B   8   8   JMP ($A05E,X)     ; The last reviewed table word at $88A066 selects the recovery countdown.
```

### 88:A16E

Dispatch the leap substates.

```asm
; Source    M   X   Instruction       Interpretation
88:A16E   8   8   LDX $03           ; Read the even substate offset.
88:A170   8   8   JMP ($A173,X)     ; The last reviewed table word at $88A17B selects the recovery countdown.
```

### 88:A20B

Initialize recoil using a boolean substate instead of a jump table.

```asm
; Source    M   X   Instruction       Interpretation
88:A20B   8   8   LDA $03
88:A20D   8   8   BNE $88:A235      ; Any nonzero substate skips initialization.
88:A20F   8   8   INC $03           ; Increment zero to one, an exception to the other actions using even offsets.
88:A211   8   8   LDA $11
88:A213   8   8   ASL A
88:A214   8   8   ASL A             ; The second shift places facing bit 6 in carry.
88:A215   8   8   REP #$20
88:A217  16   8   LDA #$0400
88:A21A  16   8   BCC $88:A21F      ; Carry clear keeps positive $0400. Carry set selects $FC00.
88:A21C  16   8   LDA #$FC00
88:A21F  16   8   STA $1A           ; Write signed horizontal speed as a word.
88:A221  16   8   STZ $1C           ; Clear vertical speed.
88:A223  16   8   SEP #$20          ; Return A to eight bits.
88:A225   8   8   LDA #$20
88:A227   8   8   STA $1F           ; Store $20 at the high byte of the motion parameter.
88:A229   8   8   STZ $1E           ; Clear its low byte.
88:A22B   8   8   LDA #$20
88:A22D   8   8   STA $34           ; Start the 32-update recoil countdown.
88:A22F   8   8   LDA #$01
88:A231   8   8   JSL $848F07       ; Select script 1, then fall through to movement on this update.
```

### 88:A235

Advance the recoil script and branch on facing.

```asm
; Source    M   X   Instruction       Interpretation
88:A235   8   8   JSL $848EEA       ; Advance the animation before the movement helpers.
88:A239   8   8   LDA $11
88:A23B   8   8   ASL A
88:A23C   8   8   ASL A
88:A23D   8   8   BCS $88:A245      ; Carry from bit 6 selects the other helper.
88:A23F   8   8   JSL $828174       ; Call the clear-bit movement path.
88:A243   8   8   BRA $88:A249      ; Join the descriptor and countdown code.
```

### 88:A245

Handle the set-bit recoil path.

```asm
; Source    M   X   Instruction       Interpretation
88:A245   8   8   JSL $828195       ; Call the other movement helper, then fall through.
```

### 88:A25E

Dispatch the frozen action.

```asm
; Source    M   X   Instruction       Interpretation
88:A25E   8   8   LDA $11
88:A260   8   8   AND #$F1
88:A262   8   8   ORA #$0A
88:A264   8   8   STA $11           ; Replace bits 1 through 3 with the mask $0A.
88:A266   8   8   LDX $03           ; Read the even substate offset.
88:A268   8   8   JMP ($A26B,X)     ; The word at table offset $08 selects thaw recovery.
```

### 88:9F14

Discharge recovery and weighted decision.

```asm
; Source    M   X   Instruction       Interpretation
88:9F14   8   8   JSL $84AC9B       ; Run the facing helper.
88:9F18   8   8   JSL $848EEA       ; Advance the script even on the final countdown update.
88:9F1C   8   8   DEC $34           ; Decrement the shared timer.
88:9F1E   8   8   BNE $88:9F23      ; A nonzero result returns without a draw.
88:9F20   8   8   JMP $A362         ; Tail-call the chooser using row 0. The JSR return address still points to combat processing.
```

### 88:9F23

Discharge recovery wait.

```asm
; Source    M   X   Instruction       Interpretation
88:9F23   8   8   RTS               ; Return to the combat caller without replacing the action.
```

### 88:A049

Climb recovery and weighted decision.

```asm
; Source    M   X   Instruction       Interpretation
88:A049   8   8   JSL $84AC9B       ; Run the facing helper.
88:A04D   8   8   JSL $848EEA       ; Advance the script even on the final countdown update.
88:A051   8   8   DEC $34           ; Decrement the shared timer.
88:A053   8   8   BNE $88:A058      ; A nonzero result returns without a draw.
88:A055   8   8   JMP $A362         ; Tail-call the chooser using row 1. The JSR return address still points to combat processing.
```

### 88:A058

Climb recovery wait.

```asm
; Source    M   X   Instruction       Interpretation
88:A058   8   8   RTS               ; Return to the combat caller without replacing the action.
```

### 88:A15E

Punch recovery and weighted decision.

```asm
; Source    M   X   Instruction       Interpretation
88:A15E   8   8   JSL $84AC9B       ; Run the facing helper.
88:A162   8   8   JSL $848EEA       ; Advance the script even on the final countdown update.
88:A166   8   8   DEC $34           ; Decrement the shared timer.
88:A168   8   8   BNE $88:A16D      ; A nonzero result returns without a draw.
88:A16A   8   8   JMP $A362         ; Tail-call the chooser using row 2. The JSR return address still points to combat processing.
```

### 88:A16D

Punch recovery wait.

```asm
; Source    M   X   Instruction       Interpretation
88:A16D   8   8   RTS               ; Return to the combat caller without replacing the action.
```

### 88:A1FB

Leap recovery and weighted decision.

```asm
; Source    M   X   Instruction       Interpretation
88:A1FB   8   8   JSL $84AC9B       ; Run the facing helper.
88:A1FF   8   8   JSL $848EEA       ; Advance the script even on the final countdown update.
88:A203   8   8   DEC $34           ; Decrement the shared timer.
88:A205   8   8   BNE $88:A20A      ; A nonzero result returns without a draw.
88:A207   8   8   JMP $A362         ; Tail-call the chooser using row 3. The JSR return address still points to combat processing.
```

### 88:A20A

Leap recovery wait.

```asm
; Source    M   X   Instruction       Interpretation
88:A20A   8   8   RTS               ; Return to the combat caller without replacing the action.
```

### 88:A249

Finish the recoil update and test the timer.

```asm
; Source    M   X   Instruction       Interpretation
88:A249   8   8   REP #$20
88:A24B  16   8   LDA #$CFB8
88:A24E  16   8   STA $20           ; Write descriptor $CFB8 with word A.
88:A250  16   8   SEP #$20          ; Restore byte A.
88:A252   8   8   JSL $8491BE       ; Call the terrain helper.
88:A256   8   8   DEC $34           ; The first decrement occurs on entry.
88:A258   8   8   BNE $88:A25D      ; A nonzero timer skips the draw.
88:A25A   8   8   JMP $A362         ; Recoil uses row 4 with equal weights.
```

### 88:A25D

Recoil countdown wait.

```asm
; Source    M   X   Instruction       Interpretation
88:A25D   8   8   RTS               ; Return without choosing an action.
```

### 88:A322

End thaw recovery before choosing another attack.

```asm
; Source    M   X   Instruction       Interpretation
88:A322   8   8   LDA $11
88:A324   8   8   AND #$F1
88:A326   8   8   ORA #$08
88:A328   8   8   STA $11           ; Set bits 1 through 3 to the mask $08.
88:A32A   8   8   DEC $34           ; Decrement the remaining recovery time.
88:A32C   8   8   BNE $88:A333      ; Skip the draw until zero.
88:A32E   8   8   STZ $36           ; Clear the freeze latch before selecting a new action.
88:A330   8   8   JMP $A362         ; Freeze uses row 5 with equal weights.
```

### 88:A333

Thaw countdown wait.

```asm
; Source    M   X   Instruction       Interpretation
88:A333   8   8   RTS               ; Return without choosing an action.
```

### 88:A362

Choose from four actions by subtracting three row entries in descending order.

```asm
; Source    M   X   Instruction       Interpretation
88:A362   8   8   LDA $02           ; The previous action is an even offset between $00 and $0A.
88:A364   8   8   ASL A             ; Doubling the offset yields four times the previous action ordinal.
88:A365   8   8   CLC
88:A366   8   8   ADC #$03          ; Add three for the leap weight, the last byte of the row.
88:A368   8   8   TAX               ; X begins at 3, 7, 11, 15, 19 or 23.
88:A369   8   8   LDY #$03          ; Y starts at candidate 3, the leap.
88:A36B   8   8   JSL $849086       ; The seed helper leaves both indices intact.
88:A36F   8   8   AND #$1F          ; Keep five bits. The remaining value is between 0 and 31.
88:A371   8   8   SEC               ; Set carry before each independent subtraction.
88:A372   8   8   SBC $CFDB,X       ; Read the weight through DBR $86, unlike the dispatch pointers which use PBR $88.
88:A375   8   8   BCC $88:A37B      ; Borrow selects the current candidate. Exact equality advances to the next candidate.
88:A377   8   8   DEX               ; Move one byte toward the start of this row.
88:A378   8   8   DEY               ; Try dash, then climb, then discharge.
88:A379   8   8   BNE $88:A371      ; When Y reaches zero, stop without reading the discharge byte. All six row sums equal 32.
88:A37B   8   8   TYA
88:A37C   8   8   ASL A             ; Double Y to encode the next action table offset.
88:A37D   8   8   STA $02           ; Only offsets 0, 2, 4 and 6 can be drawn.
88:A37F   8   8   STZ $03           ; Reset the next substate even when the same action repeats.
88:A381   8   8   RTS               ; Return through the indexed JSR at $88:9D78. The hit path can still supersede the selection.
```

### 84:9086

Advance the shared random word without modifying X or Y.

```asm
; Source    M   X   Instruction       Interpretation
84:9086   8   8   PHP               ; Save flags, including the byte widths used by these two callers.
84:9087   8   8   REP #$20          ; Widen A only.
84:9089  16   8   LDA $0BA6         ; Load old seed S at $0BA6.
84:908C  16   8   ASL A
84:908D  16   8   CLC               ; Discard the carry from doubling.
84:908E  16   8   ADC $0BA6         ; In binary mode the word result is 3*S modulo 65536.
84:9091  16   8   XBA               ; Swap the product bytes. The old product low byte remains in B.
84:9092  16   8   SEP #$20          ; Limit subsequent writes to a single byte.
84:9094   8   8   STA $0BA7         ; Store the product high byte H in the seed high byte.
84:9097   8   8   CLC               ; Discard any carry from the word add.
84:9098   8   8   ADC $0BA6         ; Add the old seed low byte to H, keeping the low eight bits.
84:909B   8   8   STA $0BA6         ; Store the new low byte and leave it in A for the caller.
84:909E   8   8   PLP               ; Restore the saved flags. The returned accumulator high byte need not equal the stored high byte.
```

### 84:909F

Return with the calling widths restored.

```asm
; Source    M   X   Instruction       Interpretation
84:909F   8   8   RTL               ; Both reviewed Mandrill callers consume only the low byte.
```

## Sources

- `docs/bosses/review/X1-SparkMandrill.md`
- `MegaEDXCore/Research/mmx1-spark-mandrill.json`
- `XSharp.Bosses.X1/Controllers/SparkMandrillControl.cs`
- `XSharp.Bosses.X1/Mandrill.cs`
- `XSharp/Engine/RNG.cs`
- `XSharp.Tests/X1SparkMandrillControlTests.cs`
- `tools/parity/test_x1_mandrill_ice.py`
- `tools/parity/native_mandrill_ice.py`

## Open questions

- The weight read assumes DBR $86 as in the local symbol catalog. The program-bank control pointers are independent of DBR. This review does not trace DBR across every external helper.
- The seed computation assumes binary mode. Its local result does not establish the order or count of random draws by other actors.
- Stage 06 controlled first-slot replay. The new leap and freeze handlers are in x1-shared-88a17d and x1-shared-88a275. With the seed fixed to 3 before visit 429, the selection on visit 550 writes action $06 at $88:A37D. A primary or charged Shotgun Ice request through $81:93A8 on that visit reaches the ordinary weapon scan and the subsequent hit check. Both overwrite action $06 with $0A at $88:9E0D. A second primary on visit 653 cannot restart freeze. On 654 the thaw timer first chooses another action and the same contact restarts it. The test runs animation, map probes and the regular receiver. Player admission inputs and collision poses are controlled. An ordinary gameplay recording and full scheduler remain open.
