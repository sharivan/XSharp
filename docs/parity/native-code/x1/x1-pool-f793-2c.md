# X1 — First-form Sigma slash projectile $2C with four contact rectangles and alternating submission

Stage 12 event 1 places type 3 ID $65 at (128,176). During its combat phase $0A, action six attempts one hostile projectile $2C per positive script marker. The projectile directory is separate from the placement directory. The initial dispatch checks the owner through a stored record address. A zero low-seven-bit value at owner +$27 releases the child before setup or timing. With a live owner, setup installs a count of 20 and consumes its first unit immediately. Counts 19 through 1 each issue four contact calls in order, and only odd remaining counts enter the display routine. Reaching zero releases before any contact calls. Under uninterrupted normal dispatch this yields 19 contact-bearing visits, 76 contact calls and ten display attempts. These are static control-flow counts. Each call rechecks the previous display status, so the first four calls after a cleared slot see zero. A positive player hit increments $0C32, changing the target gate for later rectangles.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Producer direct page | +$03 | 1 | Parent action latch. The first visit selects a script. A negative marker later clears this latch. | `88:C89F`, `88:C8A3`, `88:CEF1` |
| Producer direct page | +$0F | 1 | Script marker. Zero returns, positive values request a child and negative values choose the next action. | `88:C8B3`, `88:C8B5`, `88:C8B7`, `88:C8B9` |
| Producer direct page | +$27 | 1 | The child follows its owner pointer to test the low seven HP bits before setup and on every later visit. | `88:82C4`, `88:82C6`, `88:82C8` |
| Producer direct page | +$36 | 1 | The producer initializes this byte to eight at action entry. | `88:C8AD` |
| Projectile record at D or child at X | +$00 | 1 | Occupancy. Allocation requires a zero word including +$01, then the producer increments only the low byte. A positive live byte selects display-only handling during the restricted pass. | `82:835D`, `88:C8C2`, `80:D4AB`, `80:D4CC`, `82:83A5` |
| Projectile record at D or child at X | +$01 | 1 | Local initialization latch. The routine tests zero versus nonzero and uses no child action table. | `88:82D0`, `88:82D4`, `82:83A5` |
| Projectile record at D or child at X | +$05 | 2 | Integer X copied from the parent on creation. The child controller contains no subsequent position update. | `88:C8D5`, `80:D4EB`, `82:80B7`, `84:9C2D` |
| Projectile record at D or child at X | +$08 | 2 | Integer Y copied from the parent on creation. The owner pointer is used for HP rather than for following motion. | `88:C8DA`, `80:D4EF`, `82:80C6`, `84:9C32` |
| Projectile record at D or child at X | +$0A | 1 | Hostile ID $2C in the $F793 directory. It is separate from the parent action and enemy ID. | `88:C8C7`, `80:D4F9`, `80:D4FD` |
| Projectile record at D or child at X | +$0C | 2 | Owner base obtained from TDC and stored as a little-endian word. On update the indirect read adds $27. No identity check accompanies the HP test. | `88:C8DD`, `88:C8DE`, `88:82C6` |
| Projectile record at D or child at X | +$0E | 1 | Prior camera status. $81 becomes one after the normal top-bit clear. Zero suppresses overlap, while the odd-count presentation gate can restore eligibility. | `80:D4F7`, `84:9B09`, `82:80D6`, `82:80DD`, `82:83A9` |
| Projectile record at D or child at X | +$11 | 1 | Bit six inherited from the parent. Setup ORs in $28. The overlap helper uses the saved bit six for the horizontal rectangle offset. | `88:C8CC`, `88:C8CE`, `88:82D8`, `84:9C3F`, `84:9C41`, `84:9C8E` |
| Projectile record at D or child at X | +$12 | 1 | Current control byte used to select the display queue. No explicit initialization of this field appears in the reviewed producer or child body. | `82:80E1`, `82:80E7` |
| Projectile record at D or child at X | +$16 | 1 | Child display index $A2. | `88:82DC` |
| Projectile record at D or child at X | +$18 | 1 | Child display companion initialized to $40. | `88:82E0` |
| Projectile record at D or child at X | +$20 | 2 | Four consecutive bank-$86 collision descriptor offsets installed in the same word. The fourth remains after contact processing. | `88:8303`, `88:8310`, `88:831D`, `88:832A`, `84:9C0F`, `84:9C47` |
| Projectile record at D or child at X | +$22 | 2 | Previous X snapshot on the normal scan only. | `80:D4ED` |
| Projectile record at D or child at X | +$24 | 2 | Previous Y snapshot on the normal scan only. | `80:D4F1` |
| Projectile record at D or child at X | +$26 | 1 | Nominal contact amount fourteen. A call count does not predict actual player HP loss. | `88:82EA` |
| Projectile record at D or child at X | +$27 | 1 | Local HP initially fourteen. The body test checks this full byte separately from the owner low-seven-bit check. | `88:82E8`, `84:9B05` |
| Projectile record at D or child at X | +$28 | 1 | Local combat byte cleared at initialization. | `88:82EE` |
| Projectile record at D or child at X | +$30 | 1 | Combat field initialized to fourteen. The body-contact entry does not gate on this field. | `88:82EC`, `84:9B03` |
| Projectile record at D or child at X | +$37 | 1 | Remaining controller visits. A pre-contact decrement turns the initial twenty into nineteen immediately. The low bit of the remaining value governs submission. | `88:82E4`, `88:82F6`, `88:82F8`, `88:8332`, `88:8334` |
| Low WRAM | $1F0C | 1 | Global suppression for body contact after the local HP and previous-status checks. | `84:9B0D`, `84:9B10` |
| Low WRAM | $0C30 | 1 | Secondary gate directing contact toward the Ride Armor record. | `84:9B17`, `84:9B1A` |
| Low WRAM | $0C32 | 1 | First target gate. Each of the four calls tests this byte again. | `84:9B12`, `84:9B15` |
| ROM bank $86 | $C3EF | 4 | Rectangle 1. Signed offsets (-11, 15) before orientation, with horizontal and vertical extents 28 and 4. Each record is four bytes. | `88:8300`, `88:8303`, `84:9C47`, `84:9C4E`, `84:9C59`, `84:9C80` |
| ROM bank $86 | $C3F3 | 4 | Rectangle 2. Signed offsets (-38, 2) before orientation, with horizontal and vertical extents 13 and 8. Each record is four bytes. | `88:830D`, `88:8310`, `84:9C47`, `84:9C4E`, `84:9C59`, `84:9C80` |
| ROM bank $86 | $C3F7 | 4 | Rectangle 3. Signed offsets (-48, -14) before orientation, with horizontal and vertical extents 13 and 8. Each record is four bytes. | `88:831A`, `88:831D`, `84:9C47`, `84:9C4E`, `84:9C59`, `84:9C80` |
| ROM bank $86 | $C3FB | 4 | Rectangle 4. Signed offsets (-43, -28) before orientation, with horizontal and vertical extents 7 and 4. Each record is four bytes. | `88:8327`, `88:832A`, `84:9C47`, `84:9C4E`, `84:9C59`, `84:9C80` |
| Producer direct page | +$01 | 1 | Parent primary phase $0A enters combat. It selects the combat dispatcher instead of a specific attack. | `88:C3B2`, `88:C3B4` |
| Producer direct page | +$02 | 1 | Combat action. Zero contains the approach test. A positive overlap can set six. A negative volley marker chooses eight or fourteen. | `88:C6C6`, `88:C7DB`, `88:CEEF` |
| Producer direct page | +$20 | 2 | Parent contact descriptor. The approach alternates environment and player tests. The post-action path restores a separate body descriptor. | `88:C7B4`, `88:C7CA`, `88:C6E0` |
| Producer direct page | +$33 | 1 | Approach duration byte checked after the movement call. Zero transfers to the alternative action selector before overlap. | `88:C7AB`, `88:C7AD` |
| Low WRAM | $1F14 | 1 | Mode selector sampled before this projectile scan. A nonzero value selects the broader restricted pass. | `80:D24D`, `80:D250` |
| Producer direct page | +$1A | 2 | Signed horizontal speed of plus or minus $0400 during approach. | `88:C76A`, `88:C771` |
| Low WRAM | $1F15 | 1 | Enemy scan selector sampled after the earlier projectile and item selectors. | `80:D267`, `80:D26A` |
| Low WRAM | $1F99 | 1 | Bit two enables the halving rule for ordinary player contact. | `84:9D3C`, `84:9D3F`, `84:9D43` |
| Low WRAM | $0BCF | 1 | Low seven bits contain player health. Zero and underflow take the lethal response. | `84:9D4B`, `84:9D54`, `84:9D5B`, `84:9D68` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F8D1` | `C4 82 88` | encoded | `88:82C4` | `80:F8D0` | Long operand identifying the assigned actor entry. |
| `80:F7EB` | `D0 F8` | `80` | `80:F8D0` | `80:D4FD` | Directory ID $2C uses a two-byte slot in program bank $80. |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Dispatch after recording normal coordinates. |
| `80:D4CF` | `F3 D4` | `80` | `80:D4F3` | `80:D4CE` | Bypass the snapshot on negative restricted-pass records. |
| `80:D4D8` | `B4 80 82` | encoded | `82:80B4` | `80:D4D7` | Direct display request for eligible positive records. |
| `88:82CD` | `A3 83 82` | encoded | `82:83A3` | `88:82CC` | Owner no longer qualifies. |
| `88:82F3` | `07 8F 84` | encoded | `84:8F07` | `88:82F2` | Initialize the script with selector one. |
| `88:82FB` | `A3 83 82` | encoded | `82:83A3` | `88:82FA` | Count exhausted. |
| `88:8338` | `B4 80 82` | encoded | `82:80B4` | `88:8337` | Submit on an odd count. |
| `88:8308` | `03 9B 84` | encoded | `84:9B03` | `88:8307` | Contact with rectangle 1 using the current +$20 word. |
| `88:8315` | `03 9B 84` | encoded | `84:9B03` | `88:8314` | Contact with rectangle 2 using the current +$20 word. |
| `88:8322` | `03 9B 84` | encoded | `84:9B03` | `88:8321` | Contact with rectangle 3 using the current +$20 word. |
| `88:832F` | `03 9B 84` | encoded | `84:9B03` | `88:832E` | Contact with rectangle 4 using the current +$20 word. |
| `88:C8A8` | `07 8F 84` | encoded | `84:8F07` | `88:C8A7` | Install the parent script. |
| `88:C8B0` | `EA 8E 84` | encoded | `84:8EEA` | `88:C8AF` | Advance it before testing its marker. |
| `88:C8BA` | `E1 CE` | `88` | `88:CEE1` | `88:C8B9` | Parent transition on a negative marker. |
| `88:C8BD` | `58 83 82` | encoded | `82:8358` | `88:C8BC` | Allocate exactly one hostile record. |
| `88:C8E6` | `A2 88 80` | encoded | `80:88A2` | `88:C8E5` | Trailing request common to allocation success and failure. |
| `84:9B20` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B1F` | Compare with player. |
| `84:9B26` | `07 9D` | `84` | `84:9D07` | `84:9B25` | Player response. |
| `84:9B36` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B35` | Compare with Ride Armor. |
| `84:9B3C` | `7E 9D` | `84` | `84:9D7E` | `84:9B3B` | Vehicle response. |
| `88:CEE2` | `86 90 84` | encoded | `84:9086` | `88:CEE1` | One random draw on departure from the parent action. |
| `80:D253` | `C0 D4` | `80` | `80:D4C0` | `80:D252` | Restricted projectile scan. |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Normal projectile scan. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Parent directory lookup. |
| `80:FBC1` | `B2 C3 88` | encoded | `88:C3B2` | `80:FBC0` | Three-byte operand for the parent. |
| `88:C6EC` | `43 9B 84` | encoded | `84:9B43` | `88:C6EB` | Post-action body weapon probe. |
| `88:C7A8` | `3E 82 82` | encoded | `82:823E` | `88:C7A7` | Parent movement. |
| `88:C7B9` | `BE 91 84` | encoded | `84:91BE` | `88:C7B8` | Environment probe. |
| `88:C7C3` | `E1 CE` | `88` | `88:CEE1` | `88:C7C2` | Alternative to entering the volley. |
| `88:C7D2` | `0E 9C 84` | encoded | `84:9C0E` | `88:C7D1` | Approach overlap with the player. |
| `80:F9BD` | `C0 FB` | `80` | `80:FBC0` | `80:D55A` | Enemy ID $65 uses $F8F3 plus $CA. |
| `88:C3C1` | `C0 C6` | `88` | `88:C6C0` | `88:C3B4` | Parent phase $0A enters combat. |
| `88:C73D` | `4D C7` | `88` | `88:C74D` | `88:C6C8` | Action zero enters the approach substate dispatcher. |
| `88:C756` | `A7 C7` | `88` | `88:C7A7` | `88:C74F` | Offset four reaches the moving proximity check. |
| `88:C743` | `9F C8` | `88` | `88:C89F` | `88:C6C8` | Action six runs the producer. |
| `80:D260` | `16 D3` | `80` | `80:D316` | `80:D25F` | Restricted items. |
| `80:D265` | `F4 D2` | `80` | `80:D2F4` | `80:D264` | Ordinary items. |
| `80:D26D` | `1D D5` | `80` | `80:D51D` | `80:D26C` | Restricted enemies. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Ordinary enemies. |
| `88:C6B9` | `FE 9F 84` | encoded | `84:9FFE` | `88:C6B8` | Parent combat setup helper. |
| `88:C6BD` | `B4 80 82` | encoded | `82:80B4` | `88:C6BC` | Submit the parent before the next combat dispatch. |
| `88:C752` | `58 C7` | `88` | `88:C758` | `88:C74F` | Substate zero sets direction, speed and duration. |
| `88:C754` | `96 C7` | `88` | `88:C796` | `88:C74F` | Substate two waits for the marker. |
| `88:C759` | `9B AC 84` | encoded | `84:AC9B` | `88:C758` | Approach facing helper. |
| `88:C78C` | `07 8F 84` | encoded | `84:8F07` | `88:C78B` | Approach script selection. |
| `88:C797` | `EA 8E 84` | encoded | `84:8EEA` | `88:C796` | Approach script advance. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D4E9

Capture old coordinates before dispatching a hostile projectile.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20          ; Widen A while X remains narrow.
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Save the old integer X.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Save the old integer Y.
80:D4F3  16   8   SEP #$20          ; Restricted dispatch may enter here, bypassing both snapshots.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear bit seven of local status.
80:D4F9   8   8   LDA $0A           ; Read the local ID.
80:D4FB   8   8   ASL A             ; Double to a byte displacement.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; ID $2C selects word $80:F7EB.
```

