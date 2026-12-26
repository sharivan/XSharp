# X3 — Weapon energy pickup and fallback distribution

Static X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The fifteen source streams contain nine type-zero ID $01 placements, all subtype $80. Stages $03, $05, $06, $07, $09 and $0A have 2, 3, 1, 1, 1 and 1 respectively. This selects eight points, zero launch velocity and persistent grounded behavior. Timed recovery applies a point every four visits. An empty selection, an offset at least $12 or a high-byte energy field of 28 redirects the award to the owned-weapon scan. Reaching capacity during timed recovery passes the remaining whole budget to that same scan before the selected word is committed. The scan starts at offset two with no explicit exclusion for the current selection.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type-zero slot D, 48 bytes | +$00 | 1 | Nonzero admits normal processing. Bit seven admits alternate processing during a timed award. | `80:DAA8`, `80:DACE`, `01:D592`, `01:D608` |
| Type-zero slot D, 48 bytes | +$01 | 1 | Outer displacement zero, two or four. | `01:D3EC`, `01:D3FD`, `01:D604` |
| Type-zero slot D, 48 bytes | +$02 | 1 | Action byte displacement for launch, fall, grounded or recovery. | `01:D43A`, `01:D479`, `01:D4A2`, `01:D528` |
| Type-zero slot D, 48 bytes | +$03 | 1 | Launch setup latch or recovery substate displacement. | `01:D447`, `01:D44B`, `01:D533`, `01:D56F`, `01:D5CE` |
| Type-zero slot D, 48 bytes | +$0B | 1 | High bit suppresses upward launch and grounded expiration. Low seven bits zero mean eight points and six-pixel radius, otherwise two and four. | `01:D42C`, `01:D456`, `01:D501`, `01:D547`, `01:D68B` |
| Type-zero slot D, 48 bytes | +$1C | 2 | Signed native upward velocity, 256 subpixels per pixel. Falling clamps stored velocity after movement. | `01:D454`, `01:D45A`, `01:D4B4`, `01:D4BE` |
| Type-zero slot D, 48 bytes | +$20 | 2 | Data-bank offset of the current pickup descriptor, set after the outer state returns. | `01:D684`, `01:D694` |
| Type-zero slot D, 48 bytes | +$26 | 1 | Shared grounded lifetime and four-visit refill interval. | `01:D407`, `01:D4AA`, `01:D50D`, `01:D596`, `01:D5A4` |
| Type-zero slot D, 48 bytes | +$27 | 1 | Blink byte then refill budget in whole units. The word store on overflow also zeroes adjacent +$28. | `01:D50B`, `01:D54F`, `01:D5C7`, `01:D5E1` |
| Type-zero slot D, 48 bytes | +$28 | 1 | Nonzero selects alternate bounds, skips terrain resolution and bypasses grounded expiration. | `01:D403`, `01:D4FD`, `01:D614`, `01:D67D` |
| Type-zero slot D, 48 bytes | +$2B | 1 | Terrain flags. Bit three is the overhead gate and bit two identifies support. | `01:D465`, `01:D498`, `01:D4EE` |
| Shared RAM | $0A0B | 1 | Selected weapon byte displacement, sampled again at each timed increment. | `01:D551`, `01:D5AC` |
| Shared RAM | $1FB9 + index | 2 | Q8 energy in the low fourteen bits. The scan checks bit fourteen and writes both high flags. Valid scan offsets are two through sixteen by two. | `01:D5B1`, `01:D5D6`, `01:D636`, `01:D65F` |
| Shared RAM | $1F25 | 7 | Seven adjacent scheduler bytes set for timed refill and cleared on cleanup. The fourth switches the item pass. | `01:D573`, `01:D57C`, `01:D585`, `80:DAAF`, `01:D5EA`, `01:D5FC` |
| Shared RAM | $0000 | 2 | Remaining Q8 energy in the fallback scan. | `01:D631`, `01:D646`, `01:D651` |
| Shared RAM | $0002 | 2 | Continuation flag. Cleared on scan entry and on a partial final write, incremented on positive overflow. | `01:D628`, `01:D656`, `01:D669`, `01:D676` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F49D` | `D2 F4` | `80` | `80:F4D2` | `80:DB04` | ID $01 in the $F49B directory. The bridge is bank-local. |
| `80:F4D3` | `EC D3 01` | encoded | `01:D3EC` | `80:F4D2` | Three-byte controller address embedded in the long call. |
| `01:D3F5` | `FB D3` | `01` | `01:D3FB` | `01:D3EE` | Displacement $00. Initialize. |
| `01:D3F7` | `26 D4` | `01` | `01:D426` | `01:D3EE` | Displacement $02. Live update. |
| `01:D3F9` | `0F D6` | `01` | `01:D60F` | `01:D3EE` | Displacement $04. Release. |
| `01:D43F` | `47 D4` | `01` | `01:D447` | `01:D43C` | Displacement $00. Launch. |
| `01:D441` | `98 D4` | `01` | `01:D498` | `01:D43C` | Displacement $02. Fall. |
| `01:D443` | `EA D4` | `01` | `01:D4EA` | `01:D43C` | Displacement $04. Ground. |
| `01:D445` | `33 D5` | `01` | `01:D533` | `01:D43C` | Displacement $06. Recover energy. |
| `01:D538` | `3E D5` | `01` | `01:D53E` | `01:D535` | Displacement $00. Choose route. |
| `01:D53A` | `9D D5` | `01` | `01:D59D` | `01:D535` | Displacement $02. Timed award. |
| `01:D53C` | `EA D5` | `01` | `01:D5EA` | `01:D535` | Displacement $04. Cleanup. |
| `80:DAAD` | `F0 DA` | `80` | `80:DAF0` | `80:DAAC` | Ordinary step. |
| `80:DAD1` | `FA DA` | `80` | `80:DAFA` | `80:DAD0` | Alternate step. |
| `01:D3F2` | `7B D6` | `01` | `01:D67B` | `01:D3F1` | Update pickup bounds. |
| `01:D55D` | `25 D6` | `01` | `01:D625` | `01:D55C` | Direct fallback. |
| `01:D5CA` | `25 D6` | `01` | `01:D625` | `01:D5C9` | Capacity fallback with word A. |
| `01:D682` | `DF D4` | `06` | `06:D4DF` | `01:D681` | Attached radius pair (16,6). |
| `01:D689` | `D5 D4` | `06` | `06:D4D5` | `01:D688` | Large radius pair (6,6). |
| `01:D692` | `CB D4` | `06` | `06:D4CB` | `01:D691` | Small radius pair (4,4). |
| `80:DADA` | `11 D6 02` | encoded | `02:D611` | `80:DAD9` | Long call using the bank encoded in the instruction. |
| `01:D415` | `36 D6 02` | encoded | `02:D636` | `01:D414` | Long call using the bank encoded in the instruction. |
| `01:D422` | `67 B9 04` | encoded | `04:B967` | `01:D421` | Long call using the bank encoded in the instruction. |
| `01:D427` | `8A D5 02` | encoded | `02:D58A` | `01:D426` | Long call using the bank encoded in the instruction. |
| `01:D431` | `17 D9 02` | encoded | `02:D917` | `01:D430` | Long call using the bank encoded in the instruction. |
| `01:D46C` | `F8 D6 02` | encoded | `02:D6F8` | `01:D46B` | Long call using the bank encoded in the instruction. |
| `01:D470` | `36 D6 02` | encoded | `02:D636` | `01:D46F` | Long call using the bank encoded in the instruction. |
| `01:D481` | `14 D6 01` | encoded | `01:D614` | `01:D480` | Long call using the bank encoded in the instruction. |
| `01:D485` | `99 D6 01` | encoded | `01:D699` | `01:D484` | Long call using the bank encoded in the instruction. |
| `01:D494` | `4A B9 04` | encoded | `04:B94A` | `01:D493` | Long call using the bank encoded in the instruction. |
| `01:D4AF` | `F8 D6 02` | encoded | `02:D6F8` | `01:D4AE` | Long call using the bank encoded in the instruction. |
| `01:D4CF` | `36 D6 02` | encoded | `02:D636` | `01:D4CE` | Long call using the bank encoded in the instruction. |
| `01:D4D3` | `14 D6 01` | encoded | `01:D614` | `01:D4D2` | Long call using the bank encoded in the instruction. |
| `01:D4D7` | `99 D6 01` | encoded | `01:D699` | `01:D4D6` | Long call using the bank encoded in the instruction. |
| `01:D4E6` | `4A B9 04` | encoded | `04:B94A` | `01:D4E5` | Long call using the bank encoded in the instruction. |
| `01:D4EB` | `14 D6 01` | encoded | `01:D614` | `01:D4EA` | Long call using the bank encoded in the instruction. |
| `01:D51D` | `36 D6 02` | encoded | `02:D636` | `01:D51C` | Long call using the bank encoded in the instruction. |
| `01:D521` | `99 D6 01` | encoded | `01:D699` | `01:D520` | Long call using the bank encoded in the instruction. |
| `01:D52F` | `4A B9 04` | encoded | `04:B94A` | `01:D52E` | Long call using the bank encoded in the instruction. |
| `01:D599` | `E8 D0 04` | encoded | `04:D0E8` | `01:D598` | Long call using the bank encoded in the instruction. |
| `01:D5DE` | `2B 80 01` | encoded | `01:802B` | `01:D5DD` | Long call using the bank encoded in the instruction. |
| `01:D60B` | `30 D1 04` | encoded | `04:D130` | `01:D60A` | Long call using the bank encoded in the instruction. |
| `01:D610` | `28 D9 02` | encoded | `02:D928` | `01:D60F` | Long call using the bank encoded in the instruction. |
| `01:D61E` | `F7 C0 04` | encoded | `04:C0F7` | `01:D61D` | Long call using the bank encoded in the instruction. |
| `01:D666` | `2B 80 01` | encoded | `01:802B` | `01:D665` | Long call using the bank encoded in the instruction. |
| `01:D6B0` | `5C CC 04` | encoded | `04:CC5C` | `01:D6AF` | Long call using the bank encoded in the instruction. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB00

ID lookup in the inventory's bank-$80 ROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:DB00   8   8   LDA $0A           ; Read the current slot's local selector.
80:DB02   8   8   ASL A             ; Double the byte to index little-endian words.
80:DB03   8   8   TAX
80:DB04   8   8   JMP ($F49B,X)     ; Use the program-bank directory at $F49B with byte displacement $02.
```

