# X1 — Dodge Blaster firing signal, wall motion and projectile order

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Family $13 enters at $82:999F. The 419-byte manifest starts at its initialization state $82:99D8. Thirteen packaged type 3 rows use this ID across stages 07, 09 and 10. The ROM tests $1F0D, cleared before the player update and written by firing paths. The XSharp controller uses Player.Shooting, which can stay true during the firing pose. The ROM therefore needs a fresh nonzero signal on a later eligible tracking update. The body waits 48 charging visits and requests one family $02 projectile from eight dedicated slots. The normal projectile iteration precedes the body iteration, and a projectile moves on its first dispatch. Its contact check precedes the timer decrement and the new visibility check. These are static ordering findings.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F0D | 1 | Firing signal cleared per update. Any nonzero value is sufficient for this actor. | `80:D21C`, `81:93CC`, `81:945E`, `83:8253`, `82:9A51` |
| Low WRAM | $0BAD | 1 | Player X low integer byte. The approach test ignores the high byte. | `82:9A37` |
| Low WRAM | $0BB0 | 2 | Integer player Y used before dodge, after ordinary tracking and for movement direction. | `82:9A5D`, `82:9A9A`, `82:9B3D` |
| Dodge Blaster, 64 bytes | +$01 | 1 | Even controller offset. Zero initializes, two waits, four tracks or dodges and six prepares a shot. | `82:99A3`, `82:9A45`, `82:9AAC`, `82:9B32` |
| Dodge Blaster, 64 bytes | +$02 | 1 | Offset zero samples the signal. Two executes the active dodge. | `82:9A48`, `82:9A71`, `82:9AE4` |
| Dodge Blaster, 64 bytes | +$0B | 1 | Placement parameter. Bit 6 sets facing and selects the negative attachment step. | `82:99F4`, `82:99FA` |
| Dodge Blaster, 64 bytes | +$11 | 1 | Facing bit 6 controls the wall side and muzzle sign and is copied into the projectile. | `82:99F8`, `82:9B06`, `82:9B1C`, `82:9B5F` |
| Dodge Blaster, 64 bytes | +$1A | 2 | Signed horizontal velocity for the eight-pixel probes, measured in 1/256 pixel units. | `82:9A08` |
| Dodge Blaster, 64 bytes | +$1C | 2 | Signed upward velocity. Magnitude $0080 while tracking or $0200 while dodging. | `82:9A8D`, `82:9AD0`, `82:9B4B` |
| Dodge Blaster, 64 bytes | +$20 | 2 | Bounds offset $C93B in the current data bank. The ordinary $86 record begins with offsets +2,0 and half-extents 11,10. | `82:99E1` |
| Dodge Blaster, 64 bytes | +$29 | 2 | Two signed pixel offsets, X then Y, each plus or minus 16. | `82:9B69`, `82:9B74` |
| Dodge Blaster, 64 bytes | +$34 | 1 | Remaining attachment probes, initially eight. | `82:9A0E`, `82:9A1E` |
| Dodge Blaster, 64 bytes | +$35 | 1 | Shared substate timer for 16 dodge visits or 48 preparation visits. | `82:9A7E`, `82:9AB8`, `82:9AE0`, `82:9AF4` |
| Dodge Blaster, 64 bytes | +$36 | 1 | Direction bit. Set for a lower player and toggled when the wall sample falls below $34. | `82:9A56`, `82:9A66`, `82:9AC6` |
| Hostile shot, 64 bytes | +$00 | 1 | Active after the low byte is incremented. The allocator checks the full leading word. | `82:835D`, `82:9AFE`, `82:83A5` |
| Hostile shot, 64 bytes | +$01 | 1 | Zero on allocation. Incremented on the first update before the first translation. | `82:9B7B`, `82:9B7F` |
| Hostile shot, 64 bytes | +$05 | 2 | Whole X offset by twelve pixels. The preceding fraction remains from this slot. | `82:9B2B` |
| Hostile shot, 64 bytes | +$08 | 2 | Whole Y copied after the last tracking attempt. | `82:9B19` |
| Hostile shot, 64 bytes | +$0A | 1 | Family two selects the projectile veneer. | `82:9B03`, `80:D4F9` |
| Hostile shot, 64 bytes | +$0E | 1 | Contact eligibility from the prior position. Retired shots clear it, and the accepted position path writes $81. | `80:D4F7`, `84:9B09`, `82:80D6`, `82:80DD`, `82:9BC2`, `82:83A9` |
| Hostile shot, 64 bytes | +$11 | 1 | Copied facing flags used to choose horizontal speed. | `82:9B08`, `82:9B87` |
| Hostile shot, 64 bytes | +$20 | 2 | Data-bank offset $C937 for the projectile collision record. | `82:9B9A` |
| Hostile shot, 64 bytes | +$35 | 1 | Sixty-move maximum, reduced after the contact call unless the shot is already being released. | `82:9BA0`, `82:9BBA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D22D` | `2E 81 81` | encoded | `81:812E` | `80:D22C` | Player controller entry. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | Player-shot allocator, distinct from the hostile bank. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Player-shot selection helper. |
| `83:8250` | `33 89` | `83` | `83:8933` | `83:824F` | Alternate producer returning either the family or the allocator's failure value. |
| `83:8937` | `3E 83 82` | encoded | `82:833E` | `83:8936` | Shared player-shot bank scan. |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Ordinary eight-record hostile projectile bank. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Main actor traversal. |
| `80:F919` | `26 FA` | `80` | `80:FA26` | `80:D55A` | The word at $F8F3 + 2*$13 selects the actor veneer. |
| `80:FA27` | `9F 99 82` | encoded | `82:999F` | `80:FA26` | Outer controller for family $13. |
| `82:99D0` | `D8 99` | `82` | `82:99D8` | `82:99A5` | Offset zero attaches to a wall. |
| `82:99D2` | `37 9A` | `82` | `82:9A37` | `82:99A5` | Offset two waits for horizontal approach. |
| `82:99D4` | `48 9A` | `82` | `82:9A48` | `82:99A5` | Offset four selects tracking or dodge. |
| `82:99D6` | `ED 9A` | `82` | `82:9AED` | `82:99A5` | Offset six tracks through shot preparation. |
| `82:99A9` | `03 9B 84` | encoded | `84:9B03` | `82:99A8` | Shared contact check also used by the child. |
| `82:99AD` | `43 9B 84` | encoded | `84:9B43` | `82:99AC` | Scan player-shot contacts. |
| `82:99BF` | `87 83 82` | encoded | `82:8387` | `82:99BE` | Release with placement pointer handling. |
| `82:99D9` | `7D 82 82` | encoded | `82:827D` | `82:99D8` | Common state initialization. |
| `82:9A11` | `3E 82 82` | encoded | `82:823E` | `82:9A10` | Horizontal fixed-point step. |
| `82:9A15` | `BE 91 84` | encoded | `84:91BE` | `82:9A14` | Actor terrain resolution. |
| `82:9A25` | `87 83 82` | encoded | `82:8387` | `82:9A24` | Release after unwinding the state return. |
| `82:9A4D` | `51 9A` | `82` | `82:9A51` | `82:9A4A` | Offset zero samples the current firing signal. |
| `82:9A4F` | `BB 9A` | `82` | `82:9ABB` | `82:9A4A` | Offset two runs dodge motion. |
| `82:9A93` | `3B 9B` | `82` | `82:9B3B` | `82:9A92` | Half-pixel vertical tracking shared with state six. |
| `82:9ABC` | `5F 9B` | `82` | `82:9B5F` | `82:9ABB` | Wall probe before dodge motion. |
| `82:9AD5` | `5D 82 82` | encoded | `82:825D` | `82:9AD4` | Apply the upward-positive velocity to Y. |
| `82:9AF9` | `58 83 82` | encoded | `82:8358` | `82:9AF8` | Scan the eight hostile shot records. |
| `82:9B77` | `A0 90 84` | encoded | `84:90A0` | `82:9B76` | Actor-relative terrain sampler. |
| `80:F797` | `FE F7` | `80` | `80:F7FE` | `80:D4FD` | Hostile family two word at $F793 + 4. |
| `80:F7FF` | `7B 9B 82` | encoded | `82:9B7B` | `80:F7FE` | Shot handler on the inspected X1 image. |
| `82:9BB1` | `3E 82 82` | encoded | `82:823E` | `82:9BB0` | Use the horizontal step shared with the actor's initial wall search. |
| `82:9BB5` | `03 9B 84` | encoded | `84:9B03` | `82:9BB4` | Common contact gate before shot lifetime and visibility updates. |
| `82:9BBF` | `B4 80 82` | encoded | `82:80B4` | `82:9BBE` | Refresh position eligibility after the contact check. |
| `82:9BC8` | `A3 83 82` | encoded | `82:83A3` | `82:9BC7` | Release the projectile slot. |
| `84:9B20` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B1F` | Common overlap test using the two bounds offsets. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D21A

The frame path clears the firing signal before player processing.

```asm
; Source    M   X   Instruction       Interpretation
80:D21A  16   8   SEP #$20          ; Return to byte accumulator after position snapshots.
80:D21C   8   8   STZ $1F0D         ; Clear only $1F0D. The Dodge Blaster reads this byte later in the update.
```

### 80:D22C

Player update.

```asm
; Source    M   X   Instruction       Interpretation
80:D22C   8   8   JSL $81812E       ; Player action handlers can populate $1F0D after the clear.
```

### 81:93C0

First admitted firing path.

```asm
; Source    M   X   Instruction       Interpretation
81:93C0   8   8   JSL $82833E       ; Request a player-shot record. Both outcomes leave M8 and X16.
```

### 81:93C4

Publish the firing code before the later activation checks.

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; A full player-shot pool branches out.
81:93C6   8  16   JSR $94A5         ; Choose the projectile family and validate the request.
81:93C9   8  16   BEQ $81:9426      ; Skip publication on the selection helper's zero flag.
81:93CB   8  16   INC A             ; Increment the returned family byte.
81:93CC   8  16   STA $1F0D         ; Write the resulting byte for other controllers to read this update.
```

