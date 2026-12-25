# X3 — Vile fortress access, pilot outcomes and Doppler II selection

Static X3 USA review. Event $1A outside stage $09 requires two through seven acquired weapons and neither bit in $1FD8 & $30. The pilot resolves the finishing column to a byte at +$3C. A zero byte selects withdrawal only in stage $09. Two seven-word tables share the initial handler but give the same substate different meanings. The destruction path sets $10 only in stage $09, then both fortress outcomes set $20 at the exit. The stage-select $FF entry reads only $10 to keep $0B or substitute $0E for Doppler II. Preserve both bits separately in XSharp. M and X are normally 8-bit here, supported by the immediate widths, adjacent actor fields, X countdown from $0E and one-byte stage comparisons. Local REP and SEP switch word storage or index widths explicitly.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Transporter direct page | +$0A | 1 | The common initializer uses $1A to select the Vile pad admission rule. | `01:EBC7`, `01:EBC9` |
| Weapon records | $1FBC + 2*i | 2 | For i = 0 through 7, bit 6 of the first byte contributes one owned weapon. Only that byte is read here. | `01:F0E8`, `01:F0EA`, `01:F0F0`, `01:F0F1` |
| Stage state | $1F5D | 1 | Bit 1 is reset when a pad is admitted, including on the return side. | `01:EBEC` |
| Pilot direct page | +$01 | 1 | Main state, used directly as a byte offset in the pilot jump table. $04 dispatches to the outcome selector. | `05:A44C`, `05:A44E`, `05:A572` |
| Combat state | $1F2F | 1 | Finishing weapon column. The comparisons match $0A, $13, $0B, $14 and $1C. | `05:A553`, `05:A556`, `05:A55A`, `05:A55E`, `05:A562`, `05:A566` |
| Pilot direct page | +$3A | 1 | Even byte offset $00 through $0C into one of two seven-entry program-bank tables. Each index directly selects a word. | `05:A578`, `05:A8A0`, `05:A8A5`, `05:A908`, `05:A91E`, `05:A93F`, `05:A96A`, `05:A983`, `05:A9C5`, `05:A9FE`, `05:AA18` |
| Pilot direct page | +$3C | 1 | Zero selects withdrawal on stage $09. Nonzero selects destruction. The retreat word at +$3B overlaps this byte, so the selector is read again from live storage. | `05:A56A`, `05:A56E`, `05:A895`, `05:A9B7`, `05:A9E1` |
| Pilot direct page | +$3B | 2 | Withdrawal excursion in whole Y units. Starts at one and increases by the masked step on odd updates. The high byte aliases +$3C. | `05:A9B7`, `05:A9DF`, `05:A9E1`, `05:A9ED` |
| Pilot direct page | +$39 | 1 | Countdown for shared setup and destruction. Withdrawal reuses it as a doubling byte step and reads it with an explicit $00FF mask. | `05:A8E5`, `05:A916`, `05:A922`, `05:A987`, `05:A98A`, `05:A9C1`, `05:A9D2`, `05:A9D9`, `05:A9DB` |
| Pilot direct page | +$1C | 2 | Motion word cleared during defeat and reused as the saved Y origin during withdrawal. | `05:A580`, `05:A9BB`, `05:A9E4`, `05:A9EA` |
| Progress flags | $1FD8 | 1 | Mask $10 marks destruction of Vile in the fortress. Mask $20 marks completion by either outcome. The transporter tests $30 while the Doppler II choice tests only $10. TSB preserves the other bits. | `01:EBDF`, `01:EBE2`, `05:A965`, `05:AA0B`, `00:C4E9`, `00:C4EC` |
| Stage state | $1FAE | 1 | Current or selected stage ID. $09 is the fortress. The stage-select special case first writes $0B and may replace it with $0E. | `01:EBCD`, `05:A899`, `05:A95C`, `05:A98E`, `00:C4B4`, `00:C4E2`, `00:C4F2` |
| Progress state | $1FAF | 1 | Doppler progression index consulted for the $FF choice. A value of one reaches the Vile condition. After a later non-fortress defeat the pilot handler writes two. | `05:A997`, `00:C4D4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:ECF1` | `BC EB` | `01` | `01:EBBC` | `01:ECF0` | Local JMP operand for initial state zero in program bank $01. |
| `01:EBD5` | `E6 F0` | `01` | `01:F0E6` | `01:EBD4` | JSR operand for the ownership counter, used only outside stage $09 on this path. |
| `05:A455` | `95 A8` | `05` | `05:A895` | `05:A44E` | Pilot state $04 in the two-byte entry table starting at $05:A451. The classifier writes this offset at $05:A572. |
| `05:A8AA` | `C6 A8` | `05` | `05:A8C6` | `05:A8A2` | Withdrawal substate $00 at a two-byte stride. Shared setup. |
| `05:A8AC` | `0C A9` | `05` | `05:A90C` | `05:A8A2` | Withdrawal substate $02 at a two-byte stride. First delay. |
| `05:A8AE` | `18 A9` | `05` | `05:A918` | `05:A8A2` | Withdrawal substate $04 at a two-byte stride. Second delay. |
| `05:A8B0` | `B2 A9` | `05` | `05:A9B2` | `05:A8A2` | Withdrawal substate $06 at a two-byte stride. Initialize the retreat. |
| `05:A8B2` | `CB A9` | `05` | `05:A9CB` | `05:A8A2` | Withdrawal substate $08 at a two-byte stride. Move about the stored origin. |
| `05:A8B4` | `06 AA` | `05` | `05:AA06` | `05:A8A2` | Withdrawal substate $0A at a two-byte stride. Complete the fortress exit. |
| `05:A8B6` | `23 AA` | `05` | `05:AA23` | `05:A8A2` | Withdrawal substate $0C at a two-byte stride. Shared cleanup. |
| `05:A8B8` | `C6 A8` | `05` | `05:A8C6` | `05:A8A7` | Destruction substate $00 at a two-byte stride. Shared setup. |
| `05:A8BA` | `22 A9` | `05` | `05:A922` | `05:A8A7` | Destruction substate $02 at a two-byte stride. Delay then request message $1B. |
| `05:A8BC` | `38 A9` | `05` | `05:A938` | `05:A8A7` | Destruction substate $04 at a two-byte stride. Wait on the message status. |
| `05:A8BE` | `53 A9` | `05` | `05:A953` | `05:A8A7` | Destruction substate $06 at a two-byte stride. Set the fortress-only destruction bit. |
| `05:A8C0` | `70 A9` | `05` | `05:A970` | `05:A8A7` | Destruction substate $08 at a two-byte stride. Wait for the effect. |
| `05:A8C2` | `8A A9` | `05` | `05:A98A` | `05:A8A7` | Destruction substate $0A at a two-byte stride. Choose fortress exit or later stage progression. |
| `05:A8C4` | `23 AA` | `05` | `05:AA23` | `05:A8A7` | Destruction substate $0C at a two-byte stride. Shared cleanup. |
| `05:A9B0` | `06 AA` | `05` | `05:AA06` | `05:A9AF` | Near JMP operand for the stage $09 destruction path. The withdrawal table reaches this address directly. |
| `05:AA07` | `D1 AA` | `05` | `05:AAD1` | `05:AA06` | Near JSR operand for the passage helper common to both stage $09 endings. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:ECEC