### 80:F4D2

Short bridge into the selected controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F4D2   8   8   JSL $01D3EC       ; The full long-call operand selects the execution bank.
80:F4D6   8   8   RTS               ; Return to the slot pass after RTL.
```

### 80:DAA0

Regular 16-slot stage-object pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DAA0   8   8   REP #$20
80:DAA2  16   8   LDA #$1518        ; Start at $1518.
80:DAA5  16   8   TCD               ; Set D to the current 48-byte record.
80:DAA6  16   8   SEP #$30          ; Use byte registers for dispatch.
80:DAA8   8   8   LDA $00
80:DAAA   8   8   BEQ $80:DAAF      ; Skip inactive slots.
80:DAAC   8   8   JSR $DAF0         ; Snapshot position and dispatch.
80:DAAF   8   8   LDA $1F28
80:DAB2   8   8   BNE $80:DADD      ; During the selected-weapon refill, join the alternate loop.
80:DAB4   8   8   REP #$21
80:DAB6  16   8   TDC
80:DAB7  16   8   ADC #$0030        ; Advance the slot by $30 bytes.
80:DABA  16   8   CMP #$1818
80:DABD  16   8   BCC $80:DAA5      ; Repeat below the exclusive end $1818.
80:DABF  16   8   SEP #$30
80:DAC1   8   8   RTS
```

