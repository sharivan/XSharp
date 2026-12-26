# X1 — Stage 09 actor $69, two dash thresholds and dust before the movement step

X1 USA v1.0, $88:DF83 at headerless file offset $045F83. Action four can select six after orientation. Action six then reads the player X on a different visit, stores a fixed target 52 pixels beyond that sample in the previously chosen direction, and moves four pixels per update. The earlier distance check and the later one impose different delays on return to action four. Both request a family 1 $31 effect every three visits. This completes the action directory in x1-pool-f793-2e, continuing into x1-shared-88dc97 on return. D is the actor slot, DBR=$86, M8/X8 at the outer entry.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor $69 direct page | +$02 | 1 | Combat action. Four selects and six dashes. | `88:DC8E`, `88:E012`, `88:E04A` |
| Actor $69 direct page | +$03 | 1 | Even substate offset. Zero sets up, two starts moving, four sustains motion. | `88:DF83`, `88:DF97`, `88:DFDC`, `88:E014`, `88:E04C` |
| Actor $69 direct page | +$05 | 2 | Whole X after motion, also copied before motion into successful dust requests. | `88:DFF8`, `88:E02C`, `88:E35C` |
| Actor $69 direct page | +$08 | 2 | Whole Y before the +20 offset. | `88:E353` |
| Actor $69 direct page | +$0C | 1 | Three-visit dust countdown reused for the next decision wait. | `88:DFCD`, `88:DFE5`, `88:DFEE`, `88:DFF0`, `88:E019`, `88:E022`, `88:E024`, `88:E046` |
| Actor $69 direct page | +$0F | 1 | Prior pose marker. Its high bit starts the second animation. | `88:DFD0` |
| Actor $69 direct page | +$11 | 1 | Facing and presentation. Bit six selects the positive velocity. | `88:DFA0`, `88:E347` |
| Actor $69 direct page | +$1A | 2 | Horizontal velocity in signed 8.8 units. | `88:DFAA`, `88:DFB8` |
| Actor $69 direct page | +$20 | 2 | Rectangle pointer into bank $86. | `88:DF9E` |
| Actor $69 direct page | +$34 | 1 | Saved presentation bits for the child. | `88:E349` |
| Actor $69 direct page | +$3C | 2 | Fixed target X sampled during setup. | `88:DFC7`, `88:DFFB`, `88:E02F` |
| Low WRAM | $0000 | 2 | Temporary signed displacement, +52 or -52. | `88:DFAF`, `88:DFBD`, `88:DFC4` |
| Low WRAM | $0BAD | 2 | Player X at target selection. Later motion does not resample it. | `88:DFC0` |
| Small slot selected by X16 | +$00 | 1 | Activation byte. | `88:E33F` |
| Small slot selected by X16 | +$05 | 2 | Actor X before motion. | `88:E35E` |
| Small slot selected by X16 | +$08 | 2 | Actor Y plus twenty. | `88:E359` |
| Small slot selected by X16 | +$0A | 2 | ID $31 and variant zero. | `88:E344`, `88:E34E` |
| Small slot selected by X16 | +$11 | 1 | Current actor flags OR saved palette bits. | `88:E34B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:DD0B` | `58 E0` | `88` | `88:E058` | `88:DC90` | The earlier selector uses the player relation and the low three random bits. |
| `88:DD0D` | `83 DF` | `88` | `88:DF83` | `88:DC90` | Offset six enters the dash. |
| `88:DF89` | `8F DF` | `88` | `88:DF8F` | `88:DF85` | Offset zero sets up the move. |
| `88:DF8B` | `D0 DF` | `88` | `88:DFD0` | `88:DF85` | Offset two applies the first threshold. |
| `88:DF8D` | `19 E0` | `88` | `88:E019` | `88:DF85` | Offset four applies the second threshold. |
| `88:DF9C` | `2A D8` | `86` | `86:D82A` | `88:DF9B` | DBR $86 descriptor for the moving attack. |
| `88:DF92` | `07 8F 84` | encoded | `84:8F07` | `88:DF91` | Begin actor sequence six. |
| `88:DFB3` | `C0 DF` | `88` | `88:DFC0` | `88:DFB2` | Join the target calculation. |
| `88:DFD7` | `07 8F 84` | encoded | `84:8F07` | `88:DFD6` | Begin sequence $10 instead of ticking sequence six. |
| `88:DFDF` | `E5 DF` | `88` | `88:DFE5` | `88:DFDE` | Still use the first distance threshold on this visit. |
| `88:DFE2` | `EA 8E 84` | encoded | `84:8EEA` | `88:DFE1` | Advance the current pose once. |
| `88:DFEA` | `37 E3` | `88` | `88:E337` | `88:DFE9` | Attempt dust at the old X. |
| `88:DFF3` | `3E 82 82` | encoded | `82:823E` | `88:DFF2` | Add velocity to the 24-bit X position with byte A at entry. |
| `88:E00D` | `07 8F 84` | encoded | `84:8F07` | `88:E00C` | Reset sequence zero only on the near path. |
| `88:E01E` | `37 E3` | `88` | `88:E337` | `88:E01D` | Try the same dust helper before translation. |
| `88:E029` | `3E 82 82` | encoded | `82:823E` | `88:E028` | Add the same signed velocity with word A at entry. |
| `88:E041` | `07 8F 84` | encoded | `84:8F07` | `88:E040` | Choose sequence zero. |
| `88:E04F` | `57 E0` | `88` | `88:E057` | `88:E04E` | Skip sequence advancement on the completion visit. |
| `88:E054` | `EA 8E 84` | encoded | `84:8EEA` | `88:E053` | Advance the sustained sequence after moving. |
| `88:E33A` | `D3 82 82` | encoded | `82:82D3` | `88:E339` | Find a free record in $1928..$1CE8 with a stride of 32 bytes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:DC8E