Dispatch the Vile pad to its initialization or active state.

```asm
; Source    M   X   Instruction       Interpretation
01:ECEC   8   8   LDX $01           ; Read the event state with an 8-bit index.
01:ECEE   8   8   BNE $01:ECF3      ; An initialized pad uses the secondary dispatcher at $01:ECF3.
01:ECF0   8   8   JMP $EBBC         ; Enter the common initializer at $01:EBBC for state zero.
```

### 01:EBBC

Admit an inbound transporter only while the fortress is available.

```asm
; Source    M   X   Instruction       Interpretation
01:EBBC   8   8   INC $01           ; Advance the state before evaluating the admission conditions.
01:EBBE   8   8   REP #$20
01:EBC0  16   8   LDA #$D846
01:EBC3  16   8   STA $20           ; Store the word $D846 at +$20, then restore 8-bit A.
01:EBC5  16   8   SEP #$20
01:EBC7   8   8   LDA $0A
01:EBC9   8   8   CMP #$1A
01:EBCB   8   8   BNE $01:EBF3      ; Other event IDs follow a separate test at $01:EBF3.
01:EBCD   8   8   LDA $1FAE
01:EBD0   8   8   CMP #$09
01:EBD2   8   8   BEQ $01:EBEA      ; Stage $09 is the return side. It skips both the weapon count and the encounter flags.
01:EBD4   8   8   JSR $F0E6         ; The counter returns A in the range 0 through 8.
01:EBD7   8   8   CMP #$02
01:EBD9   8   8   BMI $01:EBE6      ; With that bound, a negative result of CMP #$02 means zero or one.
01:EBDB   8   8   CMP #$08
01:EBDD   8   8   BEQ $01:EBE6      ; Exactly eight also rejects the pad.
01:EBDF   8   8   LDA $1FD8
01:EBE2   8   8   BIT #$30          ; Test bits 4 and 5 together, preserving the remaining progress bits.
01:EBE4   8   8   BEQ $01:EBEA      ; Only a zero mask admits the inbound pad.
01:EBE6   8   8   JML $02D928       ; Tail transfer to object removal on rejection.
```