### 80:DAC2

Alternate pass retains a route for the collecting slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DAC2   8   8   REP #$20
80:DAC4  16   8   LDA #$1518
80:DAC7  16   8   TCD
80:DAC8  16   8   SEP #$30          ; Normalize byte widths.
80:DACA   8   8   LDA $00
80:DACC   8   8   BEQ $80:DADD      ; Zero stays inactive.
80:DACE   8   8   BPL $80:DAD5      ; Only a set sign bit reaches the handler on this pass.
80:DAD0   8   8   JSR $DAFA         ; Enter the common dispatch without refreshing the coordinate snapshot.
80:DAD3   8   8   BRA $80:DADD      ; Join the loop control.
```

### 80:DAD5

Return from alternate processing.

```asm
; Source    M   X   Instruction       Interpretation
80:DAD5   8   8   LDA $0E
80:DAD7   8   8   BPL $80:DADD      ; A clear status sign skips submission.
80:DAD9   8   8   JSL $02D611       ; Service the remaining visible slot.
80:DADD   8   8   LDA $1F28
80:DAE0   8   8   BEQ $80:DAAF      ; A cleared $1F28 returns to ordinary stepping.
80:DAE2   8   8   REP #$21
80:DAE4  16   8   TDC
80:DAE5  16   8   ADC #$0030        ; Otherwise step through the same 48-byte pool.
80:DAE8  16   8   CMP #$1818
80:DAEB  16   8   BCC $80:DAC7      ; Continue while the address is below $1818.
80:DAED  16   8   SEP #$30
80:DAEF   8   8   RTS
```

### 80:DAF0

Normal dispatch snapshots integer position.

```asm
; Source    M   X   Instruction       Interpretation
80:DAF0   8   8   REP #$20
80:DAF2  16   8   LDA $05
80:DAF4  16   8   STA $22           ; Save X at +$22.
80:DAF6  16   8   LDA $08
80:DAF8  16   8   STA $24           ; Save Y at +$24.
80:DAFA  16   8   SEP #$20          ; Alternate dispatch also enters here.
80:DAFC   8   8   LDA #$80
80:DAFE   8   8   TRB $0E           ; Clear the previous submission bit.
```

### 01:D3EC

Weapon-energy pickup controller.

```asm
; Source    M   X   Instruction       Interpretation
01:D3EC   8   8   LDX $01           ; Load the outer displacement.
01:D3EE   8   8   JSR ($D3F5,X)     ; Three same-bank pointers select initialization, live update and retirement.
01:D3F1   8   8   JSR $D67B         ; Refresh the bounds pointer after every outer handler, even after record clearing. The helper forces word indexes on entry.
01:D3F4   8   8   RTL               ; Long return with byte registers.
```

### 01:D3FB

Separate initialization from the launch step.

```asm
; Source    M   X   Instruction       Interpretation
01:D3FB   8   8   LDA #$02
01:D3FD   8   8   STA $01           ; Select the active phase for the next update.
01:D3FF   8   8   STZ $12           ; Start with submission offset zero.
01:D401   8   8   STZ $18           ; Clear the local resource byte.
01:D403   8   8   STZ $28           ; Clear the attachment flag.
01:D405   8   8   LDA #$FF
01:D407   8   8   STA $26           ; Initial lifetime sentinel $FF.
01:D409   8   8   LDA $09E9
01:D40C   8   8   AND #$30          ; Keep bits four and five of player attributes.
01:D40E   8   8   ORA #$04
01:D410   8   8   STA $11           ; Store the masked result with bit two set.
01:D412   8   8   STA $2F           ; Mirror it into +$2F.
01:D414   8   8   JSL $02D636       ; Check visibility.
01:D418   8   8   LDA #$07
01:D41A   8   8   STA $16           ; Set local selector seven.
01:D41C   8   8   LDA $0B
01:D41E   8   8   AND #$7F          ; Remove the lifetime bit from the pose choice.
01:D420   8   8   INC A             ; The remaining subtype plus one chooses the pose.
01:D421   8   8   JSL $04B967       ; Install the pose without integrating position.
01:D425   8   8   RTS
```

### 01:D426

Check the live window before any motion or recovery phase.

```asm
; Source    M   X   Instruction       Interpretation
01:D426   8   8   JSL $02D58A       ; Unsigned biased camera test uses margins of 64 pixels.
01:D42A   8   8   BCC $01:D43A      ; Carry clear reaches action dispatch.
01:D42C   8   8   LDA $0B
01:D42E   8   8   BPL $01:D435      ; Bit seven clear queues ordinary retirement.
01:D430   8   8   JSL $02D917       ; Bit seven set exits via the marker-aware clear, which leaves 16-bit indexes.
```

### 01:D434

Rearmed exit.

```asm
; Source    M   X   Instruction       Interpretation
01:D434   8  16   RTS               ; Return with word indexes to the unconditional descriptor refresh.
```

### 01:D435

Delayed exit.

```asm
; Source    M   X   Instruction       Interpretation
01:D435   8   8   LDA #$04
01:D437   8   8   STA $01           ; Select outer four for the next visit.
01:D439   8   8   RTS
```

### 01:D43A

Motion and collection dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:D43A   8   8   LDX $02           ; Load an even action displacement.
01:D43C   8   8   JMP ($D43F,X)     ; Jump through one of four words. No local range check.
```

