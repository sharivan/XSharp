# X3 — Stage $0C sequence and mirrored movement

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The only type 0 ID $12 event is #57 in stage $0C at (2688,1392), parameter zero. The entry at $3C:FA2A in stream $3C:F878 matches events/native.json in 12.xlevel. Type 3 ID $48 at the same X and Y 1152 is a separate Dr. Doppler record. This handler first replaces the event coordinates with a camera-relative anchor. Three further actors reuse its ID with parameters 1, 2 and 3. Their six-step controllers pair arrivals and exits with opposite-moving helper slots. Model countdowns separately from the global busy flag and the per-slot submission gate.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 0 ID $12 direct page | +$00 | 1 | Occupancy and sign. The alternate pass dispatches only negative occupied records. New actors increment a free record to 1. | `80:DAA8`, `80:DACA`, `80:DACE`, `03:BECE` |
| Type 0 ID $12 direct page | +$01 | 1 | Outer mode 0 initializes and selects 2. No local reset. | `03:BD80`, `03:BDB6` |
| Type 0 ID $12 direct page | +$02 | 1 | Twice the parameter. Indexes a four-word action table. | `03:BDBB`, `03:BDBF` |
| Type 0 ID $12 direct page | +$03 | 1 | Even step from 0 to $14 on the main actor or 0 to $0A on each secondary. Advances by paired byte increments. | `03:BDBD`, `03:BDCC`, `03:BDEB`, `03:BEDF`, `03:BEF0`, `03:BF01`, `03:BFDF`, `03:C013` |
| Type 0 ID $12 direct page | +$05 | 2 | Integer X. Main uses a camera anchor and horizontal secondary actors clamp to their individual targets. | `03:BE02`, `03:BF3D`, `03:BF92`, `03:BFC9`, `03:BFCF` |
| Type 0 ID $12 direct page | +$08 | 2 | Integer Y. Vertical secondary starts 256 above the target and clamps after crossing. | `03:BE0B`, `03:BF34`, `03:BF9B`, `03:BFD3`, `03:BFD9` |
| Type 0 ID $12 direct page | +$0A | 1 | Type 0 local ID. Copied from the main actor to every sibling. | `80:DB00`, `03:BED1`, `03:BED3` |
| Type 0 ID $12 direct page | +$0B | 1 | Parameter 0 is placed, 1 and 2 enter horizontally and 3 vertically. Also indexes attribute and tick tables. | `03:BD93`, `03:BDB8`, `03:BED9`, `03:C0DB` |
| Type 0 ID $12 direct page | +$0E | 1 | Submission flag. Dispatcher clears bit 7. Exit action uses the remaining value before any fresh submission. | `80:DAFE`, `03:C036`, `03:C038` |
| Type 0 ID $12 direct page | +$0F | 1 | A nonzero sequence control byte independently allows the tick at the common tail. | `03:C0E6`, `03:C0E8`, `03:C0EA` |
| Type 0 ID $12 direct page | +$11 | 1 | Attribute base plus parameter increment. Main clears bit 6. Secondary actors set it after creating their first linked records. | `03:BD9E`, `03:BDF1`, `03:BF54`, `03:BFB2`, `03:C0A2` |
| Type 0 ID $12 direct page | +$12 | 1 | Submission class 4 on all four type 0 actors. | `03:BDA2` |
| Type 0 ID $12 direct page | +$16 | 1 | Assembly $AC for all variants. | `03:BDB2` |
| Type 0 ID $12 direct page | +$18 | 1 | Resource from long slot $7F:82D5. | `03:BD8D`, `03:BD91` |
| Type 0 ID $12 direct page | +$1A | 2 | Signed horizontal speed in 1/256 pixel units. -2048 on horizontal entry, zero on vertical entry. Only the high byte reverses at departure. | `03:BF25`, `03:BF67`, `03:BF81`, `03:C005`, `03:C00A`, `03:C0B3` |
| Type 0 ID $12 direct page | +$1C | 2 | Signed upward speed in 1/256 pixel units. -2048 on vertical entry. Reversal negates the high byte only. | `03:BF23`, `03:BF69`, `03:BF83`, `03:C00C`, `03:C011`, `03:C0BC` |
| Type 0 ID $12 direct page | +$1E | 2 | Direct page of a linked type 1 helper. Used for both integrator swaps and phase writes. Neither a failed allocation nor arrival clears the pointer here. | `03:BFBF`, `03:C02C`, `03:C044`, `03:C0B1` |
| Type 0 ID $12 direct page | +$20 | 2 | Integer X target set from camera left plus 112, 48 or 96 for parameters 1, 2 and 3. | `03:BF3F`, `03:BF72`, `03:BF8C`, `03:BFC7` |
| Type 0 ID $12 direct page | +$2B | 2 | Integer Y target set from camera top plus 160. | `03:BF2E`, `03:BF9D`, `03:BFD1` |
| Type 0 ID $12 direct page | +$2D | 1 | Predecrement byte count. Main arms three 180-count intervals and three 120-count intervals. The secondary controllers each use one 60-count hold. | `03:BDE9`, `03:BE10`, `03:BE32`, `03:BE44`, `03:BE68`, `03:BE86`, `03:BEA7`, `03:BEAD`, `03:BFFC`, `03:C001` |
| Type 0 ID $12 direct page | +$2E | 1 | Helper lifetime signal. Increment on allocation, clear on arrival or departure release. The linked record dereferences this byte each active call. | `03:BFDD`, `03:C03A`, `03:C08D`, `03:C0AB`, `02:F430` |
| Linked slot at X | +$02 | 1 | Type 1 action $1E preserved through its own initialization. | `03:C09F`, `02:F2A7` |
| Linked slot at X | +$03 | 1 | Current $09CB bit 0. Nonzero permits linked submission. | `03:C04B`, `02:F44D` |
| Linked slot at X | +$0B | 1 | Parameter $1D through $1F selects a four-byte row and is cleared. May receive a later sequence override. | `03:C09A`, `02:F269`, `02:F26B`, `02:F43B` |
| Linked slot at X | +$0C | 2 | Absolute low WRAM address of the owning actor signal byte. | `03:C0AE`, `02:F42E` |
| Linked slot at X | +$1A | 2 | Two-byte negation of actor VX, producing a mirror approach and departure. | `03:C0B3`, `03:C0B9` |
| Linked slot at X | +$1C | 2 | Two-byte negation of actor VY. | `03:C0BC`, `03:C0C2` |
| Type 1 request slot at X | +$06 | 1 | Request selector $3F, $0F, $10 or $11 set only on successful allocation. | `02:FCB1`, `02:FD02`, `02:FD05` |
| WRAM bank $7E | $1F3F | 1 | Bit 7 gates the main waits and both stages of each secondary handshake. Request allocation sets it only on success. Bit 0 clears on both exits. | `02:FCE7`, `02:FD0C`, `02:FB52`, `03:BE27`, `03:BE5D`, `03:BE7B`, `03:BE9C`, `03:BFE5`, `03:BFF1` |
| WRAM bank $7E | $1F36 | 1 | Final $FF signal. Several bank-zero consumers inspect its sign. This path does not identify which one runs. | `03:BEB3` |
| WRAM bank $7E | $1F50 | 1 | Selector compared to the four-byte table at $03:C0F2 while $1F51 is zero. | `03:C0D6`, `03:C0DD`, `03:C0E0` |
| WRAM bank $7E | $1F28 | 1 | Dispatch loop selection. Both $30-stride loops can switch for the next slot during a pass. | `80:DAAF`, `80:DADD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F4BF` | `13 F5` | `80` | `80:F513` | `80:DB04` | Type 0 ID $12, offset $24 in $80:F49B. |
| `80:F514` | `80 BD 03` | encoded | `03:BD80` | `80:F513` | Shared entry for placed actor and dynamically created siblings. |
| `03:BD85` | `8D BD` | `03` | `03:BD8D` | `03:BD82` | Even offset $00 selects setup. |
| `03:BD87` | `BF BD` | `03` | `03:BDBF` | `03:BD82` | Even offset $02 selects active dispatch. |
| `03:BDC4` | `CC BD` | `03` | `03:BDCC` | `03:BDC1` | Even offset $00 selects the main sequence. |
| `03:BDC6` | `DF BE` | `03` | `03:BEDF` | `03:BDC1` | Even offset $02 selects horizontal actor 1. |
| `03:BDC8` | `F0 BE` | `03` | `03:BEF0` | `03:BDC1` | Even offset $04 selects horizontal actor 2. |
| `03:BDCA` | `01 BF` | `03` | `03:BF01` | `03:BDC1` | Even offset $06 selects vertical actor 3. |
| `03:BDD1` | `E7 BD` | `03` | `03:BDE7` | `03:BDCE` | Even offset $00 selects positioning. |
| `03:BDD3` | `10 BE` | `03` | `03:BE10` | `03:BDCE` | Even offset $02 selects request $3F. |
| `03:BDD5` | `27 BE` | `03` | `03:BE27` | `03:BDCE` | Even offset $04 selects the first spawn gate. |
| `03:BDD7` | `3A BE` | `03` | `03:BE3A` | `03:BDCE` | Even offset $06 selects the second spawn delay. |
| `03:BDD9` | `4C BE` | `03` | `03:BE4C` | `03:BDCE` | Even offset $08 selects request $0F. |
| `03:BDDB` | `5D BE` | `03` | `03:BE5D` | `03:BDCE` | Even offset $0A selects the first short hold setup. |
| `03:BDDD` | `6D BE` | `03` | `03:BE6D` | `03:BDCE` | Even offset $0C selects the vertical actor delay. |
| `03:BDDF` | `7B BE` | `03` | `03:BE7B` | `03:BDCE` | Even offset $0E selects the second short hold setup. |
| `03:BDE1` | `8B BE` | `03` | `03:BE8B` | `03:BDCE` | Even offset $10 selects request $11. |
| `03:BDE3` | `9C BE` | `03` | `03:BE9C` | `03:BDCE` | Even offset $12 selects the last hold setup. |
| `03:BDE5` | `AD BE` | `03` | `03:BEAD` | `03:BDCE` | Even offset $14 selects the finish signal. |
| `03:BEE4` | `76 BF` | `03` | `03:BF76` | `03:BEE1` | Even offset $00 selects the horizontal 1 start. |
| `03:BEE6` | `B8 BF` | `03` | `03:BFB8` | `03:BEE1` | Even offset $02 selects approach. |
| `03:BEE8` | `E5 BF` | `03` | `03:BFE5` | `03:BEE1` | Even offset $04 selects wait for busy. |
| `03:BEEA` | `F1 BF` | `03` | `03:BFF1` | `03:BEE1` | Even offset $06 selects wait for clear. |
| `03:BEEC` | `01 C0` | `03` | `03:C001` | `03:BEE1` | Even offset $08 selects hold then reverse. |
| `03:BEEE` | `25 C0` | `03` | `03:C025` | `03:BEE1` | Even offset $0A selects exit. |
| `03:BEF5` | `5C BF` | `03` | `03:BF5C` | `03:BEF2` | Even offset $00 selects the horizontal 2 start. |
| `03:BEF7` | `B8 BF` | `03` | `03:BFB8` | `03:BEF2` | Even offset $02 selects approach. |
| `03:BEF9` | `E5 BF` | `03` | `03:BFE5` | `03:BEF2` | Even offset $04 selects wait for busy. |
| `03:BEFB` | `F1 BF` | `03` | `03:BFF1` | `03:BEF2` | Even offset $06 selects wait for clear. |
| `03:BEFD` | `01 C0` | `03` | `03:C001` | `03:BEF2` | Even offset $08 selects hold then reverse. |
| `03:BEFF` | `25 C0` | `03` | `03:C025` | `03:BEF2` | Even offset $0A selects exit. |
| `03:BF06` | `12 BF` | `03` | `03:BF12` | `03:BF03` | Even offset $00 selects the vertical 3 start. |
| `03:BF08` | `B8 BF` | `03` | `03:BFB8` | `03:BF03` | Even offset $02 selects approach. |
| `03:BF0A` | `E5 BF` | `03` | `03:BFE5` | `03:BF03` | Even offset $04 selects wait for busy. |
| `03:BF0C` | `F1 BF` | `03` | `03:BFF1` | `03:BF03` | Even offset $06 selects wait for clear. |
| `03:BF0E` | `01 C0` | `03` | `03:C001` | `03:BF03` | Even offset $08 selects hold then reverse. |
| `03:BF10` | `25 C0` | `03` | `03:C025` | `03:BF03` | Even offset $0A selects exit. |
| `80:F547` | `FF F5` | `80` | `80:F5FF` | `80:DB1B` | Type 1 ID $10 occupies offset $20. |
| `80:F600` | `63 F2 02` | encoded | `02:F263` | `80:F5FF` | Shared helper that interprets the parameter and action. |
| `80:F57B` | `77 F6` | `80` | `80:F677` | `80:DB1B` | Type 1 ID $2A occupies offset $54. |
| `80:F678` | `E3 F9 02` | encoded | `02:F9E3` | `80:F677` | Request controller with a separate active action table. |
| `02:F2CA` | `2A F4` | `02` | `02:F42A` | `02:F2A9` | Action $1E indexes the word at $02:F2AC + $1E. |
| `02:FAEC` | `26 FB` | `02` | `02:FB26` | `02:FAE5` | Active step 4 includes the request completion gate. |
| `03:BE1B` | `B1 FC 02` | encoded | `02:FCB1` | `03:BE1A` | Request $3F. |
| `03:BE57` | `B1 FC 02` | encoded | `02:FCB1` | `03:BE56` | Request $0F. |
| `03:BE96` | `B1 FC 02` | encoded | `02:FCB1` | `03:BE95` | Request $11. |
| `03:BF15` | `B1 FC 02` | encoded | `02:FCB1` | `03:BF14` | Vertical actor request $10. |
| `03:BEC9` | `3F D8 02` | encoded | `02:D83F` | `03:BEC8` | Reserve a $30-byte sibling. |
| `03:BFBB` | `8E D7 02` | encoded | `02:D78E` | `03:BFBA` | Move the actor. |
| `03:BFC3` | `8E D7 02` | encoded | `02:D78E` | `03:BFC2` | Move the linked record with swapped D. |
| `03:C088` | `59 D8 02` | encoded | `02:D859` | `03:C087` | Reserve a $20-byte helper. |
| `03:C0EB` | `4A B9 04` | encoded | `04:B94A` | `03:C0EA` | Advance the sequence. |
| `03:C0EF` | `36 D6 02` | encoded | `02:D636` | `03:C0EE` | Submit within camera bounds. |
| `03:C03D` | `28 D9 02` | encoded | `02:D928` | `03:C03C` | Release the departing actor. |
| `03:BE35` | `B9 BE` | `03` | `03:BEB9` | `03:BE34` | Try actor 1. |
| `03:BE47` | `BD BE` | `03` | `03:BEBD` | `03:BE46` | Try actor 2. |
| `03:BE76` | `C1 BE` | `03` | `03:BEC1` | `03:BE75` | Try actor 3. |
| `03:BF4E` | `67 C0` | `03` | `03:C067` | `03:BF4D` | Seed vertical counterpart. |
| `03:BFAC` | `55 C0` | `03` | `03:C055` | `03:BFAB` | Seed horizontal counterpart. |
| `03:C020` | `79 C0` | `03` | `03:C079` | `03:C01F` | Seed departure counterpart. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DAF0