### 81:9452

Second player-shot request.

```asm
; Source    M   X   Instruction       Interpretation
81:9452   8   8   JSL $82833E       ; The same allocator again returns 16-bit indexes.
```

### 81:9456

Second firing path writes the same signal.

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0      ; A failed allocation bypasses publication.
81:9458   8  16   JSR $94A5         ; Use the same selection helper.
81:945B   8  16   BEQ $81:94A0      ; Zero flag set bypasses the store.
81:945D   8  16   INC A
81:945E   8  16   STA $1F0D         ; Publish the incremented family byte.
```

### 81:952F

Successful selection tail.

```asm
; Source    M   X   Instruction       Interpretation
81:952F   8  16   LDA $000A,Y       ; Read the family from the selected player-shot record.
81:9532   8  16   TYX               ; Recover the nonzero record address from Y. TYX updates Z even if the family byte is zero.
81:9533   8  16   SEP #$20          ; Set M8 without replacing Z. The two callers can publish one for family zero.
81:9535   8  16   RTS
```

### 83:8247

An additional bank $83 action writes the same byte.

```asm
; Source    M   X   Instruction       Interpretation
83:8247   8   8   LDX $03
83:8249   8   8   BNE $83:8261      ; Only substate zero executes the request.
83:824B   8   8   INC $03           ; Advance the substate before allocation.
83:824D   8   8   LDA #$19
83:824F   8   8   JSR $8933         ; Pass family $19 to the helper.
83:8252   8   8   INC A
83:8253   8   8   STA $1F0D         ; Publish A+1 even if the helper returned failure value one. This signal alone cannot prove a shot was created.
```

### 83:8933

Preserve the requested family and try the player bank.

```asm
; Source    M   X   Instruction       Interpretation
83:8933   8   8   STA $0000         ; Keep the caller's argument in scratch.
83:8936   8   8   JSL $82833E       ; Request a player shot. X becomes a word.
```

### 83:893A

Alternate producer has no separate failure return.

```asm
; Source    M   X   Instruction       Interpretation
83:893A   8  16   BNE $83:8945      ; On failure skip the family reload, leaving the allocator's A=1.
83:893C   8  16   INC $0000,X       ; Claim a successful allocation.
83:893F   8  16   LDA $0000
83:8942   8  16   STA $000A,X       ; Store the restored family in the record and leave it in A.
83:8945   8  16   SEP #$10          ; Restore short indexes without changing the accumulator.
83:8947   8   8   RTS
```

### 82:8353

Player bank exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
82:8353  16  16   SEP #$20          ; Set M8 after the last candidate.
82:8355   8  16   LDA #$01          ; Return one with Z clear. The alternate producer increments it to two.
82:8357   8  16   RTL
```