Shared combat caller. Continue into damage handling after either action.

```asm
; Source    M   X   Instruction       Interpretation
88:DC8E   8   8   LDX $02           ; Use an even action offset.
88:DC90   8   8   JSR ($DD07,X)     ; Offset four selects the decision code. Offset six selects the dash.
```

### 88:DF83

Action six. The inner RTS returns here before the outer one returns to the hit gate.

```asm
; Source    M   X   Instruction       Interpretation
88:DF83   8   8   LDX $03           ; Load the even substate.
88:DF85   8   8   JSR ($DF89,X)     ; Call setup, the initial animation or sustained travel.
88:DF88   8   8   RTS               ; Return to the actor HP gate.
```

### 88:DF8F

Substate zero. Use a word for the rectangle, velocity and target. There is no translation yet.

```asm
; Source    M   X   Instruction       Interpretation
88:DF8F   8   8   LDA #$06
88:DF91   8   8   JSL $848F07       ; Begin actor sequence six.
88:DF95   8   8   LDA #$02
88:DF97   8   8   STA $03           ; Select substate two.
88:DF99   8   8   REP #$20
88:DF9B  16   8   LDA #$D82A        ; Read the full dash descriptor pointer.
88:DF9E  16   8   STA $20           ; Replace the ordinary $D820 rectangle with $D82A.
88:DFA0  16   8   LDA $11
88:DFA2  16   8   AND #$0040        ; Keep facing bit six from +$11.
88:DFA5  16   8   BEQ $88:DFB5      ; A clear bit selects the left side.
88:DFA7  16   8   LDA #$0400
88:DFAA  16   8   STA $1A           ; Set signed 8.8 velocity to +4 pixels.
88:DFAC  16   8   LDA #$0034
88:DFAF  16   8   STA $0000         ; Aim 52 pixels past the player X.
88:DFB2  16   8   JMP $DFC0         ; Join the target calculation.
```

### 88:DFB5