Select a type 0 handler.

```asm
; Source    M   X   Instruction       Interpretation
80:DAF0   8   8   REP #$20
80:DAF2  16   8   LDA $05
80:DAF4  16   8   STA $22           ; Save the previous integer position. Entry $DAFA bypasses this snapshot.
80:DAF6  16   8   LDA $08
80:DAF8  16   8   STA $24
80:DAFA  16   8   SEP #$20
80:DAFC   8   8   LDA #$80
80:DAFE   8   8   TRB $0E           ; Clear submission bit 7.
80:DB00   8   8   LDA $0A
80:DB02   8   8   ASL A
80:DB03   8   8   TAX
80:DB04   8   8   JMP ($F49B,X)     ; Double the ID with byte indexes and jump via a word in the program bank.
```

### 80:F513

Enter bank $03.

```asm
; Source    M   X   Instruction       Interpretation
80:F513   8   8   JSL $03BD80       ; The long call returns through the local RTS.
80:F517   8   8   RTS
```

### 03:BD80

Dispatch the outer mode.

```asm
; Source    M   X   Instruction       Interpretation
03:BD80   8   8   LDX $01
03:BD82   8   8   JMP ($BD85,X)     ; The byte offset selects a word in program bank $03.
```

### 03:BD8D

Set up one of four variants.