### 80:D24D

Hostile shots run before the main actor walk.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14
80:D250   8   8   BEQ $80:D257      ; Zero selects the ordinary hostile bank walk.
80:D252   8   8   JSR $D4C0         ; Nonzero selects its alternate traversal.
80:D255   8   8   BRA $80:D25A      ; Join after the normal call.
```

### 80:D257

Normal projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; A shot created by the later body pass cannot move in this earlier traversal.
```

### 80:D267

Select the main actor traversal later in the frame.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; Zero selects the normal actor walk.
80:D26C   8   8   JSR $D51D         ; Nonzero selects the alternate walk.
80:D26F   8   8   BRA $80:D274      ; Skip the normal traversal after the alternate walk.
```

### 80:D271

Normal actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; The actor range is $0E68 to $1228 exclusive, with 15 records of 64 bytes.
```

### 80:D546

Actor dispatcher uses D as the current slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save integer Y.
80:D550  16   8   SEP #$20          ; Restore M8. The loop selected short indexes.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 without clearing the low visibility bits.
80:D556   8   8   LDA $0A           ; Read family $13 for this actor.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Use doubled family as an offset into bank $80 words. No local bounds check.
```

### 80:FA26

Dodge Blaster actor veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FA26   8   8   JSL $82999F       ; The long target precedes the manifest's initialization address.
80:FA2A   8   8   RTS
```

### 82:999F