### 01:D447

First launch visit assigns velocities only.

```asm
; Source    M   X   Instruction       Interpretation
01:D447   8   8   LDX $03
01:D449   8   8   BNE $01:D465      ; A nonzero substate skips initialization.
01:D44B   8   8   INC $03           ; Make the setup one-shot.
01:D44D   8   8   REP #$20
01:D44F  16   8   STZ $1A           ; Begin without horizontal motion.
01:D451  16   8   LDA #$02F5
01:D454  16   8   STA $1C           ; Default native upward speed is $02F5 subpixels per update.
01:D456  16   8   LDY $0B           ; LDY reads a byte despite word A.
01:D458  16   8   BPL $01:D45C      ; Bit seven clear retains the launch.
01:D45A  16   8   STZ $1C           ; All nine stage placements suppress the launch.
01:D45C  16   8   SEP #$20
01:D45E   8   8   LDA #$37
01:D460   8   8   STA $1E           ; Set vertical decrement to 55 subpixels per update.
01:D462   8   8   STZ $1F           ; Clear horizontal decrement.
01:D464   8   8   RTS
```

### 01:D465

Update the launch and detect the first descending movement.

```asm
; Source    M   X   Instruction       Interpretation
01:D465   8   8   LDA $2B
01:D467   8   8   BIT #$08
01:D469   8   8   BNE $01:D477      ; Ceiling contact skips motion and ends the launch.
01:D46B   8   8   JSL $02D6F8       ; Apply the unsigned decrements before moving.
01:D46F   8   8   JSL $02D636       ; Submit at the moved position.
01:D473   8   8   LDA $1D
01:D475   8   8   BPL $01:D480      ; Nonnegative native VY continues to the pickup check.
01:D477   8   8   LDA #$02
01:D479   8   8   STA $02           ; Negative VY selects falling. This update has already moved.
01:D47B   8   8   STZ $1C           ; Discard low VY.
01:D47D   8   8   STZ $1D           ; Discard high VY and return before checking contact.
01:D47F   8   8   RTS
```

### 01:D480

Only the continuing launch reaches this collection path.

```asm
; Source    M   X   Instruction       Interpretation
01:D480   8   8   JSL $01D614       ; Run terrain handling unless attached.
01:D484   8   8   JSL $01D699       ; Check player eligibility and overlap.
01:D488   8   8   BEQ $01:D493      ; No collection advances the pose.
01:D48A   8   8   LDA #$06
01:D48C   8   8   STA $02           ; Select recovery.
01:D48E   8   8   STZ $03           ; Initialize recovery substate zero.
01:D490   8   8   JMP $D533         ; Process it immediately.
```

### 01:D493

Launch pose progression.