```asm
; Source    M   X   Instruction       Interpretation
03:BD8D   8   8   LDA $7F82D5
03:BD91   8   8   STA $18           ; Copy resource slot $D5.
03:BD93   8   8   LDX $0B
03:BD95   8   8   LDA $03BD89,X     ; Read the attribute increment for parameters 0 to 3. Values are 0, 4, 6 and 2.
03:BD99   8   8   CLC
03:BD9A   8   8   ADC $7F83D5
03:BD9E   8   8   STA $11           ; Add modulo 256 to the attribute base at $7F:83D5.
03:BDA0   8   8   LDA #$04
03:BDA2   8   8   STA $12           ; Select submission class 4.
03:BDA4   8   8   REP #$30
03:BDA6  16  16   LDA $0B
03:BDA8  16  16   AND #$00FF
03:BDAB  16  16   ASL A
03:BDAC  16  16   ASL A
03:BDAD  16  16   TAX               ; The scaled parameter in X is overwritten at $BDBF before any indexed load.
03:BDAE  16  16   SEP #$30
03:BDB0   8   8   LDA #$AC
03:BDB2   8   8   STA $16           ; Select assembly $AC.
03:BDB4   8   8   LDA #$02
03:BDB6   8   8   STA $01           ; Enter mode 2.
03:BDB8   8   8   LDA $0B
03:BDBA   8   8   ASL A
03:BDBB   8   8   STA $02           ; Double the original parameter for the action offset. No range check.
03:BDBD   8   8   STZ $03           ; Start the inner sequence at zero and fall through.
```

### 03:BDBF

Select the main or a secondary sequence.

```asm
; Source    M   X   Instruction       Interpretation
03:BDBF   8   8   LDX $02
03:BDC1   8   8   JMP ($BDC4,X)     ; All four action tables use even offsets.
```

### 03:BDCC

Dispatch the eleven main steps.

```asm
; Source    M   X   Instruction       Interpretation
03:BDCC   8   8   LDX $03
03:BDCE   8   8   JMP ($BDD1,X)     ; The largest local offset is $14.
```

### 03:BDE7

Anchor the main actor.

```asm
; Source    M   X   Instruction       Interpretation
03:BDE7   8   8   LDA #$B4
03:BDE9   8   8   STA $2D           ; Set the initial 180-update byte count.
03:BDEB   8   8   INC $03
03:BDED   8   8   INC $03
03:BDEF   8   8   LDA #$40
03:BDF1   8   8   TRB $11           ; Clear attribute bit 6.
03:BDF3   8   8   LDA #$00
03:BDF5   8   8   JSL $04B967       ; Select sequence zero.
03:BDF9   8   8   REP #$20
03:BDFB  16   8   LDA $1E5D
03:BDFE  16   8   CLC
03:BDFF  16   8   ADC #$00C0
03:BE02  16   8   STA $05           ; Integer X becomes camera left plus 192.
03:BE04  16   8   LDA $1E60
03:BE07  16   8   CLC
03:BE08  16   8   ADC #$00A0
03:BE0B  16   8   STA $08           ; Integer Y becomes camera top plus 160.
03:BE0D  16   8   JMP $C0D4         ; M16 at this tail transfer. $C0D4 forces M8/X8.
```

### 03:BE10

Issue request $3F after 180 decrements.

```asm
; Source    M   X   Instruction       Interpretation
03:BE10   8   8   DEC $2D
03:BE12   8   8   BNE $03:BE24      ; Stay in step 2 while nonzero.
03:BE14   8   8   INC $03
03:BE16   8   8   INC $03
03:BE18   8   8   LDA #$3F
03:BE1A   8   8   JSL $02FCB1       ; The request can fail after the step advances.
03:BE1E   8   8   LDA #$01
03:BE20   8   8   JSL $04B967       ; Choose sequence 1 on the same update.
03:BE24   8   8   JMP $C0D4         ; Submit through the common tail.
```