Lifecycle dispatch and post-state contact checks.

```asm
; Source    M   X   Instruction       Interpretation
82:999F   8   8   LDA $33
82:99A1   8   8   TSB $11           ; Restore the cached mask to +$11.
82:99A3   8   8   LDX $01
82:99A5   8   8   JSR ($99D0,X)     ; Use the byte offset in +$01 to select one of four state words.
82:99A8   8   8   JSL $849B03       ; Test outgoing contact after the state routine returns.
82:99AC   8   8   JSL $849B43       ; Then process player-shot contact.
82:99B0   8   8   BEQ $82:99C6      ; A zero result goes to the camera-distance test.
82:99B2   8   8   BPL $82:99C2      ; A positive result first clears mask $0E.
82:99B4   8   8   JSL $84A4AB       ; Negative return invokes the first removal helper.
82:99B8   8   8   LDA #$01
82:99BA   8   8   JSL $84A37F       ; Call the second helper with selector one.
82:99BE   8   8   JML $828387       ; Tail transfer to release the actor.
```

### 82:99C2

Shared post-contact distance and visibility path.

```asm
; Source    M   X   Instruction       Interpretation
82:99C2   8   8   LDA #$0E
82:99C4   8   8   TRB $11           ; Clear bits 1 through 3 following a positive result.
82:99C6   8   8   JSL $82806E       ; Check actor position against the larger camera bounds.
82:99CA   8   8   BCS $82:99BE      ; Carry set branches back to release.
82:99CC   8   8   JML $8280B4       ; Otherwise refresh visibility and queue the actor as appropriate.
```

### 82:99D8

Initialize and search for a wall in up to eight steps.

```asm
; Source    M   X   Instruction       Interpretation
82:99D8   8   8   JSL $82827D       ; Shared setup sets +$01 to two and clears velocity and acceleration.
82:99DC   8   8   REP #$20
82:99DE  16   8   LDA #$C93B
82:99E1  16   8   STA $20           ; Store the $C93B bounds offset, read in the normal $86 data bank.
82:99E3  16   8   LDA #$0080
82:99E6  16   8   STA $1C           ; Set initial upward velocity to $0080.
82:99E8  16   8   SEP #$20
82:99EA   8   8   LDA $11
82:99EC   8   8   AND #$0E
82:99EE   8   8   STA $33           ; Save flag bits 1 through 3 for later visits.
82:99F0   8   8   LDA #$FF
82:99F2   8   8   STA $2F           ; Set +$2F to $FF for collision.
82:99F4   8   8   LDA $0B
82:99F6   8   8   AND #$40
82:99F8   8   8   TSB $11           ; Set facing bit 6 if requested by the subtype.
82:99FA   8   8   LDA $0B
82:99FC   8   8   ASL A
82:99FD   8   8   ASL A             ; The second shift places subtype bit 6 in carry.
82:99FE   8   8   REP #$20
82:9A00  16   8   LDA #$0800
82:9A03  16   8   BCC $82:9A08      ; Clear selects +8 pixels per step. Set selects -8.
82:9A05  16   8   LDA #$F800
82:9A08  16   8   STA $1A           ; Store signed horizontal velocity in 1/256 pixel units.
82:9A0A  16   8   SEP #$20
82:9A0C   8   8   LDA #$08
82:9A0E   8   8   STA $34           ; Budget eight attempts.
82:9A10   8   8   JSL $82823E       ; Move horizontally before every collision check.
82:9A14   8   8   JSL $8491BE       ; Run terrain collision on this attempted step.
82:9A18   8   8   LDA $2B
82:9A1A   8   8   AND #$03
82:9A1C   8   8   BNE $82:9A28      ; Either horizontal bit at +$2B accepts the wall.
82:9A1E   8   8   DEC $34
82:9A20   8   8   BNE $82:9A10      ; Repeat while attempts remain.
82:9A22   8   8   PLA               ; Discard the first of two bytes pushed by the indexed state JSR.
82:9A23   8   8   PLA               ; Remove its remaining return byte so release skips the outer contact path.
82:9A24   8   8   JML $828387       ; Tail transfer on the eighth miss.
```

### 82:9A28

Wall attachment succeeds.

```asm
; Source    M   X   Instruction       Interpretation
82:9A28   8   8   LDA #$03
82:9A2A   8   8   STA $27           ; Set health to three.
82:9A2C   8   8   LDA #$02
82:9A2E   8   8   STA $26           ; Set contact damage to two.
82:9A30   8   8   LDA #$00
82:9A32   8   8   JSL $848F07       ; Select script zero. No local write clears +$1A here.
82:9A36   8   8   RTS
```

### 82:9A37

Horizontal approach uses only the low integer bytes.