### 01:EBEA

Initialize an admitted pad on either side.

```asm
; Source    M   X   Instruction       Interpretation
01:EBEA   8   8   LDA #$02
01:EBEC   8   8   TRB $1F5D         ; Clear bit 1 of $1F5D without modifying its other bits.
01:EBEF   8   8   JSR $F0C5         ; Request the associated effect from the local helper.
01:EBF2   8   8   RTL
```

### 01:F0E6

Count weapon ownership with eight bit-6 probes.

```asm
; Source    M   X   Instruction       Interpretation
01:F0E6   8   8   LDA #$00
01:F0E8   8   8   LDX #$0E          ; Start at byte offset $0E, the last of eight two-byte records.
01:F0EA   8   8   BIT $1FBC,X       ; BIT absolute,X copies bit 6 into V with 8-bit A. The zero accumulator does not suppress this test.
01:F0ED   8   8   BVC $01:F0F0      ; Skip the increment when V is clear.
01:F0EF   8   8   INC A
01:F0F0   8   8   DEX               ; Subtract two from X per iteration.
01:F0F1   8   8   DEX
01:F0F2   8   8   BPL $01:F0EA      ; Loop through offset zero, then stop when X underflows to $FE.
01:F0F4   8   8   RTS
```

### 05:A44C

Dispatch the pilot state by byte offset.

```asm
; Source    M   X   Instruction       Interpretation
05:A44C   8   8   LDX $01
05:A44E   8   8   JMP ($A451,X)     ; The word at $05:A455 is the state $04 entry for the two defeat paths.
```

### 05:A52D

Identify the branch into finishing-column selection.

```asm
; Source    M   X   Instruction       Interpretation
05:A52D   8   8   JSL $04CB74       ; Call the combat status helper after the attack handler.
05:A531   8   8   BMI $05:A553      ; N set on return branches to $05:A553. Other statuses bypass this classification.
```

### 05:A553

Classify the finishing weapon column.

```asm
; Source    M   X   Instruction       Interpretation
05:A553   8   8   LDA $1F2F         ; Read the single finishing column used for all five comparisons.
05:A556   8   8   CMP #$0A
05:A558   8   8   BEQ $05:A56E      ; Column $0A takes the increment path.
05:A55A   8   8   CMP #$13
05:A55C   8   8   BEQ $05:A56E      ; Column $13 also matches.
05:A55E   8   8   CMP #$0B
05:A560   8   8   BEQ $05:A56E      ; Column $0B also matches.
05:A562   8   8   CMP #$14
05:A564   8   8   BEQ $05:A56E      ; Column $14 also matches.
05:A566   8   8   CMP #$1C
05:A568   8   8   BEQ $05:A56E      ; Column $1C is the last match.
05:A56A   8   8   STZ $3C           ; All other columns clear the selector.
05:A56C   8   8   BRA $05:A570      ; Skip the increment and enter the common state reset.
```