### 03:BE27

Gate the first secondary actor on the sign bit.

```asm
; Source    M   X   Instruction       Interpretation
03:BE27   8   8   LDA $1F3F
03:BE2A   8   8   BMI $03:BE37      ; While busy, bypass the create call.
03:BE2C   8   8   INC $03
03:BE2E   8   8   INC $03
03:BE30   8   8   LDA #$B4
03:BE32   8   8   STA $2D           ; Set another 180 decrements.
03:BE34   8   8   JSR $BEB9         ; Attempt parameter 1 once. The call returns with X16.
```

### 03:BE37

Join after the first attempt.

```asm
; Source    M   X   Instruction       Interpretation
03:BE37   8  16   JMP $C0D4         ; Busy skips arrive X8. The tail normalizes both widths.
```

### 03:BE3A

Create the second horizontal actor.

```asm
; Source    M   X   Instruction       Interpretation
03:BE3A   8   8   DEC $2D
03:BE3C   8   8   BNE $03:BE49      ; Count down from 180.
03:BE3E   8   8   INC $03
03:BE40   8   8   INC $03
03:BE42   8   8   LDA #$B4
03:BE44   8   8   STA $2D           ; Reload the same duration before allocation.
03:BE46   8   8   JSR $BEBD         ; Try parameter 2 once.
```

### 03:BE49

Join after parameter 2.

```asm
; Source    M   X   Instruction       Interpretation
03:BE49   8  16   JMP $C0D4         ; $C0D4 accepts either index width.
```

### 03:BE4C

Start the second main request.

```asm
; Source    M   X   Instruction       Interpretation
03:BE4C   8   8   DEC $2D
03:BE4E   8   8   BNE $03:BE5A      ; Wait the third 180-count interval.
03:BE50   8   8   INC $03
03:BE52   8   8   INC $03
03:BE54   8   8   LDA #$0F
03:BE56   8   8   JSL $02FCB1       ; Send selector $0F once and proceed to the sign test.
03:BE5A   8   8   JMP $C0D4
```

### 03:BE5D

Set up the vertical arrival.

```asm
; Source    M   X   Instruction       Interpretation
03:BE5D   8   8   LDA $1F3F
03:BE60   8   8   BMI $03:BE6A      ; Wait for bit 7 to clear.
03:BE62   8   8   INC $03
03:BE64   8   8   INC $03
03:BE66   8   8   LDA #$78
03:BE68   8   8   STA $2D           ; Arm 120 updates.
03:BE6A   8   8   JMP $C0D4
```

### 03:BE6D

Create the vertical actor.

```asm
; Source    M   X   Instruction       Interpretation
03:BE6D   8   8   DEC $2D
03:BE6F   8   8   BNE $03:BE78      ; Wait for zero.
03:BE71   8   8   INC $03
03:BE73   8   8   INC $03
03:BE75   8   8   JSR $BEC1         ; Try parameter 3. The child later makes request $10.
```

### 03:BE78

Join after parameter 3.

```asm
; Source    M   X   Instruction       Interpretation
03:BE78   8  16   JMP $C0D4         ; Both index widths feed the common tail.
```

### 03:BE7B

Prepare the next short count.

```asm
; Source    M   X   Instruction       Interpretation
03:BE7B   8   8   LDA $1F3F
03:BE7E   8   8   BMI $03:BE88      ; Only a clear busy bit advances. A preceding set bit is unnecessary on this main path.
03:BE80   8   8   INC $03
03:BE82   8   8   INC $03
03:BE84   8   8   LDA #$78
03:BE86   8   8   STA $2D           ; Arm 120 updates.
03:BE88   8   8   JMP $C0D4
```

### 03:BE8B

Start the final main request.

```asm
; Source    M   X   Instruction       Interpretation
03:BE8B   8   8   DEC $2D
03:BE8D   8   8   BNE $03:BE99      ; Decrement and wait for zero.
03:BE8F   8   8   INC $03
03:BE91   8   8   INC $03
03:BE93   8   8   LDA #$11
03:BE95   8   8   JSL $02FCB1       ; Send selector $11 and advance.
03:BE99   8   8   JMP $C0D4
```

### 03:BE9C

Arm the last interval.

```asm
; Source    M   X   Instruction       Interpretation
03:BE9C   8   8   LDA $1F3F
03:BE9F   8   8   BMI $03:BEA9      ; Wait for bit 7 clear.
03:BEA1   8   8   INC $03
03:BEA3   8   8   INC $03
03:BEA5   8   8   LDA #$78
03:BEA7   8   8   STA $2D           ; Set another 120 decrements.
03:BEA9   8   8   JML $03C0D4       ; Use a long transfer to the same bank.
```

### 03:BEAD

Write the finish signal.

```asm
; Source    M   X   Instruction       Interpretation
03:BEAD   8   8   DEC $2D
03:BEAF   8   8   BNE $03:BEB6      ; No action change here. Continued dispatch after zero would wrap the byte and signal every 256 further calls.
03:BEB1   8   8   LDA #$FF
03:BEB3   8   8   STA $1F36         ; Write $FF to $1F36 without freeing this slot locally.
03:BEB6   8   8   JMP $C0D4
```

### 03:BEB9

Choose parameter 1.

```asm
; Source    M   X   Instruction       Interpretation
03:BEB9   8   8   LDA #$01
03:BEBB   8   8   BRA $03:BEC5      ; Branch to the common allocation.
```

### 03:BEBD

Choose parameter 2.

```asm
; Source    M   X   Instruction       Interpretation
03:BEBD   8   8   LDA #$02
03:BEBF   8   8   BRA $03:BEC5      ; Share the same allocator.
```

### 03:BEC1

Choose parameter 3.

```asm
; Source    M   X   Instruction       Interpretation
03:BEC1   8   8   LDA #$03
03:BEC3   8   8   BRA $03:BEC5      ; This actor starts the vertical arrival.
```

### 03:BEC5

Reserve a type 0 sibling.

```asm
; Source    M   X   Instruction       Interpretation
03:BEC5   8   8   STA $0000         ; Keep its parameter in absolute scratch.
03:BEC8   8   8   JSL $02D83F       ; Scan $1518 through $17E8 in steps of $30 for a zero first word. Success sets Z. Both exits give M8/X16.
```

### 03:BECC