```asm
; Source    M   X   Instruction       Interpretation
82:9A37   8   8   LDA $0BAD
82:9A3A   8   8   SEC
82:9A3B   8   8   SBC $05           ; Subtract body X low byte from player X low byte.
82:9A3D   8   8   BCC $82:9A43      ; A borrow immediately opens the gate.
82:9A3F   8   8   CMP #$80
82:9A41   8   8   BPL $82:9A47      ; Without borrow a difference from 128 to 255 waits. Smaller differences advance.
82:9A43   8   8   LDA #$04
82:9A45   8   8   STA $01           ; Select state four for a later visit. No tracking occurs on this transition.
82:9A47   8   8   RTS
```

### 82:9A48

Tracking and dodge substates.

```asm
; Source    M   X   Instruction       Interpretation
82:9A48   8   8   LDX $02
82:9A4A   8   8   JMP ($9A4D,X)     ; Index the two-word directory by the even offset in +$02.
```

### 82:9A51

A nonzero fire signal permits a dodge within 31 integer rows.

```asm
; Source    M   X   Instruction       Interpretation
82:9A51   8   8   LDA $1F0D
82:9A54   8   8   BEQ $82:9A92      ; A zero $1F0D goes straight to normal tracking.
82:9A56   8   8   STZ $36           ; Clear the direction byte before widening A.
82:9A58   8   8   REP #$20
82:9A5A  16   8   LDA $08
82:9A5C  16   8   SEC
82:9A5D  16   8   SBC $0BB0         ; Subtract integer player Y from integer actor Y, excluding fractions.
82:9A60  16   8   BCS $82:9A68      ; No borrow includes equality and keeps direction zero.
82:9A62  16   8   EOR #$FFFF
82:9A65  16   8   INC A
82:9A66  16   8   INC $36           ; Increment the word at +$36. The low byte was zero, so no carry reaches +$37.
82:9A68  16   8   CMP #$0020
82:9A6B  16   8   SEP #$20
82:9A6D   8   8   BCS $82:9A92      ; Unsigned magnitude at least 32 falls back to tracking.
82:9A6F   8   8   LDA #$02
82:9A71   8   8   STA $02           ; Enter dodge substate two.
82:9A73   8   8   LDA $36
82:9A75   8   8   CLC
82:9A76   8   8   ADC #$02
82:9A78   8   8   JSL $848F07       ; Start script two for equal or higher player rows, three for lower rows.
82:9A7C   8   8   LDA #$10
82:9A7E   8   8   STA $35           ; Set sixteen future movement visits.
82:9A80   8   8   LDA $36
82:9A82   8   8   LSR A             ; Move the direction bit into carry.
82:9A83   8   8   REP #$20
82:9A85  16   8   LDA #$0200
82:9A88  16   8   BCS $82:9A8D      ; For a lower player keep +$0200 upward. Otherwise choose -$0200 downward.
82:9A8A  16   8   LDA #$FE00
82:9A8D  16   8   STA $1C           ; Store velocity, returning before motion.
82:9A8F  16   8   SEP #$20
82:9A91   8   8   RTS
```

### 82:9A92

Normal tracking precedes the strict four-row check.

```asm
; Source    M   X   Instruction       Interpretation
82:9A92   8   8   JSR $9B3B         ; Attempt the half-pixel tracking step.
82:9A95   8   8   REP #$20
82:9A97  16   8   LDA $08
82:9A99  16   8   SEC
82:9A9A  16   8   SBC $0BB0         ; Compare the updated integer position to player Y.
82:9A9D  16   8   BCS $82:9AA3      ; Skip negation on no borrow.
82:9A9F  16   8   EOR #$FFFF
82:9AA2  16   8   INC A
82:9AA3  16   8   CMP #$0004
82:9AA6  16   8   SEP #$20
82:9AA8   8   8   BCS $82:9ABA      ; A magnitude of four or more remains in tracking.
82:9AAA   8   8   LDA #$06
82:9AAC   8   8   STA $01           ; Enter firing state six.
82:9AAE   8   8   STZ $02           ; Clear the substate.
82:9AB0   8   8   LDA #$01
82:9AB2   8   8   JSL $848F07       ; Select script one.
82:9AB6   8   8   LDA #$30
82:9AB8   8   8   STA $35           ; Seed a 48-visit delay without decrementing it yet.
82:9ABA   8   8   RTS
```

### 82:9ABB

Dodge reverses on lost support, then moves in the same visit.

