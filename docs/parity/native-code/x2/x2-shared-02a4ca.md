# X2 — Five drive classes and the asymmetric speed limit on descents

Entry `$02:A4CA` at file offset `$0124CA` in the unheadered image. With A and indices eight bits, D selects the vehicle at $0CC8 or a type 3 Road Rider. The bank-$02 dispatch chooses a slope class from +$2E and a direction from bit 6 of +$33. The program uses +$3D as a raw byte offset Y in ten pairs of signed 8.8 limits under DBR $06. An exact positive descent limit still accelerates for one update. An exact negative descent limit clamps before motion. On flat ground both signs integrate before clamping. All branches return by RTS directly to the movement dispatcher.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle or Road Rider D | +$04 | 6 | 16.8 X followed by 16.8 Y. The horizontal-only descent clamp omits the second coordinate. | `02:A4F4`, `02:A52A`, `02:A560`, `02:A596`, `02:A5BF`, `02:A5D1` |
| Vehicle or Road Rider D | +$10 | 1 | Bit 2 is cleared on entry, then set on the four uphill paths. It can be consumed by $02:A381 on the next update. | `02:A4D4`, `02:A502`, `02:A538`, `02:A56E`, `02:A5A4` |
| Vehicle or Road Rider D | +$1A | 2 | Signed horizontal speed in 1/256 pixel units. Descents compare limit minus speed, ascents compare speed minus threshold. | `02:A4EC`, `02:A506`, `02:A522`, `02:A53C`, `02:A5C8`, `02:A5DA` |
| Vehicle or Road Rider D | +$1C | 2 | Upward speed. The two-axis helpers subtract +$1E and then subtract the resulting speed from Y. | `02:A149`, `02:A4FB`, `02:A531` |
| Vehicle or Road Rider D | +$1E | 2 | Unsigned vertical and horizontal acceleration magnitudes. $2000 sets gravity to zero and the lateral step to $20. | `02:A14E`, `02:A5BF`, `02:A5D1` |
| Vehicle or Road Rider D | +$2E | 1 | Surface code. For $00..$3F, inputs 1..2, 3..4, 5..8 and 9..12 select classes 0..3. Other values in that range select class 4. | `02:A4CA` |
| Vehicle or Road Rider D | +$33 | 1 | Bit 6 set means facing right. BIT sets V. Each return leaves X=twice the grade and Y=column. A is scratch and M/X return to 8/8. | `02:A4E3`, `02:A519`, `02:A54F`, `02:A585`, `02:A5BB` |
| Vehicle or Road Rider D | +$3D | 1 | Byte offset Y in all ten limit pairs. Zero for ordinary travel or two for boost. | `02:A339`, `02:A353`, `02:A98F`, `02:A999`, `02:A4D0` |
| Vehicle D=$0CC8 | +$37 | 1 | Copied held-input byte. Bit 7 selects boost. | `02:A33B`, `02:A33D` |
| Low WRAM | $0CD8 | 1 | Vehicle +$10 bit 6 authorizes the rider mirror. | `02:A991`, `02:A994` |
| Low WRAM | $0D05 | 1 | Vehicle +$3D, copied verbatim when authorized. | `02:A996`, `02:A999` |
| Low WRAM | $09CC | 1 | Command cadence uses the low four bits. The separate effect check uses the low three. | `02:A341`, `02:A373` |
| DBR $06 | $B2FC | 40 | Ten pairs in order of use. Ordinary/boosted descent and ascent words alternate by class. Boost magnitudes are all $0600, with the sign of the ordinary word. | `02:A4E9`, `02:A508`, `02:A51F`, `02:A53E`, `02:A555`, `02:A574`, `02:A58B`, `02:A5AA`, `02:A5C5`, `02:A5D7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:A4EA` | `FC B2` | `06` | `06:B2FC` | `02:A4E9` | Class 0 descent pair, indexed by the raw Y displacement. |
| `02:A509` | `00 B3` | `06` | `06:B300` | `02:A508` | Class 0 uphill threshold pair indexed by Y. |
| `02:A4D9` | `E3 A4` | `02` | `02:A4E3` | `02:A4D6` | Raw grade 0, with left descent and right ascent. |
| `02:A520` | `04 B3` | `06` | `06:B304` | `02:A51F` | Class 1 descent pair, indexed by the raw Y displacement. |
| `02:A53F` | `08 B3` | `06` | `06:B308` | `02:A53E` | Class 1 uphill threshold pair indexed by Y. |
| `02:A4DB` | `19 A5` | `02` | `02:A519` | `02:A4D6` | Raw grade 1, with right descent and left ascent. |
| `02:A556` | `0C B3` | `06` | `06:B30C` | `02:A555` | Class 2 descent pair, indexed by the raw Y displacement. |
| `02:A575` | `10 B3` | `06` | `06:B310` | `02:A574` | Class 2 uphill threshold pair indexed by Y. |
| `02:A4DD` | `4F A5` | `02` | `02:A54F` | `02:A4D6` | Raw grade 2, with left descent and right ascent. |
| `02:A58C` | `14 B3` | `06` | `06:B314` | `02:A58B` | Class 3 descent pair, indexed by the raw Y displacement. |
| `02:A5AB` | `18 B3` | `06` | `06:B318` | `02:A5AA` | Class 3 uphill threshold pair indexed by Y. |
| `02:A4DF` | `85 A5` | `02` | `02:A585` | `02:A4D6` | Raw grade 3, with right descent and left ascent. |
| `02:A4E1` | `BB A5` | `02` | `02:A5BB` | `02:A4D6` | Raw grade four uses the flat path. |
| `02:A5C6` | `1C B3` | `06` | `06:B31C` | `02:A5C5` | Negative flat limits, ordinary and boosted. |
| `02:A5D8` | `20 B3` | `06` | `06:B320` | `02:A5D7` | Positive flat limits, ordinary and boosted. |
| `02:A164` | `2C A4` | `02` | `02:A42C` | `02:A163` | Select substate four and rearm its entry latch outside the interval. |
| `02:A169` | `CA A4` | `02` | `02:A4CA` | `02:A168` | Both paths still tail-dispatch to the slope table. |
| `02:A18C` | `CA A4` | `02` | `02:A4CA` | `02:A18B` | Use the vehicle boost column selected at $02:A339. |
| `02:A99C` | `32 A8` | `02` | `02:A832` | `02:A99B` | Attempt the alternate type 1 effect even for a zero column. |
| `02:A99F` | `CA A4` | `02` | `02:A4CA` | `02:A99E` | Tail-dispatch without an intervening return. |
| `02:A34B` | `1E 85 00` | encoded | `00:851E` | `02:A34A` | Issue request $77 on a matching count. |
| `02:A34F` | `32 A8` | `02` | `02:A832` | `02:A34E` | Call the $1F effect entry, whose own phase gate is every eight. |
| `02:A37D` | `1E 85 00` | encoded | `00:851E` | `02:A37C` | Issue request $76 every sixteenth global count. |
| `02:A4CB` | `FA D6 08` | encoded | `08:D6FA` | `02:A4CA` | Use the raw class from $08:D6FA. No direction adjustment at this call. |
| `02:A4F5` | `E3 D9 00` | encoded | `00:D9E3` | `02:A4F4` | Move only X at the clamped speed. Preserve Y and both acceleration bytes. |
| `02:A4FC` | `19 D9 00` | encoded | `00:D919` | `02:A4FB` | Use $00:D919 to subtract the horizontal step, reduce upward speed and then integrate both coordinates. |
| `02:A510` | `19 D9 00` | encoded | `00:D919` | `02:A50F` | Decrease vx, including at equality, before both axis updates. |
| `02:A515` | `3A D9 00` | encoded | `00:D93A` | `02:A514` | Increase vx before integrating both axes. |
| `02:A52B` | `E3 D9 00` | encoded | `00:D9E3` | `02:A52A` | Move only X at the clamped speed. Preserve Y and both acceleration bytes. |
| `02:A532` | `3A D9 00` | encoded | `00:D93A` | `02:A531` | Use $00:D93A to add the horizontal step, reduce upward speed and then integrate both coordinates. |
| `02:A546` | `19 D9 00` | encoded | `00:D919` | `02:A545` | Decrease vx, including at equality, before both axis updates. |
| `02:A54B` | `3A D9 00` | encoded | `00:D93A` | `02:A54A` | Increase vx before integrating both axes. |
| `02:A561` | `E3 D9 00` | encoded | `00:D9E3` | `02:A560` | Move only X at the clamped speed. Preserve Y and both acceleration bytes. |
| `02:A568` | `19 D9 00` | encoded | `00:D919` | `02:A567` | Use $00:D919 to subtract the horizontal step, reduce upward speed and then integrate both coordinates. |
| `02:A57C` | `19 D9 00` | encoded | `00:D919` | `02:A57B` | Decrease vx, including at equality, before both axis updates. |
| `02:A581` | `3A D9 00` | encoded | `00:D93A` | `02:A580` | Increase vx before integrating both axes. |
| `02:A597` | `E3 D9 00` | encoded | `00:D9E3` | `02:A596` | Move only X at the clamped speed. Preserve Y and both acceleration bytes. |
| `02:A59E` | `3A D9 00` | encoded | `00:D93A` | `02:A59D` | Use $00:D93A to add the horizontal step, reduce upward speed and then integrate both coordinates. |
| `02:A5B2` | `19 D9 00` | encoded | `00:D919` | `02:A5B1` | Decrease vx, including at equality, before both axis updates. |
| `02:A5B7` | `3A D9 00` | encoded | `00:D93A` | `02:A5B6` | Increase vx before integrating both axes. |
| `02:A5C0` | `19 D9 00` | encoded | `00:D919` | `02:A5BF` | Subtract horizontal acceleration and integrate first. |
| `02:A5D2` | `3A D9 00` | encoded | `00:D93A` | `02:A5D1` | Add horizontal acceleration and integrate first. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:A13F