### 80:F8D0

Same-bank trampoline to the assigned controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F8D0   8   8   JSL $8882C4       ; Enter the banked controller with the current record in D.
80:F8D4   8   8   RTS               ; Return to the dispatch caller.
```

### 88:82C4

Validate the owner before checking whether this is the first visit.

```asm
; Source    M   X   Instruction       Interpretation
88:82C4   8   8   LDY #$27          ; Byte Y selects offset $27 in the linked record.
88:82C6   8   8   LDA ($0C),Y       ; Follow the word stored at +$0C in the current data bank.
88:82C8   8   8   AND #$7F          ; Ignore the high bit of the owner byte.
88:82CA   8   8   BNE $88:82D0      ; Any remaining bit admits setup or countdown.
88:82CC   8   8   JML $8283A3       ; A zero low-seven-bit value takes the release tail immediately.
```

### 80:D4A3

Normal pass over the eight hostile projectile records.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; Begin at the first slot, $1428.
80:D4A8  16   8   TCD               ; Set D to the record base.
80:D4A9  16   8   SEP #$30          ; Force byte A and indices before the live test.
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Empty records skip dispatch.
80:D4AF   8   8   JSR $D4E9         ; Run the normal slot helper.
80:D4B2   8   8   REP #$21          ; Widen A and clear carry for the stride.
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Advance by $40.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Continue below the exclusive boundary $1628.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4C0

Restricted pass over the larger interval beginning at $1228.

```asm
; Source    M   X   Instruction       Interpretation
80:D4C0   8   8   REP #$20
80:D4C2  16   8   LDA #$1228        ; This pass also covers the preceding eight records.
80:D4C5  16   8   TCD
80:D4C6  16   8   SEP #$30
80:D4C8   8   8   LDA $00
80:D4CA   8   8   BEQ $80:D4DB      ; Skip unused slots.
80:D4CC   8   8   BPL $80:D4D3      ; Positive live bytes take the display-only branch.
80:D4CE   8   8   JSR $D4F3         ; Negative live bytes may dispatch without a snapshot.
80:D4D1   8   8   BRA $80:D4DB      ; Resume scanning.
```

### 80:D4D3

Restricted display and loop continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:D4D3   8   8   LDA $0E
80:D4D5   8   8   BPL $80:D4DB      ; A clear bit seven in +$0E skips display.
80:D4D7   8   8   JSL $8280B4       ; Otherwise a positive live record may resubmit without decrementing its timer.
80:D4DB   8   8   REP #$21
80:D4DD  16   8   TDC
80:D4DE  16   8   ADC #$0040        ; Maintain $40-byte strides.
80:D4E1  16   8   CMP #$1628
80:D4E4  16   8   BCC $80:D4C5      ; Loop through the end of the hostile pool.
80:D4E6  16   8   SEP #$30
80:D4E8   8   8   RTS
```