```asm
; Source    M   X   Instruction       Interpretation
01:D493   8   8   JSL $04B94A       ; Advance one animation visit.
01:D497   8   8   RTS
```

### 01:D498

Falling checks old contact before the next movement and clamps stored VY afterward.

```asm
; Source    M   X   Instruction       Interpretation
01:D498   8   8   LDA $2B
01:D49A   8   8   BIT #$04
01:D49C   8   8   BEQ $01:D4AE      ; Skip the grounded transition if the prior floor bit is clear.
01:D49E   8   8   STZ $2F           ; Clear the mirrored attribute byte.
01:D4A0   8   8   LDA #$04
01:D4A2   8   8   STA $02           ; Select grounded handling for the next visit.
01:D4A4   8   8   LDA $26
01:D4A6   8   8   BPL $01:D4AC      ; Leave a nonnegative countdown unchanged.
01:D4A8   8   8   LDA #$F0
01:D4AA   8   8   STA $26           ; A set sign initializes the lifetime to 240.
01:D4AC   8   8   STZ $27           ; Reset blink phase.
01:D4AE   8   8   JSL $02D6F8       ; The floor transition also falls through to integration.
01:D4B2   8   8   REP #$20
01:D4B4  16   8   LDA $1C
01:D4B6  16   8   CMP #$FB00
01:D4B9  16   8   BPL $01:D4C0      ; Keep VY if the wrapped word difference VY minus $FB00 has clear sign.
01:D4BB  16   8   LDA #$FB00
01:D4BE  16   8   STA $1C           ; Otherwise retain minus five pixels per update. This does not undo the current displacement.
01:D4C0  16   8   SEP #$20
01:D4C2   8   8   LDA $26
01:D4C4   8   8   CMP #$3C
01:D4C6   8   8   BCS $01:D4CE      ; Submit on every visit with countdown at least 60.
01:D4C8   8   8   LDA $09CC
01:D4CB   8   8   LSR A
01:D4CC   8   8   BCC $01:D4D2      ; Below 60 skip even global ticks.
01:D4CE   8   8   JSL $02D636       ; Submit the current position.
01:D4D2   8   8   JSL $01D614       ; Test terrain after movement.
01:D4D6   8   8   JSL $01D699       ; Check collection.
01:D4DA   8   8   BEQ $01:D4E5      ; Zero reaches the pose update.
01:D4DC   8   8   LDA #$06
01:D4DE   8   8   STA $02           ; Select recovery.
01:D4E0   8   8   STZ $03           ; Initialize its phase.
01:D4E2   8   8   JMP $D533         ; Enter recovery now.
```

### 01:D4E5

Falling pose progression.

```asm
; Source    M   X   Instruction       Interpretation
01:D4E5   8   8   JSL $04B94A       ; Advance one pose visit.
01:D4E9   8   8   RTS
```

### 01:D4EA

Check support before ticking the ground timer.

```asm
; Source    M   X   Instruction       Interpretation
01:D4EA   8   8   JSL $01D614       ; Refresh terrain flags unless carried.
01:D4EE   8   8   LDA $2B
01:D4F0   8   8   BIT #$04
01:D4F2   8   8   BNE $01:D4FD      ; Floor bit two retains ground processing.
01:D4F4   8   8   LDA #$02
01:D4F6   8   8   STA $02           ; Loss of support selects falling.
01:D4F8   8   8   STZ $1C           ; Clear VY low.
01:D4FA   8   8   STZ $1D           ; Clear VY high. Movement resumes next visit.
01:D4FC   8   8   RTS
```

### 01:D4FD

Grounded lifetime and blink countdown.

```asm
; Source    M   X   Instruction       Interpretation
01:D4FD   8   8   LDA $28
01:D4FF   8   8   BNE $01:D51C      ; Attached items bypass lifetime and flicker.
01:D501   8   8   LDA $0B
01:D503   8   8   BMI $01:D51C      ; The sign bit also bypasses both for a stage placement.
01:D505   8   8   LDA $26
01:D507   8   8   CMP #$3C
01:D509   8   8   BCS $01:D50D      ; Only predecrement values below 60 advance the blink byte.
01:D50B   8   8   DEC $27           ; Decrement with byte wrap.
01:D50D   8   8   DEC $26           ; Consume one lifetime tick.
01:D50F   8   8   BNE $01:D516      ; Continue unless the timer expired.
01:D511   8   8   LDA #$04
01:D513   8   8   STA $01           ; Queue retirement before any pickup check on this visit.
01:D515   8   8   RTS
```

### 01:D516

Grounded contact remains eligible on hidden blink visits.

```asm
; Source    M   X   Instruction       Interpretation
01:D516   8   8   LDA $27
01:D518   8   8   BIT #$01
01:D51A   8   8   BNE $01:D520      ; An odd blink byte skips submission only.
01:D51C   8   8   JSL $02D636       ; Submit the item.
01:D520   8   8   JSL $01D699       ; Run player contact independent of submission.
01:D524   8   8   BEQ $01:D52E      ; Zero advances the pose.
01:D526   8   8   LDA #$06
01:D528   8   8   STA $02           ; Select recovery.
01:D52A   8   8   STZ $03           ; Clear the recovery substate.
01:D52C   8   8   BRA $01:D533      ; Dispatch immediately.
```