Initialize only a successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
03:BECC   8  16   BNE $03:BEDC      ; A full pool skips the writes. The caller has already advanced.
03:BECE   8  16   INC $0000,X
03:BED1   8  16   LDA $0A
03:BED3   8  16   STA $000A,X       ; Copy this ID into the new record.
03:BED6   8  16   LDA $0000
03:BED9   8  16   STA $000B,X       ; Write the chosen parameter without a parent pointer.
03:BEDC   8  16   SEP #$20          ; Narrow only the accumulator.
03:BEDE   8  16   RTS
```

### 03:BEDF

Dispatch secondary actor horizontal 1.

```asm
; Source    M   X   Instruction       Interpretation
03:BEDF   8   8   LDX $03
03:BEE1   8   8   JMP ($BEE4,X)     ; Each six-word table has a unique first target followed by five shared handlers.
```

### 03:BEF0

Dispatch secondary actor horizontal 2.

```asm
; Source    M   X   Instruction       Interpretation
03:BEF0   8   8   LDX $03
03:BEF2   8   8   JMP ($BEF5,X)     ; Each six-word table has a unique first target followed by five shared handlers.
```

### 03:BF01

Dispatch secondary actor vertical 3.

```asm
; Source    M   X   Instruction       Interpretation
03:BF01   8   8   LDX $03
03:BF03   8   8   JMP ($BF06,X)     ; Each six-word table has a unique first target followed by five shared handlers.
```

### 03:BF12

Start the vertical approach.

```asm
; Source    M   X   Instruction       Interpretation
03:BF12   8   8   LDA #$10
03:BF14   8   8   JSL $02FCB1       ; Submit selector $10 from the vertical actor itself.
03:BF18   8   8   LDA #$02
03:BF1A   8   8   JSL $04B967       ; Choose sequence 2.
03:BF1E   8   8   REP #$20
03:BF20  16   8   LDA #$F800
03:BF23  16   8   STA $1C           ; With positive Y velocity subtracted, $F800 moves down 8 pixels per update.
03:BF25  16   8   STZ $1A
03:BF27  16   8   LDA $1E60
03:BF2A  16   8   CLC
03:BF2B  16   8   ADC #$00A0
03:BF2E  16   8   STA $2B           ; Target Y is camera top plus 160.
03:BF30  16   8   CLC
03:BF31  16   8   ADC #$FF00
03:BF34  16   8   STA $08           ; Begin 256 pixels above that.
03:BF36  16   8   LDA $1E5D
03:BF39  16   8   CLC
03:BF3A  16   8   ADC #$0060
03:BF3D  16   8   STA $05
03:BF3F  16   8   STA $20           ; Both current and target X are camera left plus 96.
03:BF41  16   8   LDA $0B
03:BF43  16   8   AND #$00FF
03:BF46  16   8   CLC
03:BF47  16   8   ADC #$001C
03:BF4A  16   8   STA $0000         ; Pass helper parameter $1F.
03:BF4D  16   8   JSR $C067         ; Start its counterpart below the target. The call restores M8/X8.
```

### 03:BF50

Start immediately.

```asm
; Source    M   X   Instruction       Interpretation
03:BF50   8   8   SEP #$20
03:BF52   8   8   LDA #$40
03:BF54   8   8   TSB $11           ; Set bit 6 after copying attributes to the helper.
03:BF56   8   8   INC $03
03:BF58   8   8   INC $03
03:BF5A   8   8   BRA $03:BFB8      ; Perform the first movement immediately.
```

### 03:BF5C

Start parameter 2 from the right.

```asm
; Source    M   X   Instruction       Interpretation
03:BF5C   8   8   LDA #$06
03:BF5E   8   8   JSL $04B967       ; Select sequence 6.
03:BF62   8   8   REP #$20
03:BF64  16   8   LDA #$F800
03:BF67  16   8   STA $1A           ; Set horizontal speed to -8 and zero vertical speed.
03:BF69  16   8   STZ $1C
03:BF6B  16   8   LDA $1E5D
03:BF6E  16   8   CLC
03:BF6F  16   8   ADC #$0030
03:BF72  16   8   STA $20           ; Target X is camera left plus 48.
03:BF74  16   8   BRA $03:BF8E      ; Join with the target still in A.
```

### 03:BF76

Start parameter 1 from the right.

```asm
; Source    M   X   Instruction       Interpretation
03:BF76   8   8   LDA #$04
03:BF78   8   8   JSL $04B967       ; Select sequence 4.
03:BF7C   8   8   REP #$20
03:BF7E  16   8   LDA #$F800
03:BF81  16   8   STA $1A           ; Set the same -8 horizontal speed.
03:BF83  16   8   STZ $1C
03:BF85  16   8   LDA $1E5D
03:BF88  16   8   CLC
03:BF89  16   8   ADC #$0070
03:BF8C  16   8   STA $20           ; This target is camera left plus 112.
```

### 03:BF8E

Seed the horizontal pair.

```asm
; Source    M   X   Instruction       Interpretation
03:BF8E  16   8   CLC
03:BF8F  16   8   ADC #$0100
03:BF92  16   8   STA $05           ; Start 256 pixels to the right of the selected target.
03:BF94  16   8   LDA $1E60
03:BF97  16   8   CLC
03:BF98  16   8   ADC #$00A0
03:BF9B  16   8   STA $08
03:BF9D  16   8   STA $2B           ; Current and target Y are camera top plus 160.
03:BF9F  16   8   LDA $0B
03:BFA1  16   8   AND #$00FF
03:BFA4  16   8   CLC
03:BFA5  16   8   ADC #$001C
03:BFA8  16   8   STA $0000         ; Parameter $1D or $1E goes into scratch.
03:BFAB  16   8   JSR $C055         ; Create the opposite mover. Returns M8/X8.
```

### 03:BFAE

Advance horizontal setup.

```asm
; Source    M   X   Instruction       Interpretation
03:BFAE   8   8   SEP #$20
03:BFB0   8   8   LDA #$40
03:BFB2   8   8   TSB $11           ; Set bit 6 on the original after allocation.
03:BFB4   8   8   INC $03
03:BFB6   8   8   INC $03           ; Fall into the first approach step.
```

### 03:BFB8

Move both records before testing the destination.

```asm
; Source    M   X   Instruction       Interpretation
03:BFB8   8   8   REP #$30
03:BFBA  16  16   JSL $02D78E       ; $02:D78E integrates signed 8.8 speeds into fractional coordinates and restores flags.
03:BFBE  16  16   PHD
03:BFBF  16  16   LDA $1E
03:BFC1  16  16   TCD               ; Swap D to the helper pointer without testing +$2E, occupancy or ID.
03:BFC2  16  16   JSL $02D78E
03:BFC6  16  16   PLD               ; Restore the original D.
03:BFC7  16  16   LDA $20
03:BFC9  16  16   CMP $05
03:BFCB  16  16   BEQ $03:BFD1
03:BFCD  16  16   BMI $03:BFE3      ; If target minus X has bit 15 set, continue moving. Clamp any overshoot to the target.
03:BFCF  16  16   STA $05
03:BFD1  16  16   LDA $2B
03:BFD3  16  16   CMP $08
03:BFD5  16  16   BEQ $03:BFDB
03:BFD7  16  16   BPL $03:BFE3      ; Vertical movement continues while target minus Y is positive.
03:BFD9  16  16   STA $08
03:BFDB  16  16   SEP #$20
03:BFDD   8  16   STZ $2E           ; Clear the link signal at arrival and advance to the busy test. With exact starts, 256 / 8 takes 32 calls including initialization.
03:BFDF   8  16   INC $03
03:BFE1   8  16   INC $03
03:BFE3   8  16   BRA $03:C040      ; Both moving and just-arrived paths take the parity gate. A may still be wide.
```

### 03:BFE5

Require a busy interval.

```asm
; Source    M   X   Instruction       Interpretation
03:BFE5   8   8   LDA $1F3F
03:BFE8   8   8   BPL $03:BFEE      ; Bit 7 clear leaves the actor waiting. A set bit advances to the complementary test.
03:BFEA   8   8   INC $03
03:BFEC   8   8   INC $03
03:BFEE   8   8   JMP $C0D4         ; Both outcomes use the ordinary submission tail.
```

### 03:BFF1

Wait for busy to clear.

```asm
; Source    M   X   Instruction       Interpretation
03:BFF1   8   8   LDA $1F3F
03:BFF4   8   8   BMI $03:BFFE      ; Stay in this step while bit 7 remains set.
03:BFF6   8   8   INC $03
03:BFF8   8   8   INC $03
03:BFFA   8   8   LDA #$3C
03:BFFC   8   8   STA $2D           ; On clearance load 60. No decrement until the next dispatch.
03:BFFE   8   8   JMP $C0D4
```

### 03:C001

Hold and reverse the pair.

```asm
; Source    M   X   Instruction       Interpretation
03:C001   8   8   DEC $2D
03:C003   8   8   BNE $03:C022      ; Skip reversal until 60 decrements.
03:C005   8   8   LDA $1B
03:C007   8   8   EOR #$FF
03:C009   8   8   INC A
03:C00A   8   8   STA $1B           ; Negate the X velocity high byte only.
03:C00C   8   8   LDA $1D
03:C00E   8   8   EOR #$FF
03:C010   8   8   INC A
03:C011   8   8   STA $1D           ; Apply the same to Y. Both original fractions were zero.
03:C013   8   8   INC $03           ; Advance to exit before requesting a replacement helper.
03:C015   8   8   INC $03
03:C017   8   8   LDA $0B
03:C019   8   8   CLC
03:C01A   8   8   ADC #$1C
03:C01C   8   8   STA $0000         ; Use the same $1C plus parameter ID.
03:C01F   8   8   JSR $C079         ; Spawn the opposite mover at the arrival point.
03:C022   8   8   JMP $C0D4         ; Use ordinary submission. Outbound movement starts on the next dispatch.
```

### 03:C025

Move outward until the submission byte clears.

```asm
; Source    M   X   Instruction       Interpretation
03:C025   8   8   REP #$30
03:C027  16  16   JSL $02D78E       ; Integrate the actor.
03:C02B  16  16   PHD
03:C02C  16  16   LDA $1E
03:C02E  16  16   TCD               ; Visit +$1E again with no allocation test.
03:C02F  16  16   JSL $02D78E
03:C033  16  16   PLD
03:C034  16  16   SEP #$20
03:C036   8  16   LDA $0E           ; Examine the existing +$0E after movement, before any new submission.
03:C038   8  16   BNE $03:C040      ; Nonzero reaches the parity gate.
03:C03A   8  16   STZ $2E           ; Otherwise signal helper release and tail-call slot cleanup.
03:C03C   8  16   JML $02D928
```

### 03:C040

Coordinate submission with the linked slot.

```asm
; Source    M   X   Instruction       Interpretation
03:C040   8  16   SEP #$20          ; Normalize A after variable-width branches.
03:C042   8  16   REP #$10
03:C044   8  16   LDX $1E           ; Use the current link even after a failed allocation.
03:C046   8  16   LDA $09CB
03:C049   8  16   AND #$01
03:C04B   8  16   STA $0003,X       ; Put global $09CB bit 0 into the helper at +$03.
03:C04E   8  16   BEQ $03:C054      ; Zero returns without submitting the original.
03:C050   8  16   JML $02D636       ; On one, tail-call the camera and submission helper.
```

### 03:C054

Skip submission on the clear phase.

```asm
; Source    M   X   Instruction       Interpretation
03:C054   8  16   RTL               ; Return directly to the bank $80 veneer.
```

### 03:C055

Place an opposite horizontal mover.

```asm
; Source    M   X   Instruction       Interpretation
03:C055  16   8   REP #$30
03:C057  16  16   LDA $05
03:C059  16  16   CLC
03:C05A  16  16   ADC #$FE00        ; Subtract 512 from the current X, giving target X minus 256.
03:C05D  16  16   STA $0002
03:C060  16  16   LDA $08
03:C062  16  16   STA $0004         ; Keep Y.
03:C065  16  16   BRA $03:C085
```

### 03:C067

Place an opposite vertical mover.

```asm
; Source    M   X   Instruction       Interpretation
03:C067  16   8   REP #$30
03:C069  16  16   LDA $05
03:C06B  16  16   STA $0002         ; Keep X.
03:C06E  16  16   LDA $08
03:C070  16  16   CLC
03:C071  16  16   ADC #$0200        ; Add 512 to the current Y, giving target Y plus 256.
03:C074  16  16   STA $0004
03:C077  16  16   BRA $03:C085
```

### 03:C079

Place the exit counterpart.

```asm
; Source    M   X   Instruction       Interpretation
03:C079   8   8   REP #$30
03:C07B  16  16   LDA $05
03:C07D  16  16   STA $0002         ; Copy the current X and Y words without an offset.
03:C080  16  16   LDA $08
03:C082  16  16   STA $0004
```

### 03:C085

Reserve and link a type 1 counterpart.

```asm
; Source    M   X   Instruction       Interpretation
03:C085  16  16   SEP #$20
03:C087   8  16   JSL $02D859       ; $02:D859 scans 40 slots at $1818 through $1CF8 with stride $20. Returns M8/X16 and Z on success.
03:C08B   8  16   BNE $03:C0D1      ; Failure skips every link write. No fallback pointer is assigned.
03:C08D   8  16   INC $2E           ; Increment the actor signal and activate the helper.
03:C08F   8  16   INC $0000,X
03:C092   8  16   LDA #$10
03:C094   8  16   STA $000A,X       ; Use local ID $10 in the $F527 pool.
03:C097   8  16   LDA $0000
03:C09A   8  16   STA $000B,X       ; Set the parameter to $1D, $1E or $1F.
03:C09D   8  16   LDA #$1E
03:C09F   8  16   STA $0002,X       ; Select helper action $1E.
03:C0A2   8  16   LDA $11
03:C0A4   8  16   STA $0011,X       ; Copy current attributes.
03:C0A7   8  16   REP #$20
03:C0A9  16  16   TDC
03:C0AA  16  16   CLC
03:C0AB  16  16   ADC #$002E
03:C0AE  16  16   STA $000C,X       ; Pass D + $2E as the address of the signal byte.
03:C0B1  16  16   STX $1E           ; Keep the new slot base in +$1E.
03:C0B3  16  16   LDA $1A
03:C0B5  16  16   EOR #$FFFF
03:C0B8  16  16   INC A
03:C0B9  16  16   STA $001A,X       ; Store the full negated velocity words on the counterpart.
03:C0BC  16  16   LDA $1C
03:C0BE  16  16   EOR #$FFFF
03:C0C1  16  16   INC A
03:C0C2  16  16   STA $001C,X
03:C0C5  16  16   LDA $0002
03:C0C8  16  16   STA $0005,X       ; Copy the prepared integer coordinates.
03:C0CB  16  16   LDA $0004
03:C0CE  16  16   STA $0008,X
03:C0D1  16  16   SEP #$30          ; Restore both byte widths on success or failure.
03:C0D3   8   8   RTS
```

### 03:C0D4

Run the common sequence and submission tail.

```asm
; Source    M   X   Instruction       Interpretation
03:C0D4   8   8   SEP #$30          ; Arrivals may use M16 or X16. Normalize both.
03:C0D6   8   8   LDA $1F51
03:C0D9   8   8   BNE $03:C0E6      ; Nonzero $1F51 forces the +$0F test.
03:C0DB   8   8   LDX $0B
03:C0DD   8   8   LDA $1F50
03:C0E0   8   8   CMP $03C0F2,X     ; Otherwise compare $1F50 with 1, 2, 2 or 3 indexed by parameter.
03:C0E4   8   8   BEQ $03:C0EA      ; A match forces a tick even at +$0F zero.
03:C0E6   8   8   LDA $0F
03:C0E8   8   8   BEQ $03:C0EE      ; Other paths skip the tick only on zero.
03:C0EA   8   8   JSL $04B94A       ; $04:B94A decrements +$13 and advances the sequence on expiry.
03:C0EE   8   8   JML $02D636       ; The common tail always calls $02:D636.
```

### 02:FCB1

Stage a request in the type 1 pool.

```asm
; Source    M   X   Instruction       Interpretation
02:FCB1   8   8   STA $0008         ; Preserve the caller selector and prepare four fixed parameter bytes.
02:FCB4   8   8   LDA #$80
02:FCB6   8   8   STA $0000
02:FCB9   8   8   LDA #$50
02:FCBB   8   8   STA $0002
02:FCBE   8   8   LDA #$58
02:FCC0   8   8   STA $0004
02:FCC3   8   8   LDA #$30
02:FCC5   8   8   STA $0006
02:FCC8   8   8   JSL $02D859       ; Try the same $20-stride pool as the linked movers. Returns M8/X16.
```

### 02:FCCC

Distinguish a request from successful activation.

```asm
; Source    M   X   Instruction       Interpretation
02:FCCC   8  16   BNE $02:FD08      ; A full pool skips ID, flag and parameter writes and rejoins at $FD08.
02:FCCE   8  16   INC $0000,X
02:FCD1   8  16   LDA #$2A
02:FCD3   8  16   STA $000A,X       ; Select type 1 ID $2A.
02:FCD6   8  16   INC $1F4F         ; Increment $1F4F and save $00C1 before clearing bit 2.
02:FCD9   8  16   LDA $00C1
02:FCDC   8  16   STA $7FCD4B
02:FCE0   8  16   LDA #$04
02:FCE2   8  16   TRB $00C1
02:FCE5   8  16   LDA #$80
02:FCE7   8  16   TSB $1F3F         ; Mark $1F3F busy only on success.
02:FCEA   8  16   LDA $0000
02:FCED   8  16   STA $0004,X
02:FCF0   8  16   LDA $0002
02:FCF3   8  16   STA $0005,X
02:FCF6   8  16   LDA $0004
02:FCF9   8  16   STA $0007,X
02:FCFC   8  16   LDA $0006
02:FCFF   8  16   STA $0008,X
02:FD02   8  16   LDA $0008
02:FD05   8  16   STA $0006,X       ; Pass the original selector at +$06.
02:FD08   8  16   SEP #$10          ; Restore byte indexes on either exit.
02:FD0A   8   8   LDA #$01
02:FD0C   8   8   TRB $1F3F         ; Both exits clear $1F3F bit 0.
02:FD0F   8   8   RTL
```

### 80:DAA0

Walk the normal type 0 pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DAA0   8   8   REP #$20
80:DAA2  16   8   LDA #$1518
80:DAA5  16   8   TCD               ; Move D to successive slots.
80:DAA6  16   8   SEP #$30
80:DAA8   8   8   LDA $00
80:DAAA   8   8   BEQ $80:DAAF
80:DAAC   8   8   JSR $DAF0         ; Dispatch any occupied slot, with a position snapshot.
80:DAAF   8   8   LDA $1F28
80:DAB2   8   8   BNE $80:DADD      ; Nonzero $1F28 switches the continuation to the alternate loop.
80:DAB4   8   8   REP #$21
80:DAB6  16   8   TDC
80:DAB7  16   8   ADC #$0030        ; Stride $30 through the exclusive limit $1818.
80:DABA  16   8   CMP #$1818
80:DABD  16   8   BCC $80:DAA5
80:DABF  16   8   SEP #$30
80:DAC1   8   8   RTS
```