### 88:82D0

One-time setup falls through to countdown on this very visit.

```asm
; Source    M   X   Instruction       Interpretation
88:82D0   8   8   LDA $01
88:82D2   8   8   BNE $88:82F6      ; Nonzero latch enters the common decrement.
88:82D4   8   8   INC $01           ; Mark setup complete.
88:82D6   8   8   LDA #$28
88:82D8   8   8   TSB $11           ; Merge $28 with the facing bit supplied by the producer.
88:82DA   8   8   LDA #$A2
88:82DC   8   8   STA $16           ; Select display index $A2.
88:82DE   8   8   LDA #$40
88:82E0   8   8   STA $18           ; Store companion value $40.
88:82E2   8   8   LDA #$14
88:82E4   8   8   STA $37           ; Seed the counter with twenty.
88:82E6   8   8   LDA #$0E
88:82E8   8   8   STA $27           ; Write local HP fourteen.
88:82EA   8   8   STA $26           ; Set the body contact amount to fourteen.
88:82EC   8   8   STA $30           ; Set the additional combat byte to fourteen.
88:82EE   8   8   STZ $28           ; Clear the neighboring combat field.
88:82F0   8   8   LDA #$01
88:82F2   8   8   JSL $848F07       ; Select script one.
```

### 88:82F6

Consume a visit before any of the four contact tests.

```asm
; Source    M   X   Instruction       Interpretation
88:82F6   8   8   DEC $37           ; Decrement even on setup.
88:82F8   8   8   BNE $88:82FE      ; Results 19 through one permit contact.
88:82FA   8   8   JML $8283A3       ; Zero releases immediately without a last presentation.
```