### 01:D52E

Grounded pose progression.

```asm
; Source    M   X   Instruction       Interpretation
01:D52E   8   8   JSL $04B94A       ; Advance the pose.
01:D532   8   8   RTS
```

### 01:D533

Recovery substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:D533   8   8   LDX $03           ; Load the recovery byte offset.
01:D535   8   8   JMP ($D538,X)     ; Jump through three word entries for routing, timed refill and cleanup.
```

### 01:D53E

Choose the budget and distinguish ordinary weapon offsets from fallback.

```asm
; Source    M   X   Instruction       Interpretation
01:D53E   8   8   LDA $09FF
01:D541   8   8   AND #$7F
01:D543   8   8   BEQ $01:D55F      ; A zero player health field queues release without an award.
01:D545   8   8   LDX #$08          ; Default budget is eight units.
01:D547   8   8   LDA $0B
01:D549   8   8   AND #$7F
01:D54B   8   8   BEQ $01:D54F      ; Any parameter with low seven bits zero keeps eight.
01:D54D   8   8   LDX #$02          ; Any other low-seven-bit value selects two.
01:D54F   8   8   STX $27           ; Reuse the blink byte as budget.
01:D551   8   8   LDY $0A0B         ; Read the current weapon byte offset.
01:D554   8   8   BEQ $01:D55C      ; Zero uses the fallback scan.
01:D556   8   8   CPY #$12
01:D558   8   8   BCS $01:D55C      ; Values at least $12 also use fallback.
01:D55A   8   8   BRA $01:D564      ; Otherwise check the selected energy high byte.
```

### 01:D55C

Immediate scan and delayed release.

```asm
; Source    M   X   Instruction       Interpretation
01:D55C   8   8   JSR $D625         ; Distribute the budget by ascending offset in the same visit.
01:D55F   8   8   LDA #$04
01:D561   8   8   STA $01           ; Queue release on the next outer visit.
01:D563   8   8   RTS
```

### 01:D564

Start a timed refill only for a selected non-full weapon.

```asm
; Source    M   X   Instruction       Interpretation
01:D564   8   8   LDA $1FBA,Y
01:D567   8   8   AND #$3F          ; Ignore both high flag bits of the energy high byte.
01:D569   8   8   CMP #$1C
01:D56B   8   8   BEQ $01:D55C      ; Equality to 28 redirects the entire budget to the scan.
01:D56D   8   8   LDA #$02
01:D56F   8   8   STA $03           ; Choose timed substate two.
01:D571   8   8   LDA #$01
01:D573   8   8   STA $1F25         ; Set the first scheduler control byte.
01:D576   8   8   STA $1F26         ; Set $1F26.
01:D579   8   8   STA $1F27         ; Set $1F27.
01:D57C   8   8   STA $1F28         ; Switch the pickup loop to alternate processing.
01:D57F   8   8   STA $1F29         ; Set $1F29.
01:D582   8   8   STA $1F2A         ; Set $1F2A.
01:D585   8   8   STA $1F2B         ; Set the seventh control byte.
01:D588   8   8   STA $09E6         ; Set player +$0E.
01:D58B   8   8   LDA #$7F
01:D58D   8   8   STA $1F4F         ; Write the global $7F mask.
01:D590   8   8   LDA #$80
01:D592   8   8   TSB $00           ; Keep this slot eligible during alternate processing.
01:D594   8   8   LDA #$04
01:D596   8   8   STA $26           ; Delay the first increment by four visits.
01:D598   8   8   JSL $04D0E8       ; Call the player transition helper.
01:D59C   8   8   RTS
```

### 01:D59D

Apply one unit every fourth timed visit and pass only remaining whole budget to fallback.

```asm
; Source    M   X   Instruction       Interpretation
01:D59D   8   8   LDA $09FF
01:D5A0   8   8   AND #$7F
01:D5A2   8   8   BEQ $01:D5E5      ; Player death selects cleanup without applying a unit.
01:D5A4   8   8   DEC $26           ; Predecrement the recovery interval.
01:D5A6   8   8   BNE $01:D5E9      ; Nonzero returns without changing energy.
01:D5A8   8   8   LDA #$04
01:D5AA   8   8   STA $26           ; Reset to four.
01:D5AC   8   8   LDY $0A0B         ; Resample the selected offset at the award. There is no second local range check.
01:D5AF   8   8   REP #$21          ; Clear carry for word addition.
01:D5B1  16   8   LDA $1FB9,Y
01:D5B4  16   8   AND #$3FFF        ; Retain the low fourteen bits including the fraction.
01:D5B7  16   8   ADC #$0100        ; Add one Q8 energy unit.
01:D5BA  16   8   CMP #$1C00
01:D5BD  16   8   BCC $01:D5D3      ; A value below $1C00 skips the overflow logic.
01:D5BF  16   8   LDA $27
01:D5C1  16   8   AND #$00FF
01:D5C4  16   8   DEC A             ; Reserve one whole unit for the selected weapon.
01:D5C5  16   8   BEQ $01:D5CC      ; Skip the scan if that used the last whole unit.
01:D5C7  16   8   STA $27           ; Store the remaining budget as a word. The high byte also clears +$28.
01:D5C9  16   8   JSR $D625         ; Use the remaining whole units before committing the selected weapon. The caller here has word A.
01:D5CC  16   8   LDX #$04
01:D5CE  16   8   STX $03           ; Select cleanup at capacity.
01:D5D0  16   8   LDA #$1C00        ; Clamp to 28, dropping fractional excess on this route.
01:D5D3  16   8   ORA #$C000        ; Set both high flags.
01:D5D6  16   8   STA $1FB9,Y       ; Write the selected word after the optional scan.
01:D5D9  16   8   SEP #$20          ; Restore byte mode.
01:D5DB   8   8   LDA #$15
01:D5DD   8   8   JSL $01802B       ; Notify the shared service on an applied unit.
01:D5E1   8   8   DEC $27           ; Decrement the local byte after the store.
01:D5E3   8   8   BNE $01:D5E9      ; Nonzero returns with the previously selected substate intact.
01:D5E5   8   8   LDA #$04
01:D5E7   8   8   STA $03           ; Set cleanup substate four.
01:D5E9   8   8   RTS
```

### 01:D5EA

Clear controls on a separate cleanup visit.

```asm
; Source    M   X   Instruction       Interpretation
01:D5EA   8   8   STZ $1F25         ; Clear $1F25.
01:D5ED   8   8   STZ $1F26         ; Clear $1F26.
01:D5F0   8   8   STZ $1F27         ; Clear $1F27.
01:D5F3   8   8   STZ $1F28         ; Return the pickup loop to normal processing.
01:D5F6   8   8   STZ $1F29         ; Clear $1F29.
01:D5F9   8   8   STZ $1F2A         ; Clear $1F2A.
01:D5FC   8   8   STZ $1F2B         ; Clear $1F2B.
01:D5FF   8   8   STZ $1F4F         ; Clear the global mask.
01:D602   8   8   LDA #$04
01:D604   8   8   STA $01           ; Queue outer retirement.
01:D606   8   8   LDA #$80
01:D608   8   8   TRB $00           ; Clear the alternate eligibility bit.
01:D60A   8   8   JSL $04D130       ; Run the player release helper.
01:D60E   8   8   RTS
```

### 01:D60F

Ordinary retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:D60F   8   8   JSL $02D928       ; Enter the common clear after the marker-rearm prefix. This call retains byte indexes.
01:D613   8   8   RTS
```