### 80:DAC2

Walk the alternate type 0 pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DAC2   8   8   REP #$20
80:DAC4  16   8   LDA #$1518
80:DAC7  16   8   TCD
80:DAC8  16   8   SEP #$30
80:DACA   8   8   LDA $00
80:DACC   8   8   BEQ $80:DADD
80:DACE   8   8   BPL $80:DAD5      ; Positive records skip the handler in this pass.
80:DAD0   8   8   JSR $DAFA         ; Negative records still dispatch, bypassing the snapshot.
80:DAD3   8   8   BRA $80:DADD
```

### 80:DAD5

Retain prior submissions where applicable.

```asm
; Source    M   X   Instruction       Interpretation
80:DAD5   8   8   LDA $0E
80:DAD7   8   8   BPL $80:DADD      ; Positive slots with bit 7 clear skip the service.
80:DAD9   8   8   JSL $02D611       ; Service an existing submission without advancing the actor.
80:DADD   8   8   LDA $1F28
80:DAE0   8   8   BEQ $80:DAAF      ; Return to the normal loop as soon as $1F28 clears.
80:DAE2   8   8   REP #$21
80:DAE4  16   8   TDC
80:DAE5  16   8   ADC #$0030
80:DAE8  16   8   CMP #$1818
80:DAEB  16   8   BCC $80:DAC7
80:DAED  16   8   SEP #$30
80:DAEF   8   8   RTS
```

### 80:DB07

Dispatch the type 1 helpers.

```asm
; Source    M   X   Instruction       Interpretation
80:DB07   8   8   REP #$20
80:DB09  16   8   LDA #$1818
80:DB0C  16   8   TCD               ; Set D to the current $20-byte slot.
80:DB0D  16   8   SEP #$30
80:DB0F   8   8   LDA $00
80:DB11   8   8   BEQ $80:DB1E
80:DB13   8   8   LDA #$80
80:DB15   8   8   TRB $0E           ; Clear submission bit 7 before dispatch.
80:DB17   8   8   LDA $0A
80:DB19   8   8   ASL A
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Use a local indirect call via $F527, with separate IDs from the main actor.
80:DB1E   8   8   REP #$21
80:DB20  16   8   TDC
80:DB21  16   8   ADC #$0020
80:DB24  16   8   CMP #$1D18        ; Stop at $1D18 exclusive.
80:DB27  16   8   BCC $80:DB0C
80:DB29  16   8   SEP #$30
80:DB2B   8   8   RTS
```

### 80:F5FF

Call the opposite mover controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F5FF   8   8   JSL $02F263       ; Use the type 1 ID $10 path.
80:F603   8   8   RTS
```