### 88:82FE

First collision descriptor.

```asm
; Source    M   X   Instruction       Interpretation
88:82FE   8   8   REP #$20          ; Widen A only for the two-byte pointer.
88:8300  16   8   LDA #$C3EF
88:8303  16   8   STA $20           ; Set +$20 to $C3EF.
88:8305  16   8   SEP #$20          ; Restore byte A before contact.
88:8307   8   8   JSL $849B03       ; Attempt contact with the first rectangle.
```

### 88:830B

Second collision descriptor.

```asm
; Source    M   X   Instruction       Interpretation
88:830B   8   8   REP #$20
88:830D  16   8   LDA #$C3F3        ; Select $C3F3, four bytes after the first record.
88:8310  16   8   STA $20           ; Replace the local descriptor.
88:8312  16   8   SEP #$20
88:8314   8   8   JSL $849B03       ; Call the same service without testing the previous result.
```

### 88:8318

Third collision descriptor.

```asm
; Source    M   X   Instruction       Interpretation
88:8318   8   8   REP #$20
88:831A  16   8   LDA #$C3F7        ; Select $C3F7.
88:831D  16   8   STA $20           ; Write the third offset.
88:831F  16   8   SEP #$20
88:8321   8   8   JSL $849B03       ; Test again against current target state.
```

### 88:8325

Fourth collision descriptor.

```asm
; Source    M   X   Instruction       Interpretation
88:8325   8   8   REP #$20
88:8327  16   8   LDA #$C3FB        ; Select $C3FB.
88:832A  16   8   STA $20           ; Leave the last offset installed.
88:832C  16   8   SEP #$20
88:832E   8   8   JSL $849B03       ; Make the fourth attempt, still before display admission.
```

### 88:8332

Alternate presentation only after all contact calls.

```asm
; Source    M   X   Instruction       Interpretation
88:8332   8   8   LDA $37           ; Reload the remaining count.
88:8334   8   8   LSR A             ; Shift its low bit into carry without modifying memory.
88:8335   8   8   BCC $88:833B      ; Even results return directly.
88:8337   8   8   JML $8280B4       ; Odd results enter the common camera and display helper.
```

### 88:833B

Even-count return.

```asm
; Source    M   X   Instruction       Interpretation
88:833B   8   8   RTL               ; The normal scheduler already cleared status bit seven. No fresh camera check occurs here.
```

### 82:83A3

Release after owner loss or timeout.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear live and setup bytes together.
82:83A7  16   8   STZ $02           ; Clear the next word.
82:83A9  16   8   STZ $0E           ; Clear display status and script flags.
82:83AB  16   8   STZ $2C           ; Clear the auxiliary pair at +$2C.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL               ; Return through the long-call bridge. The pointer at +$0C and the timer are outside these clears.
```

### 88:C89F

Initialize the parent action only once.

```asm
; Source    M   X   Instruction       Interpretation
88:C89F   8   8   LDA $03
88:C8A1   8   8   BNE $88:C8AF      ; A nonzero action latch skips the initial writes.
88:C8A3   8   8   INC $03           ; Set the latch.
88:C8A5   8   8   LDA #$05
88:C8A7   8   8   JSL $848F07       ; Select script five.
88:C8AB   8   8   LDA #$08
88:C8AD   8   8   STA $36           ; Seed parent +$36 with eight.
```

### 88:C8AF

Advance the parent script and test its new marker.

```asm
; Source    M   X   Instruction       Interpretation
88:C8AF   8   8   JSL $848EEA       ; Process the current parent script step.
88:C8B3   8   8   LDA $0F
88:C8B5   8   8   BEQ $88:C8E9      ; Zero returns without a child request.
88:C8B7   8   8   BPL $88:C8BC      ; A positive nonzero marker requests a single child.
88:C8B9   8   8   JMP $CEE1         ; A negative marker changes parent behavior without allocation.
```

### 88:C8BC

Request one hostile projectile.

```asm
; Source    M   X   Instruction       Interpretation
88:C8BC   8   8   JSL $828358       ; The allocator forces both widths to words and returns byte A with word X.
```

### 88:C8C0

Initialize the live byte, type and facing only on success.

```asm
; Source    M   X   Instruction       Interpretation
88:C8C0   8  16   BNE $88:C8E1      ; Failure skips all child writes and reaches the same trailing request.
88:C8C2   8  16   INC $0000,X       ; Increment the free record low byte from zero to one.
88:C8C5   8  16   LDA #$2C
88:C8C7   8  16   STA $000A,X       ; Write the pool-local ID $2C.
88:C8CA   8  16   LDA $11
88:C8CC   8  16   AND #$40          ; Keep only parent bit six.
88:C8CE   8  16   STA $0011,X       ; Write that single bit to child +$11.
```

### 88:C8D1

Copy an integer spawn position and a live owner reference.

```asm
; Source    M   X   Instruction       Interpretation
88:C8D1   8  16   REP #$20          ; Widen A for integer coordinates.
88:C8D3  16  16   LDA $05
88:C8D5  16  16   STA $0005,X       ; Store parent X at child +$05.
88:C8D8  16  16   LDA $08
88:C8DA  16  16   STA $0008,X       ; Store parent Y at child +$08.
88:C8DD  16  16   TDC               ; Obtain the owner record base from D.
88:C8DE  16  16   STA $000C,X       ; Store it at child +$0C. The child later adds $27 indirectly.
```

### 88:C8E1

Converge success and exhaustion without retrying here.

```asm
; Source    M   X   Instruction       Interpretation
88:C8E1  16  16   SEP #$30          ; Normalize both widths, including on the failure edge with byte A.
88:C8E3   8   8   LDA #$50
88:C8E5   8   8   JSL $8088A2       ; Issue control request $50 even if the pool was full.
88:C8E9   8   8   RTS               ; A zero script marker skips the request and joins only at the return.
```

### 82:8358

Find a vacant 64-byte hostile projectile record.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30          ; Force word A and word indices.
82:835A  16  16   LDX #$1428        ; Begin at $1428, matching the normal scanner.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; The combined occupancy and setup word must be zero.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Advance X by $40.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Continue while below $1628.
82:836D  16  16   SEP #$20          ; Return to byte A while keeping word X.
82:836F   8  16   LDA #$01          ; Exhaustion reports one with Z clear.
82:8371   8  16   RTL
```

### 82:833B