Vehicle substate two first initializes motion and returns without integrating.

```asm
; Source    M   X   Instruction       Interpretation
02:A13F   8   8   LDX $03           ; Check the entry latch.
02:A141   8   8   BNE $02:A153      ; Subsequent visits test horizontal speed.
02:A143   8   8   INC $03
02:A145   8   8   REP #$20
02:A147  16   8   STZ $1A           ; Zero both speed words.
02:A149  16   8   STZ $1C
02:A14B  16   8   LDA #$2000        ; Set vertical decrement to zero and horizontal step to $20.
02:A14E  16   8   STA $1E
02:A150  16   8   SEP #$20
02:A152   8   8   RTS
```

### 02:A153

Vehicle substate two also reaches the shared tail. This site precedes the listed ground-drive caller.

```asm
; Source    M   X   Instruction       Interpretation
02:A153   8   8   REP #$21          ; Widen A and clear carry for the biased interval test.
02:A155  16   8   LDA $1A
02:A157  16   8   ADC #$0200
02:A15A  16   8   CMP #$0400        ; Unsigned comparison after adding $0200.
02:A15D  16   8   SEP #$20
02:A15F   8   8   BCC $02:A168      ; Inside [-$0200,$0200), keep this substate and integrate.
02:A161   8   8   LDA #$04
02:A163   8   8   JSR $A42C         ; Select substate four and rearm its entry latch outside the interval.
02:A166   8   8   STZ $30
02:A168   8   8   JMP $A4CA         ; Both paths still tail-dispatch to the slope table.
```