```asm
; Source    M   X   Instruction       Interpretation
82:9ABB   8   8   JSR $9B5F         ; Probe in the current direction.
82:9ABE   8   8   CMP #$34
82:9AC0   8   8   BCS $82:9AD4      ; Raw byte at least $34 retains the current direction.
82:9AC2   8   8   LDA $36
82:9AC4   8   8   EOR #$01
82:9AC6   8   8   STA $36           ; Otherwise flip the direction bit.
82:9AC8   8   8   REP #$20
82:9ACA  16   8   LDA $1C
82:9ACC  16   8   EOR #$FFFF
82:9ACF  16   8   INC A
82:9AD0  16   8   STA $1C           ; Negate the signed velocity word without restarting the sequence.
82:9AD2  16   8   SEP #$20
82:9AD4   8   8   JSL $82825D       ; Move even on a reversal tick.
82:9AD8   8   8   JSL $8491BE       ; Resolve terrain after motion.
82:9ADC   8   8   JSL $848EEA       ; Advance the sequence.
82:9AE0   8   8   DEC $35
82:9AE2   8   8   BNE $82:9AEC      ; Remain in dodge until the sixteenth decrement.
82:9AE4   8   8   STZ $02           ; Return to tracking substate zero.
82:9AE6   8   8   LDA #$00
82:9AE8   8   8   JSL $848F07       ; Restart script zero on exit.
82:9AEC   8   8   RTS
```

### 82:9AED

Charge updates and one allocation attempt.

```asm
; Source    M   X   Instruction       Interpretation
82:9AED   8   8   JSR $9B3B         ; Track even during preparation, including the firing visit.
82:9AF0   8   8   JSL $848EEA       ; Advance the sequence before decrementing.
82:9AF4   8   8   DEC $35
82:9AF6   8   8   BNE $82:9B3A      ; Nonzero timer returns directly. No second alignment test.
82:9AF8   8   8   JSL $828358       ; Request a hostile projectile. X returns 16-bit on both paths.
```

### 82:9AFC

Commit the child only after a successful scan.

```asm
; Source    M   X   Instruction       Interpretation
82:9AFC   8  16   BNE $82:9B2E      ; Failure skips all writes and still exits state six.
82:9AFE   8  16   INC $0000,X       ; Claim the slot by incrementing its low activity byte.
82:9B01   8  16   LDA #$02
82:9B03   8  16   STA $000A,X       ; Set hostile projectile family two.
82:9B06   8  16   LDA $11
82:9B08   8  16   STA $0011,X       ; Copy facing and other flags.
82:9B0B   8  16   LDA $18
82:9B0D   8  16   STA $0018,X       ; Copy the resource byte.
82:9B10   8  16   LDA #$03
82:9B12   8  16   STA $0016,X       ; Assign sequence family three.
82:9B15   8  16   REP #$20
82:9B17  16  16   LDA $08
82:9B19  16  16   STA $0008,X       ; Copy integer Y without overwriting the slot fraction.
82:9B1C  16  16   LDA $10           ; Read the word spanning +$10 and +$11.
82:9B1E  16  16   ASL A
82:9B1F  16  16   ASL A             ; The second shift exposes bit 6 of +$11 in carry.
82:9B20  16  16   LDA #$000C
82:9B23  16  16   BCS $82:9B28      ; Choose +12 for right and -12 for left.
82:9B25  16  16   LDA #$FFF4
82:9B28  16  16   CLC
82:9B29  16  16   ADC $05
82:9B2B  16  16   STA $0005,X       ; Store integer X only. No owner link is written here.
```

### 82:9B2E

Both shot outcomes resume tracking.

```asm
; Source    M   X   Instruction       Interpretation
82:9B2E  16  16   SEP #$30          ; Failure arrives in M8 and X16. SEP restores short widths on either path.
82:9B30   8   8   LDA #$04
82:9B32   8   8   STA $01           ; Set state four even if no projectile slot was available.
82:9B34   8   8   LDA #$00
82:9B36   8   8   JSL $848F07       ; Restart script zero.
82:9B3A   8   8   RTS               ; Earlier charge updates also reach this return directly.
```

### 82:9B3B

Tracking holds position at a missing wall sample.

```asm
; Source    M   X   Instruction       Interpretation
82:9B3B   8   8   REP #$20
82:9B3D  16   8   LDA $0BB0
82:9B40  16   8   SEC
82:9B41  16   8   SBC $08           ; Subtract actor Y from player Y.
82:9B43  16   8   LDA #$0080
82:9B46  16   8   BCC $82:9B4B      ; Borrow selects +$0080 upward. Equal or lower player rows use -$0080.
82:9B48  16   8   LDA #$FF80
82:9B4B  16   8   STA $1C           ; Store the half-pixel signed speed.
82:9B4D  16   8   SEP #$20
82:9B4F   8   8   JSR $9B5F         ; Probe at a signed diagonal offset.
82:9B52   8   8   CMP #$34
82:9B54   8   8   BCC $82:9B5E      ; Raw material below $34 returns without motion, unlike the dodge path.
82:9B56   8   8   JSL $82825D       ; Apply vertical motion.
82:9B5A   8   8   JSL $8491BE       ; Resolve terrain after tracking.
82:9B5E   8   8   RTS
```