Return the selected free record.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and byte A without narrowing X.
82:833D   8  16   RTL               ; X still holds the free base.
```

### 84:9B03

Shared body-contact gate, repeated independently for every rectangle.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10          ; Widen X for a candidate record address.
84:9B05   8  16   LDA $27
84:9B07   8  16   BEQ $84:9B79      ; Zero child HP takes another exit.
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; A zero previous display status skips overlap.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; A nonzero global also blocks the probe.
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28      ; The first player gate can redirect to Ride Armor.
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28      ; The second gate can also redirect.
84:9B1C   8  16   LDX #$0BA8        ; Otherwise choose player base $0BA8.
84:9B1F   8  16   JSL $849C0E       ; Test overlap through the current +$20.
84:9B23   8  16   BCC $84:9B3E      ; Clear carry returns a miss.
84:9B25   8  16   JMP $9D07         ; Transfer successful player contact to the response routine.
```

### 84:9B28

Ride Armor route selected by the two player gates.

```asm
; Source    M   X   Instruction       Interpretation
84:9B28   8  16   LDA $0E18
84:9B2B   8  16   BEQ $84:9B3E      ; The alternate record must be occupied.
84:9B2D   8  16   LDA $0E48
84:9B30   8  16   BNE $84:9B3E      ; The additional status byte must be zero.
84:9B32   8  16   LDX #$0E18        ; Use the alternate base $0E18.
84:9B35   8  16   JSL $849C0E       ; Test the same rectangle against that record.
84:9B39   8  16   BCC $84:9B3E      ; A miss returns directly without retrying the player.
84:9B3B   8  16   JMP $9D7E         ; Transfer overlap to the vehicle response.
```

### 84:9B3E

Ordinary miss or suppression.

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10          ; Restore byte indices.
84:9B40   8   8   LDA #$00          ; Return zero.
84:9B42   8   8   RTL               ; The projectile does not branch on this result.
```

### 82:80B4

Camera gate reached at odd remaining counts.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D         ; Subtract the camera X word.
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140        ; Compare biased X to 320.
82:80C3  16   8   BCS $82:80D4      ; A horizontal miss bypasses Y.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50         ; Subtract camera Y.
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100        ; Compare biased Y to 256.
82:80D2  16   8   BCC $82:80D9      ; Inside the gate, X ranges from -32 to 287 and Y from -16 to 239.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Failure clears +$0E without directly changing the timer or occupancy.
82:80D8   8   8   RTL               ; The next body contact calls will see this zero until a successful submission.
```

### 82:80D9

Admit the position and select the display path.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Write $81 before queue selection. The next normal dispatch clears only bit seven, leaving one.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Use the display control at +$12.
82:80E3   8   8   BPL $82:80E7      ; Nonnegative controls are direct byte offsets.
82:80E5   8   8   LDX #$0A          ; Negative controls select offset ten.
82:80E7   8   8   JMP ($80EA,X)     ; Dispatch through program-bank words.
```

### 88:CEE1

Leave the firing action on a negative script marker.

```asm
; Source    M   X   Instruction       Interpretation
88:CEE1   8   8   JSL $849086       ; Advance the shared random generator.
88:CEE5   8   8   AND #$0F          ; Retain four low bits.
88:CEE7   8   8   CMP #$06          ; Compare the nibble to six.
88:CEE9   8   8   LDA #$0E
88:CEEB   8   8   BCC $88:CEEF      ; Values zero through five keep action $0E.
88:CEED   8   8   LDA #$08          ; The other ten values select action eight.
88:CEEF   8   8   STA $02           ; Commit the next parent action.
88:CEF1   8   8   STZ $03           ; Clear its local entry latch.
88:CEF3   8   8   RTS               ; Return without requesting a child.
```

### 80:801B

Normal data-bank setup used to interpret short ROM references.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Select bank $86.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Pull it into DBR. The low WRAM mirror still supplies the object records.
```

### 84:9C0E

Resolve the local contact word.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20           ; Read the current projectile descriptor through word Y.
84:9C11   8  16   BNE $84:9C16      ; A present descriptor continues.
84:9C13   8  16   PLY
84:9C14   8  16   CLC               ; Zero returns carry clear.
84:9C15   8  16   RTL
```

### 84:9C16

Require a descriptor at the selected target as well.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X       ; Read the target descriptor offset.
84:9C19   8  16   BNE $84:9C1E      ; Both rectangles must be present.
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC               ; A zero counterpart returns carry clear.
84:9C1D   8  16   RTL
```

### 84:9C1E