### 02:A18B

Vehicle substate four reaches the same tail after the crest and jump checks.

```asm
; Source    M   X   Instruction       Interpretation
02:A18B   8   8   JMP $A4CA         ; Use the vehicle boost column selected at $02:A339.
```

### 02:A98F

The Road Rider copies the live vehicle column only in the controlled mode.

```asm
; Source    M   X   Instruction       Interpretation
02:A98F   8   8   STZ $3D           ; Set column zero.
02:A991   8   8   BIT $0CD8         ; Absolute $0CD8 aliases vehicle +$10. BIT sets V from bit 6.
02:A994   8   8   BVC $02:A99E      ; Skip both the copy and the alternate effect when V is clear.
02:A996   8   8   LDA $0D05         ; Read vehicle +$3D, without scaling or masking.
02:A999   8   8   STA $3D           ; Store the column for this rider.
02:A99B   8   8   JSR $A832         ; Attempt the alternate type 1 effect even for a zero column.
02:A99E   8   8   JMP $A4CA         ; Tail-dispatch without an intervening return.
```

### 02:A339

Vehicle boost is evaluated before the crest. It can also request a second effect in the same update.

```asm
; Source    M   X   Instruction       Interpretation
02:A339   8   8   STZ $3D           ; Start with the ordinary column.
02:A33B   8   8   LDA $37           ; Test bit 7 of the copied held-input low byte.
02:A33D   8   8   BIT #$80
02:A33F   8   8   BEQ $02:A373      ; The clear path stays in column zero.
02:A341   8   8   LDA $09CC
02:A344   8   8   AND #$0F          ; Command cadence is every sixteenth global count.
02:A346   8   8   BNE $02:A34E
02:A348   8   8   LDA #$77
02:A34A   8   8   JSL $00851E       ; Issue request $77 on a matching count.
02:A34E   8   8   JSR $A832         ; Call the $1F effect entry, whose own phase gate is every eight.
02:A351   8   8   LDA #$02
02:A353   8   8   STA $3D           ; Select byte offset two before the speed test.
02:A355   8   8   REP #$21          ; Use word A and clear carry before biasing the signed value.
02:A357  16   8   LDA $1A
02:A359  16   8   ADC #$0600
02:A35C  16   8   CMP #$0C00
02:A35F  16   8   BCS $02:A370      ; Outside [-$0600,$0600), skip the extra adjustment. The selected column survives.
02:A361  16   8   LDA #$0080
02:A364  16   8   BIT $32           ; Word BIT exposes the facing in bit 6 of +$33.
02:A366  16   8   BVS $02:A36B      ; Right adds $80 subpixels. Left adds minus $80.
02:A368  16   8   LDA #$FF80
02:A36B  16   8   CLC
02:A36C  16   8   ADC $1A
02:A36E  16   8   STA $1A           ; Store the new speed without integrating yet.
02:A370  16   8   SEP #$20
02:A372   8   8   RTS
```