### 80:F677

Call the request controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F677   8   8   JSL $02F9E3       ; Type 1 ID $2A performs the asynchronous work.
80:F67B   8   8   RTS
```

### 02:F263

Decode the parameter supplied by the three secondary actors.

```asm
; Source    M   X   Instruction       Interpretation
02:F263   8   8   LDA $01
02:F265   8   8   BNE $02:F2A7      ; Skip initialization on later dispatches.
02:F267   8   8   INC $01
02:F269   8   8   LDA $0B
02:F26B   8   8   STZ $0B           ; Consume and clear the parameter.
02:F26D   8   8   ASL A
02:F26E   8   8   ASL A
02:F26F   8   8   TAY
02:F270   8   8   LDA $D8DE,Y       ; Multiply by four to index $06:D8DE. The relevant rows begin at $06:D952, $D956 and $D95A.
02:F273   8   8   CMP #$FF
02:F275   8   8   BEQ $02:F296
02:F277   8   8   TAX
02:F278   8   8   LDA #$02
02:F27A   8   8   STA $7F82FE
02:F27E   8   8   LDA $7F8200,X
02:F282   8   8   STA $18           ; Each row selects resource $D5.
02:F284   8   8   LDA $11
02:F286   8   8   BIT #$0E
02:F288   8   8   BNE $02:F296      ; Keep existing attribute bits if the masked field is nonzero.
02:F28A   8   8   AND #$70
02:F28C   8   8   STA $11
02:F28E   8   8   LDA $7F8300,X
02:F292   8   8   AND #$0F
02:F294   8   8   TSB $11
02:F296   8   8   LDA $D8E1,Y
02:F299   8   8   STA $12           ; All three select class zero.
02:F29B   8   8   LDA $D8DF,Y
02:F29E   8   8   STA $16           ; All use assembly $AC.
02:F2A0   8   8   LDA $D8E0,Y
02:F2A3   8   8   JML $04B967       ; The three sequence values are 4, 6 and 2, matching the originals.
```

### 02:F2A7

Select the linked helper action.

```asm
; Source    M   X   Instruction       Interpretation
02:F2A7   8   8   LDX $02
02:F2A9   8   8   JMP ($F2AC,X)     ; Use the even action preserved across initialization.
```

### 02:F42A

Test the parent signal byte.

```asm
; Source    M   X   Instruction       Interpretation
02:F42A   8   8   SEP #$20
02:F42C   8   8   REP #$10
02:F42E   8  16   LDX $0C           ; Load the pointer to actor +$2E.
02:F430   8  16   LDA $0000,X
02:F433   8  16   BNE $02:F439      ; Nonzero keeps this helper alive.
02:F435   8  16   JML $02D928       ; A zero signal sends the helper to slot cleanup.
```

### 02:F439

Consume any subsequent sequence request.

```asm
; Source    M   X   Instruction       Interpretation
02:F439   8  16   SEP #$10
02:F43B   8   8   LDA $0B
02:F43D   8   8   BEQ $02:F449      ; Zero takes the ordinary update.
02:F43F   8   8   AND #$7F
02:F441   8   8   JSL $04B967       ; A nonzero request selects its low seven bits.
02:F445   8   8   STZ $0B           ; Clear the request after use.
02:F447   8   8   BRA $02:F44D
```

### 02:F449

Gate the linked submission.

```asm
; Source    M   X   Instruction       Interpretation
02:F449   8   8   JSL $04B94A       ; Tick the current sequence.
02:F44D   8   8   LDA $03
02:F44F   8   8   BNE $02:F452      ; A nonzero +$03 allows submission. The helper itself performs no integration on this path.
02:F451   8   8   RTL               ; A zero phase returns immediately.
```

### 02:F452

Submit the helper.

```asm
; Source    M   X   Instruction       Interpretation
02:F452   8   8   JML $02D636       ; The actor and linked counterpart use the same positive parity condition.
```

### 02:FAE3

Identify the active request dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:FAE3   8   8   LDX $02
02:FAE5   8   8   JMP ($FAE8,X)     ; Program bank $02 supplies the words for active ID $2A.
```