### 05:A56E

Reset the pilot to defeat state $04 and substate zero.

```asm
; Source    M   X   Instruction       Interpretation
05:A56E   8   8   INC $3C           ; Increment the selector as a byte for a recognized column.
05:A570   8   8   LDA #$04
05:A572   8   8   STA $01           ; Select entry +$04 of the main pilot table.
05:A574   8   8   STZ $02
05:A576   8   8   STZ $03
05:A578   8   8   STZ $3A           ; Reset the defeat substate shared by both tables.
05:A57A   8   8   STZ $34
05:A57C   8   8   REP #$20
05:A57E  16   8   STZ $1A           ; Clear both motion words with 16-bit A.
05:A580  16   8   STZ $1C
05:A582  16   8   SEP #$20          ; Return to byte A before the immediate command.
05:A584   8   8   LDY #$01
05:A586   8   8   LDA #$F6
05:A588   8   8   JSL $00856D       ; Issue the common command before either defeat branch.
05:A58C   8   8   JSL $04D1CA       ; Call the shared state helper. The outcome flags have not been set by this classifier.
```

### 05:A895

Choose the withdrawal table only for a zero selector in the fortress.

```asm
; Source    M   X   Instruction       Interpretation
05:A895   8   8   LDA $3C           ; Read the byte selected at defeat.
05:A897   8   8   BNE $05:A8A5      ; Nonzero skips the stage check and selects destruction.
05:A899   8   8   LDA $1FAE
05:A89C   8   8   CMP #$09
05:A89E   8   8   BNE $05:A8A5      ; A zero selector outside stage $09 still selects destruction.
05:A8A0   8   8   LDX $3A
05:A8A2   8   8   JMP ($A8AA,X)     ; Index the seven withdrawal words by +$3A directly. No scaling or bounds check occurs here.
```

### 05:A8A5

Select the second table for destruction.

```asm
; Source    M   X   Instruction       Interpretation
05:A8A5   8   8   LDX $3A
05:A8A7   8   8   JMP ($A8B8,X)     ; Jump through seven words in bank $05 with the same even substate offsets as withdrawal.
```

### 05:A8C6

Hold initial setup until the motion condition allows it.

```asm
; Source    M   X   Instruction       Interpretation
05:A8C6   8   8   LDA $2F
05:A8C8   8   8   BEQ $05:A8DD      ; A zero +$2F bypasses the two movement calls.
05:A8CA   8   8   JSL $02D6F8       ; First movement helper for a nonzero +$2F.
05:A8CE   8   8   JSL $04C0F7       ; Refresh movement status before sampling +$2B.
05:A8D2   8   8   LDA $2B
05:A8D4   8   8   BIT #$04
05:A8D6   8   8   BNE $05:A8DB      ; Bit 2 set proceeds to clear +$2F.
05:A8D8   8   8   JMP $A96C         ; Otherwise use the shared tail without advancing +$3A.
```

### 05:A8DB

Set the common delay and advance to the first distinct table entry.

```asm
; Source    M   X   Instruction       Interpretation
05:A8DB   8   8   STZ $2F           ; Clear the active motion marker.
05:A8DD   8   8   LDA #$00
05:A8DF   8   8   JSL $04B967       ; Request selector zero.
05:A8E3   8   8   LDA #$1E
05:A8E5   8   8   STA $39           ; Initialize +$39 to $1E before the two tables diverge.
05:A8E7   8   8   LDA $38
05:A8E9   8   8   TSB $11           ; Merge the saved mask into +$11.
05:A8EB   8   8   STZ $1F1F
05:A8EE   8   8   STZ $1F20
05:A8F1   8   8   LDA #$40
05:A8F3   8   8   TRB $0A41         ; Clear player bit 6 before refreshing the actor orientation.
05:A8F6   8   8   JSL $02E13F       ; Run the shared facing helper.
05:A8FA   8   8   LDA $11
05:A8FC   8   8   AND #$40
05:A8FE   8   8   EOR #$40
05:A900   8   8   ORA $0A41
05:A903   8   8   STA $0A41         ; Set bit 6 of $0A41 from the inverted actor bit.
05:A906   8   8   LDA #$02
05:A908   8   8   STA $3A           ; Both paths now dispatch at offset $02.
05:A90A   8   8   BRA $05:A96C      ; Return through the shared tail.
```