### 02:A373

Vehicle ordinary column.

```asm
; Source    M   X   Instruction       Interpretation
02:A373   8   8   LDA $09CC         ; The ordinary command uses the same phase.
02:A376   8   8   AND #$0F
02:A378   8   8   BNE $02:A380
02:A37A   8   8   LDA #$76
02:A37C   8   8   JSL $00851E       ; Issue request $76 every sixteenth global count.
02:A380   8   8   RTS
```

### 02:A4CA

Select a handler in PBR $02 and clear the previous uphill latch before the new direction test.

```asm
; Source    M   X   Instruction       Interpretation
02:A4CA   8   8   JSL $08D6FA       ; Use the raw class from $08:D6FA. No direction adjustment at this call.
02:A4CE   8   8   ASL A             ; Double to a byte offset in a five-word directory.
02:A4CF   8   8   TAX
02:A4D0   8   8   LDY $3D           ; Y is already a byte displacement into a pair of 16-bit values.
02:A4D2   8   8   LDA #$04
02:A4D4   8   8   TRB $10           ; Clear only the previous bit 2. The uphill handlers set it again.
02:A4D6   8   8   JMP ($A4D9,X)     ; No return address is pushed. Each leaf returns to the original dispatcher.
```

### 02:A4E3

Class 0, left descent with ordinary limit -$0480.