### 82:9B5F

Construct the wall sample relative to the actor.

```asm
; Source    M   X   Instruction       Interpretation
82:9B5F   8   8   LDA $11
82:9B61   8   8   ASL A
82:9B62   8   8   ASL A
82:9B63   8   8   LDA #$10
82:9B65   8   8   BCC $82:9B69      ; After the shifts, clear carry retains X+16. Set carry selects X-16.
82:9B67   8   8   LDA #$F0
82:9B69   8   8   STA $29           ; Write the signed X offset.
82:9B6B   8   8   LDA $1D
82:9B6D   8   8   ASL A
82:9B6E   8   8   LDA #$10
82:9B70   8   8   BCS $82:9B74      ; Negative velocity retains Y+16. Nonnegative velocity selects Y-16.
82:9B72   8   8   LDA #$F0
82:9B74   8   8   STA $2A           ; Write the signed Y offset.
82:9B76   8   8   JSL $8490A0       ; Return the full material byte to the threshold comparison.
82:9B7A   8   8   RTS
```

### 82:8358

The projectile allocation limit is local to its bank.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30          ; Select 16-bit A and indexes.
82:835A  16  16   LDX #$1428        ; First candidate starts at $1428.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; A zero leading word branches to allocation success.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Each slot occupies 64 bytes.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Exclusive end $1628 gives exactly eight candidates.
82:836D  16  16   SEP #$20          ; Restore M8 and keep X16.
82:836F   8  16   LDA #$01          ; Failure returns one with Z clear.
82:8371   8  16   RTL
```

### 82:833B

Successful pool search.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z while retaining the word slot index.
82:833D   8  16   RTL
```

### 80:D4E9

Normal hostile projectile dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Save prior integer X.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Save prior integer Y.
80:D4F3  16   8   SEP #$20          ; Return to byte widths for flags and dispatch.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear only bit 7 of +$0E. A prior $81 becomes one.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Use twice the family byte in the $F793 table.
```

### 80:F7FE

Family two shot veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F7FE   8   8   JSL $829B7B       ; Call the projectile entry immediately beyond the manifest span.
80:F802   8   8   RTS
```

### 82:9B7B

Initialize once, then move and test contact on every dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:9B7B   8   8   LDA $01
82:9B7D   8   8   BNE $82:9BAC      ; A nonzero state goes directly to the active path.
82:9B7F   8   8   INC $01           ; Mark the initialized shot.
82:9B81   8   8   LDA #$04
82:9B83   8   8   JSL $848F07       ; Initialize script four.
82:9B87   8   8   LDA $11
82:9B89   8   8   ASL A
82:9B8A   8   8   ASL A
82:9B8B   8   8   REP #$20
82:9B8D  16   8   LDA #$0200
82:9B90  16   8   BCS $82:9B95      ; Original +$11 bit 6 selects +$0200 right or -$0200 left.
82:9B92  16   8   LDA #$FE00
82:9B95  16   8   STA $1A           ; Set horizontal speed to two pixels per visit.
82:9B97  16   8   LDA #$C937
82:9B9A  16   8   STA $20           ; Store hitbox pointer $C937. Under DBR $86 the record is centered with half-extents eight and two.
82:9B9C  16   8   SEP #$20
82:9B9E   8   8   LDA #$3C
82:9BA0   8   8   STA $35           ; Seed lifetime at sixty.
82:9BA2   8   8   LDA #$02
82:9BA4   8   8   STA $27           ; Set +$27 to two.
82:9BA6   8   8   STA $26           ; Set damage to two.
82:9BA8   8   8   STA $28           ; Write the same value to +$28.
82:9BAA   8   8   STZ $30           ; Clear the +$30 byte.
82:9BAC   8   8   JSL $848EEA       ; Advance animation on the birth visit as well as later visits.
82:9BB0   8   8   JSL $82823E       ; Move horizontally before contact.
82:9BB4   8   8   JSL $849B03       ; Test contact against the prior visibility byte.
82:9BB8   8   8   BNE $82:9BC7      ; A nonzero result releases immediately without decrementing the timer.
82:9BBA   8   8   DEC $35           ; Count this movement even when timer expiry ends the shot.
82:9BBC   8   8   BEQ $82:9BC7      ; Expiry releases before checking the new position.
82:9BBE   8   8   JSL $8280B4       ; Refresh the current visibility byte.
82:9BC2   8   8   LDA $0E
82:9BC4   8   8   BEQ $82:9BC7      ; A zero result also releases the shot.
82:9BC6   8   8   RTL
```

### 82:9BC7

Shot retirement.

```asm
; Source    M   X   Instruction       Interpretation
82:9BC7   8   8   JML $8283A3       ; Contact, expiry and visibility rejection converge here.
```

### 82:83A3

Release clears selected words, leaving coordinate fractions intact.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Free the leading activity and state word.
82:83A7  16   8   STZ $02           ; Clear two additional state bytes.
82:83A9  16   8   STZ $0E           ; Clear visibility and adjacent flags. Such a reused record starts with zero eligibility.
82:83AB  16   8   STZ $2C           ; Clear the word at +$2C. No coordinate write occurs.
82:83AD  16   8   SEP #$20          ; Restore byte accumulator.
82:83AF   8   8   RTL
```