### 05:A90C

Advance withdrawal delays into offset $06.

```asm
; Source    M   X   Instruction       Interpretation
05:A90C   8   8   DEC $39
05:A90E   8   8   BNE $05:A96C      ; The shared countdown must reach zero.
05:A910   8   8   LDA #$04
05:A912   8   8   STA $3A           ; Select substate $04.
05:A914   8   8   LDA #$50
05:A916   8   8   STA $39           ; Load $50, then fall directly into its first decrement.
05:A918   8   8   DEC $39
05:A91A   8   8   BNE $05:A96C      ; Stay in $04 while the second counter remains nonzero.
05:A91C   8   8   LDA #$06
05:A91E   8   8   STA $3A           ; Substate $06 now selects withdrawal initialization.
05:A920   8   8   BRA $05:A96C
```

### 05:A922

Start the destruction dialogue after the common delay.

```asm
; Source    M   X   Instruction       Interpretation
05:A922   8   8   DEC $39
05:A924   8   8   BNE $05:A96C      ; Wait until the first countdown reaches zero.
05:A926   8   8   LDA #$04
05:A928   8   8   STA $3A           ; Advance to offset $04 in the destruction table.
05:A92A   8   8   STA $1F56         ; Mirror that substate to $1F56.
05:A92D   8   8   LDA #$1B
05:A92F   8   8   STA $0008         ; Supply message $1B in the shared argument byte.
05:A932   8   8   JSL $02FCB1       ; Run the message helper before the waiting state.
05:A936   8   8   BRA $05:A96C
```

### 05:A938

Wait for the message status to clear its sign bit.

```asm
; Source    M   X   Instruction       Interpretation
05:A938   8   8   LDA $1F3F
05:A93B   8   8   BMI $05:A943      ; A negative status takes the helper path without advancing.
05:A93D   8   8   LDA #$06
05:A93F   8   8   STA $3A           ; Otherwise offset $06 is the destruction flag handler.
05:A941   8   8   BRA $05:A96C
```

### 05:A943

Service the pending message state.

```asm
; Source    M   X   Instruction       Interpretation
05:A943   8   8   LDA #$00
05:A945   8   8   STA $0000         ; Set the first argument to zero.
05:A948   8   8   LDA #$01
05:A94A   8   8   STA $0001         ; Set the second argument to one.
05:A94D   8   8   JSL $02E24B       ; Call the helper without changing the substate here.
05:A951   8   8   BRA $05:A96C
```

### 05:A953

Commit the destruction outcome before the exit opens.

```asm
; Source    M   X   Instruction       Interpretation
05:A953   8   8   STZ $00CB         ; Clear three consecutive bytes at $00CB through $00CD.
05:A956   8   8   STZ $00CC
05:A959   8   8   STZ $00CD
05:A95C   8   8   LDA $1FAE
05:A95F   8   8   CMP #$09
05:A961   8   8   BNE $05:A968      ; Only stage $09 may set the destruction bit in this handler.
05:A963   8   8   LDA #$10
05:A965   8   8   TSB $1FD8         ; OR $10 into $1FD8 without disturbing any existing officer or completion bits.
05:A968   8   8   LDA #$08
05:A96A   8   8   STA $3A           ; Select offset $08 in the destruction table.
05:A96C   8   8   JML $02D636       ; Tail shared with setup, waits and dialogue states.
```

### 05:A970