Resolve the two descriptors and sum their extents.

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X
84:9C24  16  16   STA $0004         ; Save target X.
84:9C27  16  16   LDA $0008,X
84:9C2A  16  16   STA $0006         ; Save target Y.
84:9C2D  16  16   LDA $05
84:9C2F  16  16   STA $000C         ; Save projectile X.
84:9C32  16  16   LDA $08
84:9C34  16  16   STA $000E         ; Save projectile Y.
84:9C37  16  16   SEP #$20
84:9C39   8  16   LDA $0011,X
84:9C3C   8  16   STA $0008         ; Save target orientation.
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009         ; Save projectile orientation.
84:9C44   8  16   LDY $0020,X       ; Y indexes the target descriptor.
84:9C47   8  16   LDX $20           ; X indexes the current one of four projectile descriptors.
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Select D zero for shared scratch calculations.
84:9C4E   8  16   LDA $0002,X       ; Read the projectile horizontal extent.
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y       ; Add the target horizontal extent.
84:9C55   8  16   STA $00           ; Store the byte sum.
84:9C57   8  16   STZ $01           ; Zero its high byte.
84:9C59   8  16   LDA $0003,X       ; Read the vertical extent.
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y       ; Add the target vertical extent.
84:9C60   8  16   STA $02           ; Store the byte sum.
84:9C62   8  16   STZ $03           ; Clear its high byte.
```

### 84:9C64

Sign-extend the two horizontal descriptor offsets.

```asm
; Source    M   X   Instruction       Interpretation
84:9C64   8  16   REP #$21          ; Widen A and clear carry.
84:9C66  16  16   LDA $0000,Y
84:9C69  16  16   AND #$00FF
84:9C6C  16  16   BIT #$0080
84:9C6F  16  16   BEQ $84:9C74      ; Skip extension for nonnegative target values.
84:9C71  16  16   ORA #$FF00        ; Extend a negative signed byte.
84:9C74  16  16   BIT $07
84:9C76  16  16   BVC $84:9C7C      ; The target orientation governs horizontal negation.
84:9C78  16  16   EOR #$FFFF
84:9C7B  16  16   INC A
84:9C7C  16  16   STA $0A           ; Save the resolved target X offset.
84:9C7E  16  16   STZ $10           ; Clear the temporary word.
84:9C80  16  16   LDA $0000,X       ; Read the projectile X offset at descriptor byte zero.
84:9C83  16  16   AND #$00FF
84:9C86  16  16   BIT #$0080
84:9C89  16  16   BEQ $84:9C8E      ; Skip sign extension for nonnegative values.
84:9C8B  16  16   ORA #$FF00        ; Extend a negative projectile offset.
84:9C8E  16  16   BIT $08           ; Bit six of the saved projectile orientation enters V.
```

### 84:9C90

Mirror the X offset, then require inclusive overlap on both axes.

```asm
; Source    M   X   Instruction       Interpretation
84:9C90  16  16   BVC $84:9C96      ; Bit six clear keeps the projectile descriptor X offset.
84:9C92  16  16   EOR #$FFFF
84:9C95  16  16   INC A             ; Otherwise complete its modular negation.
84:9C96  16  16   ADC $0C           ; Add the projectile integer center.
84:9C98  16  16   SEC
84:9C99  16  16   SBC $04
84:9C9B  16  16   SEC
84:9C9C  16  16   SBC $0A           ; Subtract the target offset after removing its position.
84:9C9E  16  16   BPL $84:9CA6      ; Nonnegative separation bypasses magnitude conversion.
84:9CA0  16  16   DEC $10           ; Retain the sign in scratch.
84:9CA2  16  16   EOR #$FFFF
84:9CA5  16  16   INC A
84:9CA6  16  16   STA $04           ; Store absolute X separation.
84:9CA8  16  16   LDA $00
84:9CAA  16  16   SEC
84:9CAB  16  16   SBC $04           ; Subtract it from the combined extent. Carry includes exact equality.
84:9CAD  16  16   INC A
84:9CAE  16  16   STA $04           ; Store the incremented overlap depth.
84:9CB0  16  16   BIT $0F
84:9CB2  16  16   BMI $84:9CB8      ; Use the recorded sign to orient the result.
84:9CB4  16  16   EOR #$FFFF
84:9CB7  16  16   INC A
84:9CB8  16  16   STA $00           ; Save the oriented horizontal correction.
84:9CBA  16  16   BCC $84:9D01      ; Clear carry exits before reading Y.
84:9CBC  16  16   LDA $0001,Y       ; Load the target Y offset from byte one.
84:9CBF  16  16   AND #$00FF
84:9CC2  16  16   BIT #$0080
84:9CC5  16  16   BEQ $84:9CCA      ; Nonnegative offsets need no extension.
84:9CC7  16  16   ORA #$FF00
84:9CCA  16  16   STA $0A           ; Store the target offset.
84:9CCC  16  16   STZ $10           ; Clear the sign scratch.
84:9CCE  16  16   LDA $0001,X       ; Read projectile Y from the second descriptor byte.
84:9CD1  16  16   AND #$00FF
84:9CD4  16  16   BIT #$0080
84:9CD7  16  16   BEQ $84:9CDC      ; Skip extension for a positive or zero offset.
84:9CD9  16  16   ORA #$FF00
84:9CDC  16  16   CLC
84:9CDD  16  16   ADC $0E           ; Add the projectile center without horizontal mirroring.
84:9CDF  16  16   SEC
84:9CE0  16  16   SBC $06
84:9CE2  16  16   SEC
84:9CE3  16  16   SBC $0A           ; Finish subtracting the target center and signed offset.
84:9CE5  16  16   BPL $84:9CED      ; Keep a nonnegative separation.
84:9CE7  16  16   DEC $10           ; Record a negative separation.
84:9CE9  16  16   EOR #$FFFF
84:9CEC  16  16   INC A
84:9CED  16  16   STA $06           ; Save its absolute value.
84:9CEF  16  16   LDA $02
84:9CF1  16  16   SEC
84:9CF2  16  16   SBC $06           ; Compare against the combined vertical extent by subtraction.
84:9CF4  16  16   INC A
84:9CF5  16  16   STA $06           ; Store the incremented depth while leaving carry intact.
84:9CF7  16  16   BIT $0F
84:9CF9  16  16   BMI $84:9CFF      ; Orient the correction by the recorded sign.
84:9CFB  16  16   EOR #$FFFF
84:9CFE  16  16   INC A
84:9CFF  16  16   STA $02           ; Write the signed vertical correction.
84:9D01  16  16   SEP #$20
84:9D03   8  16   PLD               ; Restore the original direct page.
84:9D04   8  16   PLX
84:9D05   8  16   PLY
84:9D06   8  16   RTL               ; Return overlap in carry.
```

### 84:9B79

Exit when child HP is zero.

```asm
; Source    M   X   Instruction       Interpretation
84:9B79   8  16   SEP #$30          ; Normalize both widths.
84:9B7B   8   8   LDA #$00          ; Return zero.
84:9B7D   8   8   RTL               ; The projectile proceeds to its next contact or parity test.
```

### 80:D24D

Select projectile scan mode before the enemy scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14         ; Read the projectile scheduler selector.
80:D250   8   8   BEQ $80:D257      ; Zero requests ordinary dispatch.
80:D252   8   8   JSR $D4C0         ; Otherwise use the restricted interval.
80:D255   8   8   BRA $80:D25A      ; Continue to the next group.
```

### 80:D257

Request ordinary projectile processing.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; This pass precedes the producer in the ordinary enemy scan.
```

### 80:D500

Normal enemy scan containing the parent.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Begin at $0E68.
80:D505  16   8   TCD               ; Select the record as direct page.
80:D506  16   8   SEP #$30          ; Establish byte widths.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Empty slots skip the call.
80:D50C   8   8   JSR $D546         ; Perform the ordinary enemy directory lookup.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Each record spans $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; The exclusive boundary is $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Use the enemy directory, distinct from the projectile table.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save old parent X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save old parent Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the old submission flag.
80:D556   8   8   LDA $0A           ; Read the type 3 ID.
80:D558   8   8   ASL A             ; Double for a word slot.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Select the handler through bank $80.
```

### 80:FBC0

Parent bridge for type 3 ID $65.

```asm
; Source    M   X   Instruction       Interpretation
80:FBC0   8   8   JSL $88C3B2       ; Call the original controller in bank $88.
80:FBC4   8   8   RTS               ; Return to the enemy scan.
```