### 01:D614

Terrain wrapper.

```asm
; Source    M   X   Instruction       Interpretation
01:D614   8   8   LDA $28
01:D616   8   8   BNE $01:D624      ; A nonzero attachment flag skips the entire pass.
01:D618   8   8   LDA $30
01:D61A   8   8   PHA               ; Save +$30.
01:D61B   8   8   STZ $30           ; Use zero during the collision pass.
01:D61D   8   8   JSL $04C0F7       ; Resolve terrain.
01:D621   8   8   PLA
01:D622   8   8   STA $30           ; Restore +$30.
01:D624   8   8   RTL
```

### 01:D625

Fallback scans eight weapon words in ascending order, retaining Q8 overflow.

```asm
; Source    M   X   Instruction       Interpretation
01:D625   8   8   PHP               ; Save status. The direct call enters with byte A. The selected-capacity branch enters with word A. Both use byte indexes.
01:D626   8   8   REP #$20
01:D628  16   8   STZ $0002         ; Zero the continuation flag.
01:D62B  16   8   LDA $27
01:D62D  16   8   AND #$00FF        ; Isolate the remaining whole-point budget.
01:D630  16   8   XBA               ; Convert it to Q8.
01:D631  16   8   STA $0000         ; Store pending energy in absolute scratch.
01:D634  16   8   LDX #$02          ; Start at displacement two.
01:D636  16   8   LDA $1FB9,X
01:D639  16   8   BIT #$4000        ; Require ownership bit fourteen.
01:D63C  16   8   BEQ $01:D66E      ; Skip unowned entries.
01:D63E  16   8   AND #$3FFF        ; Discard both flags.
01:D641  16   8   CMP #$1C00
01:D644  16   8   BCS $01:D66E      ; Skip entries already at or above capacity.
01:D646  16   8   ADC $0000         ; The preceding comparison left carry clear. Add the remaining energy.
01:D649  16   8   CMP #$1C00
01:D64C  16   8   BCC $01:D676      ; If below capacity, write the sum and stop.
01:D64E  16   8   SBC #$1C00        ; Subtract capacity with carry set and preserve fractional spill.
01:D651  16   8   STA $0000         ; Save overflow for the next entry.
01:D654  16   8   BEQ $01:D659      ; Exact fit skips the increment. A previous overflow flag can still be nonzero.
01:D656  16   8   INC $0002         ; Mark that the loop should continue.
01:D659  16   8   LDA #$1C00
01:D65C  16   8   ORA #$C000        ; Set both high flags.
01:D65F  16   8   STA $1FB9,X       ; Commit the scanned word, including the selected one if still eligible.
01:D662  16   8   LDA #$0016
01:D665  16   8   JSL $01802B       ; Notify after each committed scan entry.
01:D669  16   8   LDA $0002
01:D66C  16   8   BEQ $01:D674      ; A zero continuation flag stops the scan.
01:D66E  16   8   INX               ; Advance by one byte.
01:D66F  16   8   INX               ; Complete the word stride.
01:D670  16   8   CPX #$12
01:D672  16   8   BNE $01:D636      ; Stop at $12 exclusive.
01:D674  16   8   PLP               ; Restore the original caller width.
```