Left alternative. Inherit word A and byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
88:DFB5  16   8   LDA #$FC00
88:DFB8  16   8   STA $1A           ; Set velocity to -4 pixels.
88:DFBA  16   8   LDA #$FFCC
88:DFBD  16   8   STA $0000         ; Use signed -52 as the target offset.
```

### 88:DFC0

Read the player after the earlier facing decision.

```asm
; Source    M   X   Instruction       Interpretation
88:DFC0  16   8   LDA $0BAD         ; Read player X once for the whole dash.
88:DFC3  16   8   CLC
88:DFC4  16   8   ADC $0000
88:DFC7  16   8   STA $3C           ; Store the target in the actor record.
88:DFC9  16   8   SEP #$20
88:DFCB   8   8   LDA #$03
88:DFCD   8   8   STA $0C           ; Delay the first dust request by three motion visits.
88:DFCF   8   8   RTS               ; Return in M8/X8.
```

### 88:DFD0

Substate two. Consume the previous marker before advancing the action.

```asm
; Source    M   X   Instruction       Interpretation
88:DFD0   8   8   LDA $0F
88:DFD2   8   8   BPL $88:DFE1      ; A nonnegative marker takes the normal sequence tick.
88:DFD4   8   8   LDA #$10
88:DFD6   8   8   JSL $848F07       ; Begin sequence $10 instead of ticking sequence six.
88:DFDA   8   8   LDA #$04
88:DFDC   8   8   STA $03           ; Select sustained travel for the next visit.
88:DFDE   8   8   JMP $DFE5         ; Still use the first distance threshold on this visit.
```

### 88:DFE1

First motion path. Stop when the local distance after motion is below 16.

```asm
; Source    M   X   Instruction       Interpretation
88:DFE1   8   8   JSL $848EEA       ; Advance the current pose once.
88:DFE5   8   8   LDA $0C
88:DFE7   8   8   BNE $88:DFF0      ; Nonzero skips allocation.
88:DFE9   8   8   JSR $E337         ; Attempt dust at the old X.
88:DFEC   8   8   LDA #$03
88:DFEE   8   8   STA $0C           ; Reload regardless of capacity.
88:DFF0   8   8   DEC $0C           ; The same visit decrements three to two.
88:DFF2   8   8   JSL $82823E       ; Add velocity to the 24-bit X position with byte A at entry.
88:DFF6   8   8   REP #$20
88:DFF8  16   8   LDA $05
88:DFFA  16   8   SEC
88:DFFB  16   8   SBC $3C           ; Subtract the fixed target from the new X.
88:DFFD  16   8   BCS $88:E003      ; C set already gives the distance. Otherwise negate the word.
88:DFFF  16   8   EOR #$FFFF
88:E002  16   8   INC A
88:E003  16   8   CMP #$0010        ; Compare the resulting magnitude against 16.
88:E006  16   8   BPL $88:E016      ; N clear keeps moving. This is a sign test, so the local comparison assumes ordinary room distances.
88:E008  16   8   SEP #$20
88:E00A   8   8   LDA #$00
88:E00C   8   8   JSL $848F07       ; Reset sequence zero only on the near path.
88:E010   8   8   LDA #$04
88:E012   8   8   STA $02           ; Return to the decision without setting a new delay.
88:E014   8   8   STZ $03           ; Clear the substate, including a just-selected four.
```

### 88:E016

Shared return accepts M16 from the branch and M8 from the reset path.

```asm
; Source    M   X   Instruction       Interpretation
88:E016  16   8   SEP #$20          ; Force byte A on both paths.
88:E018   8   8   RTS               ; Return through the inner caller.
```

### 88:E019

Substate four. Use a stricter distance test and set a fresh wait on success.

```asm
; Source    M   X   Instruction       Interpretation
88:E019   8   8   LDA $0C
88:E01B   8   8   BNE $88:E024      ; Nonzero keeps the existing dust timer.
88:E01D   8   8   JSR $E337         ; Try the same dust helper before translation.
88:E020   8   8   LDA #$03
88:E022   8   8   STA $0C
88:E024   8   8   DEC $0C           ; Decrement every visit, including a reload.
88:E026   8   8   REP #$20
88:E028  16   8   JSL $82823E       ; Add the same signed velocity with word A at entry.
88:E02C  16   8   LDA $05
88:E02E  16   8   SEC
88:E02F  16   8   SBC $3C           ; Subtract the original target.
88:E031  16   8   BCS $88:E037      ; C set skips negation.
88:E033  16   8   EOR #$FFFF
88:E036  16   8   INC A
88:E037  16   8   CMP #$000A        ; Compare the magnitude against ten.
88:E03A  16   8   BPL $88:E051      ; Nonnegative difference keeps moving for local coordinates.
88:E03C  16   8   SEP #$20
88:E03E   8   8   LDA #$00
88:E040   8   8   JSL $848F07       ; Choose sequence zero.
88:E044   8   8   LDA #$28
88:E046   8   8   STA $0C           ; Delay the next decision by 40 decrements.
88:E048   8   8   LDA #$04
88:E04A   8   8   STA $02           ; Select action four.
88:E04C   8   8   STZ $03           ; Reset substate.
88:E04E   8   8   JMP $E057         ; Skip sequence advancement on the completion visit.
```

### 88:E051

Far branch. Arrive in M16, then narrow for the sequence tick.

```asm
; Source    M   X   Instruction       Interpretation
88:E051  16   8   SEP #$20
88:E053   8   8   JSL $848EEA       ; Advance the sustained sequence after moving.
```

### 88:E057

Both paths leave in M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
88:E057   8   8   RTS               ; Return through $88:DF88.
```