### 02:FB26

Locate the busy-bit clear.

```asm
; Source    M   X   Instruction       Interpretation
02:FB26   8   8   JSR $FD10
02:FB29   8   8   BEQ $02:FB47      ; A zero helper result bypasses both countdowns.
02:FB2B   8   8   STZ $0000
02:FB2E   8   8   LDA $1A
02:FB30   8   8   BEQ $02:FB37
02:FB32   8   8   INC $0000
02:FB35   8   8   DEC $1A           ; Decrement each positive timer and count the ones serviced.
02:FB37   8   8   LDA $1B
02:FB39   8   8   BEQ $02:FB40
02:FB3B   8   8   INC $0000
02:FB3E   8   8   DEC $1B
02:FB40   8   8   LDA $0000
02:FB43   8   8   CMP #$01
02:FB45   8   8   BNE $02:FB99      ; When timer accounting is used, only a count of one reaches the next test.
02:FB47   8   8   LDA $1F38
02:FB4A   8   8   BNE $02:FB9C      ; Wait for $1F38 zero.
02:FB4C   8   8   LDA #$06
02:FB4E   8   8   STA $02           ; Select action 6.
02:FB50   8   8   LDA #$80
02:FB52   8   8   TRB $1F3F         ; Clear $1F3F bit 7 before the remaining service cleanup.
```

## Sources

- `docs/levels/x3-event-review.md`
- `docs/levels/native-event-handlers.md`
- `docs/bosses/X3.md`
- `XSharp.LevelSandbox/Assets/Levels/X3/12.xlevel`
- `EnemyExtractor/RomImage.cs`

## Open questions

- The placement alone does not establish admission or a specific Dr. Doppler outcome. Screen timing, the text associated with each request, exact visual roles and the consumer of the final signal require outside context.
- Allocation failures can bypass a busy transition or leave a retained helper pointer. No failure injection or live test was run. Validate slot order, free-record initialization, the global clock, visibility and dialogue completion before asserting parity.