### 84:9B03

Shared contact gate checks prior eligibility before overlap.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10          ; Use word indexes for target addresses.
84:9B05   8  16   LDA $27
84:9B07   8  16   BEQ $84:9B79      ; Zero +$27 returns zero via the common exit.
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; A zero +$0E bypasses overlap tests. The shot producer and initializer do not set this byte.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; Nonzero $1F0C blocks this contact path.
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28      ; Nonzero $0C32 redirects to the alternate target check.
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28      ; Nonzero $0C30 also redirects.
84:9B1C   8  16   LDX #$0BA8        ; Select the player record.
84:9B1F   8  16   JSL $849C0E       ; Test overlap against the selected target.
84:9B23   8  16   BCC $84:9B3E      ; Carry clear exits with zero.
84:9B25   8  16   JMP $9D07         ; Carry set enters the player response path.
```

### 84:9B28

Alternate contact target.

```asm
; Source    M   X   Instruction       Interpretation
84:9B28   8  16   LDA $0E18
84:9B2B   8  16   BEQ $84:9B3E      ; An inactive $0E18 record returns zero.
84:9B2D   8  16   LDA $0E48
84:9B30   8  16   BNE $84:9B3E      ; A nonzero $0E48 also rejects contact.
84:9B32   8  16   LDX #$0E18
84:9B35   8  16   JSL $849C0E       ; Test the alternate target at $0E18.
84:9B39   8  16   BCC $84:9B3E      ; No overlap returns zero.
84:9B3B   8  16   JMP $9D7E         ; Overlap transfers to its response handler.
```

### 84:9B3E

Rejected contact returns to lifetime handling.

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10          ; Restore byte indexes.
84:9B40   8   8   LDA #$00          ; Return zero with Z set.
84:9B42   8   8   RTL
```

### 84:9D79

Player response completion.

```asm
; Source    M   X   Instruction       Interpretation
84:9D79   8  16   SEP #$10          ; Restore short indexes.
84:9D7B   8   8   LDA #$01          ; Return one, which takes the projectile's immediate retirement branch.
84:9D7D   8   8   RTL
```

### 84:9DC0

Alternate target response completion.

```asm
; Source    M   X   Instruction       Interpretation
84:9DC0   8  16   SEP #$10          ; Restore short indexes.
84:9DC2   8   8   LDA #$01          ; The positive damage path also returns one.
84:9DC4   8   8   RTL
```

### 82:80B4

Post-contact screen bounds use integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020        ; Bias X minus camera X by 32.
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Unsigned result at least 320 clears visibility.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010        ; Bias Y minus camera Y by 16.
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Unsigned result below 256 takes the accepted path.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Zero +$0E causes shot retirement on return.
82:80D8   8   8   RTL
```

### 82:80D9

Accepted position.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20          ; Restore byte accumulator.
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set +$0E to $81 before the queue logic. The next normal dispatch retains its low bit.
```

## Sources

- `docs/enemies/native/review/X1-DodgeBlaster.md`
- `docs/enemies/native/direct-control-source.json`
- `EnemyExtractor/Data/catalog.json`
- `XSharp.Enemies.X1/Enemies/Functional/DodgeBlaster.cs`
- `XSharp.Enemies.X1/Roster.cs`
- `XSharp.Enemies.X1/Module.cs`
- `XSharp.Enemies.Common/Native/OriginalAnimatedEnemy.cs`
- `XSharp/Engine/Entities/PlayerX1BusterCharge.cs`
- `XSharp.Tests/X1DodgeBlasterReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/07.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/09.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/10.xlevel`

## Open questions

- No live execution or test run. The X1 module registers the functional class. Packaged placements, registration and the existing integer-row tests do not establish encounter timing, wall resolution, player damage or whole-scene parity.
- XSharp checks total entity headroom before creating a shot and adds its offset to Origin. The native request instead scans eight specific records and writes only integer coordinates. The effect of slot history on exact trajectories needs a capture. The class's contact callback and 60-tick timer alone do not establish native activation or deletion order.
- A useful comparison would leave the player in the firing pose, enter the 32-pixel band one update after the shot request, then repeat with a fresh request. Also check a full shot bank, a recycled record with nonzero fractions and a shot moving out of the visible region. The per-update signal writers shown are representative, not an exhaustive account of indirect changes.