### 88:C3B2

Separate the primary parent phase from other selectors.

```asm
; Source    M   X   Instruction       Interpretation
88:C3B2   8   8   LDX $01           ; Load the primary byte offset.
88:C3B4   8   8   JMP ($C3B7,X)     ; Combat phase $0A uses the sixth word in this table.
```

### 88:C6C0

Find the active combat action.

```asm
; Source    M   X   Instruction       Interpretation
88:C6C0   8   8   LDA $34
88:C6C2   8   8   TSB $11           ; Restore saved attribute bits.
88:C6C4   8   8   STZ $30           ; Clear the combat gate before running an action.
88:C6C6   8   8   LDX $02           ; Load the independent action offset.
88:C6C8   8   8   JSR ($C73D,X)     ; Action six selects the fourth word, $88:C743.
```

### 88:C6CB

After the action, select the body descriptor independently of the child.

```asm
; Source    M   X   Instruction       Interpretation
88:C6CB   8   8   LDA #$12
88:C6CD   8   8   LDX $35           ; Test the hurt countdown.
88:C6CF   8   8   BEQ $88:C6D3      ; Zero retains the default value.
88:C6D1   8   8   LDA #$05
88:C6D3   8   8   STA $28           ; Set the local combat response byte.
88:C6D5   8   8   REP #$20
88:C6D7  16   8   LDA $36
88:C6D9  16   8   AND #$00FF        ; Retain only the low byte of the parent selector.
88:C6DC  16   8   CLC
88:C6DD  16   8   ADC #$D787        ; Add it as a byte displacement to $D787.
88:C6E0  16   8   STA $20           ; Store the parent descriptor word. Action six set the displacement to eight.
88:C6E2  16   8   SEP #$20          ; Restore byte A.
```

### 88:C6E4

The body checks its own hit status after the volley action.

```asm
; Source    M   X   Instruction       Interpretation
88:C6E4   8   8   LDA $0BCF
88:C6E7   8   8   AND #$7F
88:C6E9   8   8   BEQ $88:C722      ; A player with no remaining HP skips the weapon probe.
88:C6EB   8   8   JSL $849B43       ; Otherwise invoke the body weapon scan.
88:C6EF   8   8   BEQ $88:C722      ; A miss joins normal cleanup.
88:C6F1   8   8   BPL $88:C718      ; A positive response enters hurt processing.
```

### 88:C74D

The approach action contains its own substate table.

```asm
; Source    M   X   Instruction       Interpretation
88:C74D   8   8   LDX $03           ; Use the parent action latch as an even offset in this action.
88:C74F   8   8   JMP ($C752,X)     ; The third word selects the approach contact check.
```

### 88:C7A7

Gate the approach overlap by duration and environment.

```asm
; Source    M   X   Instruction       Interpretation
88:C7A7   8   8   JSL $82823E       ; Update the moving parent.
88:C7AB   8   8   DEC $33           ; Decrement the approach counter.
88:C7AD   8   8   BEQ $88:C7C2      ; Zero takes the alternate action choice.
88:C7AF   8   8   REP #$20
88:C7B1  16   8   LDA #$D77D
88:C7B4  16   8   STA $20           ; Install the environment probe descriptor.
88:C7B6  16   8   SEP #$20
88:C7B8   8   8   JSL $8491BE       ; Run the probe.
88:C7BC   8   8   LDA $2B
88:C7BE   8   8   AND #$03
88:C7C0   8   8   BEQ $88:C7C5      ; Both low bits clear permits testing the player.
88:C7C2   8   8   JMP $CEE1         ; Other results use the random action chooser.
```

### 88:C7C5

Player overlap can request action six.

```asm
; Source    M   X   Instruction       Interpretation
88:C7C5   8   8   REP #$30
88:C7C7  16  16   LDA #$D7A1
88:C7CA  16  16   STA $20           ; Install $D7A1 as the parent overlap descriptor.
88:C7CC  16  16   SEP #$20
88:C7CE   8  16   LDX #$0BA8        ; Select player record $0BA8.
88:C7D1   8  16   JSL $849C0E       ; Request overlap.
88:C7D5   8  16   SEP #$10          ; Narrow the index registers without changing carry.
88:C7D7   8   8   BCC $88:C7DF      ; A miss leaves the current action in place.
88:C7D9   8   8   LDA #$06
88:C7DB   8   8   STA $02           ; On overlap set action six.
88:C7DD   8   8   STZ $03           ; Clear the action latch so the next action visit initializes script five.
88:C7DF   8   8   RTS
```

### 80:D25A

Select an intervening item pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D25A   8   8   LDX $1F16
80:D25D   8   8   BEQ $80:D264      ; Zero selects ordinary items.
80:D25F   8   8   JSR $D316         ; Nonzero takes restricted items.
80:D262   8   8   BRA $80:D267      ; Proceed to the enemy selector.
```

### 80:D264

Run ordinary items.

```asm
; Source    M   X   Instruction       Interpretation
80:D264   8   8   JSR $D2F4         ; The normal enemy test follows this item pass.
```

### 80:D267

Select the enemy pass after projectile processing.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; Zero takes the ordinary enemy scan.
80:D26C   8   8   JSR $D51D         ; Nonzero invokes the restricted one.
80:D26F   8   8   BRA $80:D274      ; Continue after enemies.
```

### 80:D271