```asm
; Source    M   X   Instruction       Interpretation
02:A4E3   8   8   BIT $33           ; Test the facing bit, independently of the sign of vx.
02:A4E5   8   8   BVS $02:A500      ; Facing right uses the uphill threshold.
02:A4E7   8   8   REP #$20
02:A4E9  16   8   LDA $B2FC,Y       ; Fetch the left descent limit in the selected column.
02:A4EC  16   8   CMP $1A           ; Compute limit minus vx for N, Z and C.
02:A4EE  16   8   BMI $02:A4F9      ; Only N set enters the decreasing-speed path. Equality clamps.
02:A4F0  16   8   STA $1A           ; Install the limit before displacement.
02:A4F2  16   8   SEP #$20
02:A4F4   8   8   JSL $00D9E3       ; Move only X at the clamped speed. Preserve Y and both acceleration bytes.
02:A4F8   8   8   RTS
```

### 02:A4F9

Class 0 descent without a clamp.

```asm
; Source    M   X   Instruction       Interpretation
02:A4F9  16   8   SEP #$20          ; The branch enters with word A. Restore byte mode before the call.
02:A4FB   8   8   JSL $00D919       ; Use $00:D919 to subtract the horizontal step, reduce upward speed and then integrate both coordinates.
02:A4FF   8   8   RTS
```

### 02:A500

Class 0, right ascent with ordinary threshold +$0380.

```asm
; Source    M   X   Instruction       Interpretation
02:A500   8   8   LDA #$04
02:A502   8   8   TSB $10           ; Mark the uphill branch for a possible crest on the next visit.
02:A504   8   8   REP #$20
02:A506  16   8   LDA $1A           ; Read vx first. This reverses the comparison order used on descent.
02:A508  16   8   CMP $B300,Y       ; Use N from vx minus the signed threshold.
02:A50B  16   8   SEP #$20
02:A50D   8   8   BMI $02:A514      ; When N is set, increase vx.
02:A50F   8   8   JSL $00D919       ; Decrease vx, including at equality, before both axis updates.
02:A513   8   8   RTS
```

### 02:A514

Class 0 uphill correction with N set.

```asm
; Source    M   X   Instruction       Interpretation
02:A514   8   8   JSL $00D93A       ; Increase vx before integrating both axes.
02:A518   8   8   RTS
```

### 02:A519

Class 1, right descent with ordinary limit +$0480.

```asm
; Source    M   X   Instruction       Interpretation
02:A519   8   8   BIT $33           ; Test the facing bit, independently of the sign of vx.
02:A51B   8   8   BVC $02:A536      ; Facing left uses the uphill threshold.
02:A51D   8   8   REP #$20
02:A51F  16   8   LDA $B304,Y       ; Fetch the right descent limit in the selected column.
02:A522  16   8   CMP $1A           ; Compute limit minus vx for N, Z and C.
02:A524  16   8   BPL $02:A52F      ; N clear includes equality. Take the increasing-speed path.
02:A526  16   8   STA $1A           ; Install the limit before displacement.
02:A528  16   8   SEP #$20
02:A52A   8   8   JSL $00D9E3       ; Move only X at the clamped speed. Preserve Y and both acceleration bytes.
02:A52E   8   8   RTS
```

### 02:A52F

Class 1 descent without a clamp.

```asm
; Source    M   X   Instruction       Interpretation
02:A52F  16   8   SEP #$20          ; The branch enters with word A. Restore byte mode before the call.
02:A531   8   8   JSL $00D93A       ; Use $00:D93A to add the horizontal step, reduce upward speed and then integrate both coordinates.
02:A535   8   8   RTS
```

### 02:A536

Class 1, left ascent with ordinary threshold -$0380.

```asm
; Source    M   X   Instruction       Interpretation
02:A536   8   8   LDA #$04
02:A538   8   8   TSB $10           ; Mark the uphill branch for a possible crest on the next visit.
02:A53A   8   8   REP #$20
02:A53C  16   8   LDA $1A           ; Read vx first. This reverses the comparison order used on descent.
02:A53E  16   8   CMP $B308,Y       ; Use N from vx minus the signed threshold.
02:A541  16   8   SEP #$20
02:A543   8   8   BMI $02:A54A      ; When N is set, increase vx.
02:A545   8   8   JSL $00D919       ; Decrease vx, including at equality, before both axis updates.
02:A549   8   8   RTS
```