### 88:E337

Shared $31 creator. The allocator searches for a zero word. Failure still consumes the opportunity.

```asm
; Source    M   X   Instruction       Interpretation
88:E337   8   8   REP #$10          ; Widen indexes for the small-slot pointer.
88:E339   8  16   JSL $8282D3       ; Find a free record in $1928..$1CE8 with a stride of 32 bytes.
88:E33D   8  16   BNE $88:E361      ; Z clear bypasses every child store.
88:E33F   8  16   INC $0000,X       ; Activate the selected record.
88:E342   8  16   LDA #$31
88:E344   8  16   STA $000A,X       ; Store the family 1 ID.
88:E347   8  16   LDA $11
88:E349   8  16   ORA $34           ; OR the saved presentation bits into the current flags.
88:E34B   8  16   STA $0011,X       ; Copy flags. The child normalizes them on its first sweep.
88:E34E   8  16   STZ $000B,X       ; Use variant zero.
88:E351   8  16   REP #$20
88:E353  16  16   LDA $08
88:E355  16  16   CLC
88:E356  16  16   ADC #$0014        ; Add 20 to the actor Y.
88:E359  16  16   STA $0008,X       ; Store only the integer Y. Old fractions survive.
88:E35C  16  16   LDA $05
88:E35E  16  16   STA $0005,X       ; Copy pre-motion X, also without resetting the fraction.
88:E361  16  16   SEP #$30          ; Narrow both registers, including on allocation failure.
88:E363   8   8   RTS               ; Return without retrying.
```

## Sources

- `docs/parity/native-code/x1/x1-pool-f793-2e.md`
- `docs/parity/native-code/x1/x1-pool-f793-2f.md`
- `docs/parity/native-code/x1/x1-shared-88db7e.md`
- `docs/parity/native-code/x1/x1-service-819c0b.md`
- `docs/parity/native-code/x1/x1-service-819e45.md`
- `docs/parity/native-code/x1/x1-shared-879e3f.md`
- `docs/parity/native-code/x1/x1-actor-62.md`
- `tools/parity/test_x1_boss_victory.py`
- `tools/parity/test_x1_fortress_victory.py`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Vile/Vile.cs`
- `tools/parity/test_x1_fortress_dash.py`

## Open questions

- Regression case in test_x1_fortress_dash.py. After the progress-two setup from x1-shared-88dc97, start directly at the action-four decision, keep player Y away from body contact and choose controlled horizontal offsets. For both tested directions, including a tie, the low three bits 2, 3 and 4 choose the dash. Zero chooses the armed jump, one the unarmed jump and 5..7 the other attack. Nonzero $0C16 forces an armed jump before the draw. These observations do not establish an attack distribution in a complete fight.
- At age zero the selector orients the actor. A tie points right. With the player still at X=2864 on age one, target 2916 is 16 pixels away after the age-ten step, so the move continues. A one-pixel retreat before the sample instead gives target 2915. Age ten now ends the move at X=2900 with no remaining delay. The steady tie ends at age 12 with a new wait of 40. At a signed offset of one or two the age-12 distances of nine and ten produce opposite results. The terminal visit retains the movement descriptor. The first decision visit restores $D820.
- The first movement step occurs on age two. With X offset ±128, the stored target is 180 pixels from the initial X. The actor stops after 43 four-pixel steps at age 44. Requests occur every third visit from age five through 44 before the movement step. The synthetic left case extends beyond the starting camera edge. No routing or camera clamp is inferred.
- A single available small slot accepts requests at ages 5 and 32 for the +100 case. The child immediately initializes via $80:F540 and $82:F8FE with flags $44 from $46. At age 29 its negative marker is set, and release at 30 retains Y fraction $40. Reuse at 32 installs the new integer coordinates but retains the fraction. An occupied pool leaves actor timing and position unchanged.
- The $86:D82A record has horizontal offset -16 before facing adjustment, Y offset four and half-extents 12. Against the ordinary $86:BE1D pellet with half-extents four, tests in both directions confirm the first and last accepted centers at forward distances 0 and 32. At distance 16 the accepted vertical interval is -16..16 around Y+4. Neighbors on all four edges miss. Contact paths stop before $84:9D07 if reached. These are CPU receivers, independent of rendered alignment.
- The inspected BaseEngine switch and Vile subclass do not expose this actor’s movement implementation. A managed check should separate the orientation sample from target acquisition, retain the old dust timer on early completion and compare the forward hit region before applying the post-attack damage gate.