Dispatch ordinary enemies after projectiles.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; A child created by this enemy scan missed the earlier ordinary projectile pass.
```

### 88:C69E

Parent combat initialization.

```asm
; Source    M   X   Instruction       Interpretation
88:C69E   8   8   LDA #$0A
88:C6A0   8   8   STA $01           ; Enter phase $0A.
88:C6A2   8   8   STZ $02           ; Select approach action zero.
88:C6A4   8   8   STZ $03           ; Clear its substate.
88:C6A6   8   8   STZ $2F           ; Reset the local auxiliary byte.
88:C6A8   8   8   STZ $35           ; Clear the hurt count.
88:C6AA   8   8   STZ $36           ; Clear the descriptor displacement.
88:C6AC   8   8   STZ $30           ; Open the combat gate.
88:C6AE   8   8   LDA $11
88:C6B0   8   8   AND #$0E
88:C6B2   8   8   STA $34           ; Save the masked attributes.
88:C6B4   8   8   LDA #$0A
88:C6B6   8   8   STA $26           ; Parent damage ten differs from the child value fourteen.
88:C6B8   8   8   JSL $849FFE       ; Invoke the parent setup helper.
88:C6BC   8   8   JML $8280B4       ; Submit the parent.
```

### 88:C758

Face the player and start the approach.

```asm
; Source    M   X   Instruction       Interpretation
88:C758   8   8   JSL $84AC9B       ; Update facing.
88:C75C   8   8   LDA $11
88:C75E   8   8   ASL A
88:C75F   8   8   ASL A             ; Attribute bit six reaches carry.
88:C760   8   8   REP #$20
88:C762  16   8   LDA #$0400
88:C765  16   8   BCS $88:C771      ; Set carry selects positive X speed.
88:C767  16   8   LDA #$FC00
88:C76A  16   8   STA $1A           ; Otherwise use signed speed -$0400.
88:C76C  16   8   LDA #$FFD0        ; Bias the player X target by -48.
88:C76F  16   8   BRA $88:C776      ; Join distance calculation.
```

### 88:C771

Opposite approach direction.

```asm
; Source    M   X   Instruction       Interpretation
88:C771  16   8   STA $1A           ; Store speed $0400.
88:C773  16   8   LDA #$0030        ; Bias the target by +48.
```

### 88:C776

Turn the biased horizontal distance into approach duration.

```asm
; Source    M   X   Instruction       Interpretation
88:C776  16   8   CLC
88:C777  16   8   ADC $0BAD         ; Add player X to the signed offset.
88:C77A  16   8   SEC
88:C77B  16   8   SBC $05           ; Subtract the parent position.
88:C77D  16   8   BCS $88:C783      ; Skip negation for a nonnegative unsigned difference.
88:C77F  16   8   EOR #$FFFF
88:C782  16   8   INC A             ; Complete the magnitude conversion after a borrow.
88:C783  16   8   LSR A
88:C784  16   8   LSR A             ; Divide the magnitude by four using both shifts.
88:C785  16   8   SEP #$20
88:C787   8   8   STA $33           ; Store just the low byte of the quotient.
88:C789   8   8   LDA #$04
88:C78B   8   8   JSL $848F07       ; Enter script four.
88:C78F   8   8   STZ $36           ; Clear the body descriptor displacement.
88:C791   8   8   LDA #$02
88:C793   8   8   STA $03           ; Set substate two.
88:C795   8   8   RTS
```

### 88:C796

Wait for a negative script marker to begin the moving overlap test.

```asm
; Source    M   X   Instruction       Interpretation
88:C796   8   8   JSL $848EEA       ; Advance the parent script.
88:C79A   8   8   LDA $0F
88:C79C   8   8   BPL $88:C7A6      ; Nonnegative returns without changing the substate.
88:C79E   8   8   LDA #$04
88:C7A0   8   8   STA $03           ; Select offset four.
88:C7A2   8   8   LDA #$04
88:C7A4   8   8   STA $36           ; Also set the body descriptor displacement to four.
88:C7A6   8   8   RTS
```

### 84:9D23

Positive contact damage path after the initial player-response checks.

```asm
; Source    M   X   Instruction       Interpretation
84:9D23   8  16   LDA $26
84:9D25   8  16   BEQ $84:9D79      ; Zero and negative values skip ordinary damage.
84:9D27   8  16   BMI $84:9D79      ; This child supplies positive fourteen.
84:9D29   8  16   INC $0BD8
84:9D2C   8  16   INC $0C32         ; Increment the gate consulted by the next rectangle.
84:9D2F   8  16   LDA #$0E
84:9D31   8  16   STA $0BAA         ; Select hurt action.
84:9D34   8  16   STZ $0BAB         ; Clear its substate.
84:9D37   8  16   LDA $26
84:9D39   8  16   STA $0000         ; Stage the nominal amount.
84:9D3C   8  16   LDA $1F99
84:9D3F   8  16   BIT #$04
84:9D41   8  16   BEQ $84:9D4B      ; Without armor bit two keep fourteen.
84:9D43   8  16   LSR $0000         ; With the armor bit halve to seven.
84:9D46   8  16   BCC $84:9D4B      ; Exact halves bypass rounding.
84:9D48   8  16   INC $0000         ; Odd values round up.
84:9D4B   8  16   LDA $0BCF
84:9D4E   8  16   AND #$7F
84:9D50   8  16   SEC
84:9D51   8  16   SBC $0000         ; Subtract from low-seven-bit player HP.
84:9D54   8  16   STA $0BCF         ; Store the provisional result.
84:9D57   8  16   BEQ $84:9D5B      ; Zero follows the lethal path.
84:9D59   8  16   BPL $84:9D66      ; A positive result skips the clamp.
84:9D5B   8  16   STZ $0BCF         ; Clamp to zero.
84:9D5E   8  16   LDA #$0C
84:9D60   8  16   STA $0BAA         ; Select the lethal action.
84:9D63   8  16   STZ $0BAB         ; Clear the player substate.
84:9D66   8  16   LDA #$80
84:9D68   8  16   TSB $0BCF         ; Restore the HP status bit.
```

### 84:9D6B

Set the hit direction and return.

```asm
; Source    M   X   Instruction       Interpretation
84:9D6B   8  16   LDA #$00
84:9D6D   8  16   LDY $05
84:9D6F   8  16   CPY $0BAD         ; Compare the source center with player X.
84:9D72   8  16   BCC $84:9D76      ; A smaller X retains zero.
84:9D74   8  16   LDA #$40
84:9D76   8  16   STA $0C11         ; Store the selected direction.
84:9D79   8  16   SEP #$10          ; Restore narrow indices.
84:9D7B   8   8   LDA #$01          ; Return one, which the child ignores.
84:9D7D   8   8   RTL
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `tools/parity/native_dispatch.py`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-service-80d2c1.md`
- `docs/bosses/X1.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigmaSlash.cs`

## Open questions

- The approach and slash identification follows the parent placement, combat dispatch and managed names. JediSigmaSlash uses SHOT_DAMAGE eight and the one SHOT_HITBOX. The native child sets fourteen and tries four offset rectangles. JediSigma.OnSlashing checks the action timer. This comparison does not establish whether the managed child is instantiated during play.
- The ordinary enemy pass occurs after the ordinary projectile scan. Actual marker recurrence, slot reuse, restricted passes and owner lifetime require runtime observation. No emulator or managed test ran. The child does not verify an owner generation or track later coordinate changes.
- The four calls per surviving visit are attempts. Actual damage depends on previous display status, target state, armor and overlap. The vehicle response and display queue internals were not traced.