### 02:A54A

Class 1 uphill correction with N set.

```asm
; Source    M   X   Instruction       Interpretation
02:A54A   8   8   JSL $00D93A       ; Increase vx before integrating both axes.
02:A54E   8   8   RTS
```

### 02:A54F

Class 2, left descent with ordinary limit -$0440.

```asm
; Source    M   X   Instruction       Interpretation
02:A54F   8   8   BIT $33           ; Test the facing bit, independently of the sign of vx.
02:A551   8   8   BVS $02:A56C      ; Facing right uses the uphill threshold.
02:A553   8   8   REP #$20
02:A555  16   8   LDA $B30C,Y       ; Fetch the left descent limit in the selected column.
02:A558  16   8   CMP $1A           ; Compute limit minus vx for N, Z and C.
02:A55A  16   8   BMI $02:A565      ; Only N set enters the decreasing-speed path. Equality clamps.
02:A55C  16   8   STA $1A           ; Install the limit before displacement.
02:A55E  16   8   SEP #$20
02:A560   8   8   JSL $00D9E3       ; Move only X at the clamped speed. Preserve Y and both acceleration bytes.
02:A564   8   8   RTS
```

### 02:A565

Class 2 descent without a clamp.

```asm
; Source    M   X   Instruction       Interpretation
02:A565  16   8   SEP #$20          ; The branch enters with word A. Restore byte mode before the call.
02:A567   8   8   JSL $00D919       ; Use $00:D919 to subtract the horizontal step, reduce upward speed and then integrate both coordinates.
02:A56B   8   8   RTS
```

### 02:A56C

Class 2, right ascent with ordinary threshold +$03C0.

```asm
; Source    M   X   Instruction       Interpretation
02:A56C   8   8   LDA #$04
02:A56E   8   8   TSB $10           ; Mark the uphill branch for a possible crest on the next visit.
02:A570   8   8   REP #$20
02:A572  16   8   LDA $1A           ; Read vx first. This reverses the comparison order used on descent.
02:A574  16   8   CMP $B310,Y       ; Use N from vx minus the signed threshold.
02:A577  16   8   SEP #$20
02:A579   8   8   BMI $02:A580      ; When N is set, increase vx.
02:A57B   8   8   JSL $00D919       ; Decrease vx, including at equality, before both axis updates.
02:A57F   8   8   RTS
```

### 02:A580

Class 2 uphill correction with N set.

```asm
; Source    M   X   Instruction       Interpretation
02:A580   8   8   JSL $00D93A       ; Increase vx before integrating both axes.
02:A584   8   8   RTS
```

### 02:A585

Class 3, right descent with ordinary limit +$0440.

```asm
; Source    M   X   Instruction       Interpretation
02:A585   8   8   BIT $33           ; Test the facing bit, independently of the sign of vx.
02:A587   8   8   BVC $02:A5A2      ; Facing left uses the uphill threshold.
02:A589   8   8   REP #$20
02:A58B  16   8   LDA $B314,Y       ; Fetch the right descent limit in the selected column.
02:A58E  16   8   CMP $1A           ; Compute limit minus vx for N, Z and C.
02:A590  16   8   BPL $02:A59B      ; N clear includes equality. Take the increasing-speed path.
02:A592  16   8   STA $1A           ; Install the limit before displacement.
02:A594  16   8   SEP #$20
02:A596   8   8   JSL $00D9E3       ; Move only X at the clamped speed. Preserve Y and both acceleration bytes.
02:A59A   8   8   RTS
```

### 02:A59B

Class 3 descent without a clamp.

```asm
; Source    M   X   Instruction       Interpretation
02:A59B  16   8   SEP #$20          ; The branch enters with word A. Restore byte mode before the call.
02:A59D   8   8   JSL $00D93A       ; Use $00:D93A to add the horizontal step, reduce upward speed and then integrate both coordinates.
02:A5A1   8   8   RTS
```

### 02:A5A2

Class 3, left ascent with ordinary threshold -$03C0.