### 01:D675

Restore the direct caller.

```asm
; Source    M   X   Instruction       Interpretation
01:D675   8   8   RTS               ; RTS needs no width-dependent operand. The overflow caller returns here with word A.
```

### 01:D676

Partial final entry.

```asm
; Source    M   X   Instruction       Interpretation
01:D676  16   8   STZ $0002         ; Keep the newly computed sum in A and clear the continuation flag.
01:D679  16   8   BRA $01:D65C      ; Write the partial sum through the common flag-setting path.
```

### 01:D67B

Post-handler descriptor selection.

```asm
; Source    M   X   Instruction       Interpretation
01:D67B   8   8   REP #$10          ; Select word indexes, including after a marker-aware release.
01:D67D   8  16   LDA $28
01:D67F   8  16   BEQ $01:D688      ; Zero uses the normal size test.
01:D681   8  16   LDX #$D4DF        ; Choose the wide attached descriptor.
01:D684   8  16   STX $20           ; Store its word pointer.
01:D686   8  16   BRA $01:D696      ; Join the byte-index return.
```

### 01:D688

Normal pickup sizes use the low seven bits.

```asm
; Source    M   X   Instruction       Interpretation
01:D688   8  16   LDX #$D4D5        ; Start at the centered six-pixel radius descriptor.
01:D68B   8  16   LDA $0B
01:D68D   8  16   AND #$7F          ; Ignore the persistence sign.
01:D68F   8  16   BEQ $01:D694      ; Zero keeps the large bounds.
01:D691   8  16   LDX #$D4CB        ; Otherwise select a four-pixel radius.
01:D694   8  16   STX $20           ; Commit the descriptor.
01:D696   8  16   SEP #$10          ; Return with byte indexes.
01:D698   8   8   RTS
```

### 01:D699

Player eligibility and overlap.

```asm
; Source    M   X   Instruction       Interpretation
01:D699   8   8   LDA $0A8E
01:D69C   8   8   BNE $01:D6BA      ; A nonzero $0A8E rejects collection.
01:D69E   8   8   LDA $09FF
01:D6A1   8   8   AND #$7F
01:D6A3   8   8   BEQ $01:D6BA      ; Require a live player.
01:D6A5   8   8   LDA $1F1D
01:D6A8   8   8   BNE $01:D6BA      ; A set global block byte rejects contact.
01:D6AA   8   8   REP #$10
01:D6AC   8  16   LDX #$09D8        ; Use the player slot for the rectangle test.
01:D6AF   8  16   JSL $04CC5C       ; Check for overlap, receiving carry.
01:D6B3   8  16   SEP #$10          ; Return to byte indexes before branching.
01:D6B5   8   8   BCC $01:D6BA      ; No overlap returns zero.
01:D6B7   8   8   LDA #$01          ; An accepted overlap returns one.
01:D6B9   8   8   RTL
```

### 01:D6BA

Rejected contact.

```asm
; Source    M   X   Instruction       Interpretation
01:D6BA   8   8   LDA #$00          ; All gates share the zero return.
01:D6BC   8   8   RTL
```

## Sources

- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp/Engine/Entities/Items/BigAmmoRecover.cs`
- `XSharp/Engine/Entities/Items/SmallAmmoRecover.cs`
- `XSharp/Engine/Entities/Items/Item.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/PlayerWeapons.cs`
- `XSharpShared/Engine/Consts.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/05.xlevel`

## Open questions

- PlayerWeapons.StartWeaponEnergyRecovery rejects an absent or full selected weapon and RecoverWeaponEnergyStep stops at capacity. These methods retain the selected ID and have no equivalent ascending scan. This is a static difference, without gameplay validation.
- The exporter chooses large only for parameter $80. Native low bits also classify $00 as large, but the nine direct placements all use $80. Spawned drops, attachment writers and external changes to the selected offset were not exhaustively traced.
- The width at the status-saving fallback entry depends on its two callers. The ordinary byte entry is shown. Data pointers use the usual DB=$06. Exact scheduler timing, player transition internals and live collection were not tested.