Drain the existing effect timer if it is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
05:A970   8   8   LDA $39
05:A972   8   8   BEQ $05:A978      ; A zero timer permits the effect update.
05:A974   8   8   DEC $39           ; Otherwise decrement once before leaving.
05:A976   8   8   BRA $05:A96C
```

### 05:A978

Update the defeat effect and inspect its completion marker.

```asm
; Source    M   X   Instruction       Interpretation
05:A978   8   8   JSL $3FE1C9       ; Invoke the effect helper.
05:A97C   8   8   LDA $34
05:A97E   8   8   BMI $05:A981      ; Advance only on bit 7 of +$34.
05:A980   8   8   RTL
```

### 05:A981

Start the last destruction delay.

```asm
; Source    M   X   Instruction       Interpretation
05:A981   8   8   LDA #$0A
05:A983   8   8   STA $3A           ; Select offset $0A.
05:A985   8   8   LDA #$1E
05:A987   8   8   STA $39           ; Install a $1E countdown before progressing.
05:A989   8   8   RTL
```

### 05:A98A

Advance Doppler progress outside the fortress.

```asm
; Source    M   X   Instruction       Interpretation
05:A98A   8   8   DEC $39
05:A98C   8   8   BNE $05:A989      ; While the countdown is nonzero return via the preceding RTL.
05:A98E   8   8   LDA $1FAE
05:A991   8   8   CMP #$09
05:A993   8   8   BEQ $05:A9A1      ; The stage $09 case bypasses this progress write.
05:A995   8   8   LDA #$02
05:A997   8   8   STA $1FAF         ; Write progression index $02 after the later pilot fight.
05:A99A   8   8   INC $1F36         ; Increment the transition byte before removal.
05:A99D   8   8   JML $02D928       ; Leave through the removal helper without opening the fortress exit.
```

### 05:A9A1

Converge the stage $09 destruction path with withdrawal.

```asm
; Source    M   X   Instruction       Interpretation
05:A9A1   8   8   REP #$10          ; Use 16-bit X and Y for this call only.
05:A9A3   8  16   LDX #$00A0
05:A9A6   8  16   LDY #$001C
05:A9A9   8  16   JSL $01804A       ; Pass X = $00A0 and Y = $001C.
05:A9AD   8  16   SEP #$10          ; Restore 8-bit indexes before entering the shared exit.
05:A9AF   8   8   JMP $AA06         ; Jump to the same exit used by withdrawal offset $0A.
```

### 05:A9B2

Repurpose the withdrawal selector as the upper byte of the excursion word.

```asm
; Source    M   X   Instruction       Interpretation
05:A9B2   8   8   REP #$20
05:A9B4  16   8   LDA #$0001
05:A9B7  16   8   STA $3B           ; Write $0001 across +$3B and +$3C, leaving the selector zero.
05:A9B9  16   8   LDA $08
05:A9BB  16   8   STA $1C           ; Save the current Y word as the motion origin.
05:A9BD  16   8   SEP #$20
05:A9BF   8   8   LDA #$01
05:A9C1   8   8   STA $39           ; Initialize a byte step of one.
05:A9C3   8   8   LDA #$08
05:A9C5   8   8   STA $3A           ; Substate $08 updates withdrawal movement.
05:A9C7   8   8   JML $02D636       ; Tail transfer after setup.
```

### 05:A9CB

Increase excursion on odd counter values.

```asm
; Source    M   X   Instruction       Interpretation
05:A9CB   8   8   LDA $09CC
05:A9CE   8   8   BIT #$07
05:A9D0   8   8   BNE $05:A9D4      ; Skip step doubling unless the low three counter bits are zero.
05:A9D2   8   8   ASL $39
05:A9D4   8   8   LSR A             ; Move the original counter parity into carry.
05:A9D5   8   8   REP #$20
05:A9D7  16   8   BCC $05:A9EA      ; Even values take the subtracting path with 16-bit A.
05:A9D9  16   8   LDA $39
05:A9DB  16   8   AND #$00FF        ; Mask out the adjacent substate byte before adding the step.
05:A9DE  16   8   CLC
05:A9DF  16   8   ADC $3B
05:A9E1  16   8   STA $3B           ; Store the enlarged excursion, including its high byte at +$3C.
05:A9E3  16   8   CLC
05:A9E4  16   8   ADC $1C
05:A9E6  16   8   STA $08           ; Set Y to saved origin plus excursion.
05:A9E8  16   8   BRA $05:AA00      ; Skip the exit threshold test on this update.
```

### 05:A9EA

Check the withdrawal limit only on the subtracting half of the motion.

```asm
; Source    M   X   Instruction       Interpretation
05:A9EA  16   8   LDA $1C
05:A9EC  16   8   SEC
05:A9ED  16   8   SBC $3B           ; Subtract the excursion from the saved Y.
05:A9EF  16   8   STA $08           ; Write the resulting Y back to the actor.
05:A9F1  16   8   CLC
05:A9F2  16   8   ADC #$0030
05:A9F5  16   8   CMP $1E60         ; Compare Y plus $30 against $1E60 as unsigned words.
05:A9F8  16   8   BCS $05:AA00      ; Carry set skips advancement, including at equality.
```

### 05:A9FA

Advance withdrawal to the exit state on a strict less-than result.

```asm
; Source    M   X   Instruction       Interpretation
05:A9FA  16   8   SEP #$20          ; Use the byte accumulator for the new substate.
05:A9FC   8   8   LDA #$0A
05:A9FE   8   8   STA $3A           ; Offset $0A selects $05:AA06 in the withdrawal table.
```

### 05:AA00

Normalize accumulator width at the withdrawal join.

```asm
; Source    M   X   Instruction       Interpretation
05:AA00   8   8   SEP #$20          ; SEP forces 8-bit A. Branches from $05:A9E8 and $05:A9F8 arrive with 16-bit A, fallthrough arrives with 8-bit A.
05:AA02   8   8   JML $02D636       ; Tail transfer with the normalized width.
```

### 05:AA06

Record completion on both fortress exits.

```asm
; Source    M   X   Instruction       Interpretation
05:AA06   8   8   JSR $AAD1         ; Call the fortress passage helper before recording completion.
05:AA09   8   8   LDA #$20
05:AA0B   8   8   TSB $1FD8         ; OR $20 into $1FD8, preserving the independent $10 destruction bit.
05:AA0E   8   8   LDA #$81
05:AA10   8   8   TRB $1F5F         ; Clear mask $81 in $1F5F.
05:AA13   8   8   STZ $1F2C         ; Reset $1F2C.
05:AA16   8   8   LDA #$0C
05:AA18   8   8   STA $3A           ; Both substate tables resolve $0C to the same cleanup.
05:AA1A   8   8   LDA #$03
05:AA1C   8   8   STA $1F18         ; Supply $03 at $1F18 before the tail transfer.
05:AA1F   8   8   JML $00B1DC       ; Continue in bank $00.
```

### 05:AA23

Wait at the common cleanup state.

```asm
; Source    M   X   Instruction       Interpretation
05:AA23   8   8   LDA $0040
05:AA26   8   8   BEQ $05:AA29      ; Proceed with cleanup only when $0040 is zero.
05:AA28   8   8   RTL
```

### 05:AA29

Finish the fortress exit.

```asm
; Source    M   X   Instruction       Interpretation
05:AA29   8   8   LDA #$2C
05:AA2B   8   8   JSL $0084BC       ; Pass command $2C to the shared command handler.
05:AA2F   8   8   JSL $04D1EF       ; Call the release helper before removal.
05:AA33   8   8   JML $02D928       ; Remove the pilot through the long tail transfer.
```

### 00:C4AD

Separate direct stage choices from special entries.

```asm
; Source    M   X   Instruction       Interpretation
00:C4AD   8   8   LDX $29
00:C4AF   8   8   LDA $9C0C,X       ; Read a byte indexed by the current selection.
00:C4B2   8   8   BMI $00:C4BE      ; Only entries with bit 7 set take the special branch.
00:C4B4   8   8   STA $1FAE         ; A nonnegative entry directly sets the stage ID.
00:C4B7   8   8   LDA #$01
00:C4B9   8   8   STA $1EBF         ; Mark the direct choice with $01.
00:C4BC   8   8   BRA $00:C4F5      ; Skip the Doppler remapping code.
```

### 00:C4BE

Recognize the $FF entry.

```asm
; Source    M   X   Instruction       Interpretation
00:C4BE   8   8   CMP #$FF
00:C4C0   8   8   BEQ $00:C4CF      ; Only $FF consults the Doppler progression byte.
00:C4C2   8   8   LDA $2B
00:C4C4   8   8   EOR #$FF
00:C4C6   8   8   STA $2B           ; Other negative entries toggle +$2B and return after a command.
00:C4C8   8   8   LDA #$1F
00:C4CA   8   8   JSL $01802B       ; Issue command $1F without choosing a stage on this branch.
00:C4CE   8   8   RTS
```

### 00:C4CF

Handle the exceptional progress range.

```asm
; Source    M   X   Instruction       Interpretation
00:C4CF   8   8   LDA #$FF
00:C4D1   8   8   STA $1EBF         ; Mark the special choice with $FF.
00:C4D4   8   8   LDA $1FAF         ; Read the unsigned progression byte.
00:C4D7   8   8   CMP #$04
00:C4D9   8   8   BCC $00:C4DF      ; Values below four use the additive mapping.
00:C4DB   8   8   LDA #$05          ; For values at least four, load literal stage $05.
00:C4DD   8   8   BRA $00:C4E2      ; Skip the addition.
```

### 00:C4DF

Substitute the Vile-alive stream only for the second Doppler stage.

```asm
; Source    M   X   Instruction       Interpretation
00:C4DF   8   8   CLC
00:C4E0   8   8   ADC #$0A          ; Map indexes 0 through 3 to stage IDs $0A through $0D.
00:C4E2   8   8   STA $1FAE         ; Store the primary ID before testing for a replacement.
00:C4E5   8   8   CMP #$0B
00:C4E7   8   8   BNE $00:C4F5      ; All IDs except $0B skip the Vile bit test.
00:C4E9   8   8   LDA $1FD8
00:C4EC   8   8   BIT #$10          ; Only destruction bit $10 matters. Completion bit $20 is ignored.
00:C4EE   8   8   BNE $00:C4F5      ; A set bit keeps $0B for Volt Kurageil.
00:C4F0   8   8   LDA #$0E
00:C4F2   8   8   STA $1FAE         ; A clear bit substitutes $0E for Vile Mk-II, including a completed retreat.
00:C4F5   8   8   LDA #$0C
00:C4F7   8   8   STA $01           ; Advance the menu state to $0C and clear its two subordinate bytes.
00:C4F9   8   8   STZ $02
00:C4FB   8   8   STZ $03
00:C4FD   8   8   LDA $29
00:C4FF   8   8   STA $1FD6         ; Retain the selected menu index separately from the resolved stage.
00:C502   8   8   LDA #$1D
00:C504   8   8   JSL $01802B       ; Issue command $1D after the selection.
00:C508   8   8   RTS
```

## Sources

- `docs/levels/native-stage-variants.md`
- `docs/bosses/encounters/X3-VileFortress.md`
- `docs/bosses/encounters/X3-VileMkII.md`

## Open questions

- Static branch and operand analysis of the supplied revision. No emulator trace or timing comparison. Incoming direct page and data bank follow the documented object and stage conventions.
- The upstream damage calculation and the initial value of +$3C before INC were not traced. The routine increments the stored byte on a match. It does not unconditionally store one.
- The defeat effects and map changes inside the called routines, other transporter IDs, manual route overrides, imported progress and layer directory selection are outside this trace.
- Withdrawal arithmetic reuses +$3C as a high byte. The range reached under actual counter phase and camera positions has not been measured. The stage-select fallback to $05 is a literal branch, with no claim about its reachability.