```asm
; Source    M   X   Instruction       Interpretation
02:A5A2   8   8   LDA #$04
02:A5A4   8   8   TSB $10           ; Mark the uphill branch for a possible crest on the next visit.
02:A5A6   8   8   REP #$20
02:A5A8  16   8   LDA $1A           ; Read vx first. This reverses the comparison order used on descent.
02:A5AA  16   8   CMP $B318,Y       ; Use N from vx minus the signed threshold.
02:A5AD  16   8   SEP #$20
02:A5AF   8   8   BMI $02:A5B6      ; When N is set, increase vx.
02:A5B1   8   8   JSL $00D919       ; Decrease vx, including at equality, before both axis updates.
02:A5B5   8   8   RTS
```

### 02:A5B6

Class 3 uphill correction with N set.

```asm
; Source    M   X   Instruction       Interpretation
02:A5B6   8   8   JSL $00D93A       ; Increase vx before integrating both axes.
02:A5BA   8   8   RTS
```

### 02:A5BB

Class four, left. Displacement uses the accelerated speed, even if it is then limited.

```asm
; Source    M   X   Instruction       Interpretation
02:A5BB   8   8   BIT $33           ; The flag set by BIT selects direction without checking the sign of vx.
02:A5BD   8   8   BVS $02:A5D1      ; Right uses the positive limit.
02:A5BF   8   8   JSL $00D919       ; Subtract horizontal acceleration and integrate first.
02:A5C3   8   8   REP #$20
02:A5C5  16   8   LDA $B31C,Y       ; Read the negative flat limit.
02:A5C8  16   8   CMP $1A
02:A5CA  16   8   BMI $02:A5CE      ; Skip the store if limit minus vx has bit 15 set.
02:A5CC  16   8   STA $1A           ; Clamp the stored speed after movement.
02:A5CE  16   8   SEP #$20
02:A5D0   8   8   RTS
```

### 02:A5D1

Class four, right. A control case is +$0400 moving +$0420 before ending at +$0400.

```asm
; Source    M   X   Instruction       Interpretation
02:A5D1   8   8   JSL $00D93A       ; Add horizontal acceleration and integrate first.
02:A5D5   8   8   REP #$20
02:A5D7  16   8   LDA $B320,Y       ; Read the positive flat limit.
02:A5DA  16   8   CMP $1A
02:A5DC  16   8   BPL $02:A5E0      ; An equal value or a lower speed in the ordinary range needs no write.
02:A5DE  16   8   STA $1A           ; Replace only the stored velocity.
02:A5E0  16   8   SEP #$20
02:A5E2   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-road-rider.md`
- `docs/parity/native-code/x2/x2-pool-f90d-24.md`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/enemies/native/review/X2-RoadRider.md`
- `XSharp.Enemies.X2/Enemies/Functional/RoadRiderMotion.cs`
- `XSharp.Tests/X2RoadRiderReviewTests.cs`
- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-air-dash.md`
- `tools/parity/test_x2_shared_queue.py`

## Open questions

- The downhill condition `sign * horizontal >= limit` in RoadRiderMotion.Drive clamps both signs at equality. Native grades 1 and 3 use BPL on limit minus velocity. At +$0480 or +$0440, with +$1F=$20, the right-facing step moves and stores +$04A0 or +$0460. The next equal-grade visit clamps before motion unless a caller changes the speed first. The negative limits do clamp at equality. Existing flat-surface checks do not exercise this asymmetry.
- Check all five classes, both directions and both offsets ($00 normal, $02 boost) one subpixel below, exactly on and one above each limit. Compare both position and stored speed. A forced nonzero upward speed distinguishes the horizontal-only clamp from the two-axis paths. This does not establish which synthetic combinations occur in a stage.
- All decisions use the N bit of wrapped 16-bit subtraction, without a signed overflow correction. Interpret the inequalities below in the ordinary controller range. Invalid +$3D values and special material codes have no dedicated guard here. Under the reviewed DBR, bit 6 of $0CD8 permits the rider to copy $0D05 directly from vehicle +$3D. RoadRiderMotion has no mounted-speed column or vehicle input in the inspected path.
