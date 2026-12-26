# X1 — Ray Bit patrol, jump selection and laser lifetime

The X1 USA 1.0 type 3 selector $51 reaches Ray Bit via the word at $80:F995 and the long call at $80:FB5C. The five native stage $08 tuples (stage, row, ID, subtype, X, Y in decimal) are (8,0,81,0,347,1173), (8,3,81,0,579,1167), (8,4,81,0,787,1199), (8,6,81,0,881,1139), (8,9,81,0,1176,1193). Each has match 0 and flags 4. The exporter creates enemy_raybit placements. The body primes a jump without RNG. Later eligible decisions draw once, allow three counted jumps and convert the fourth consecutive jump choice to shooting. Both the jump and shot choices first pass through the preparation logic. The child uses enemy projectile ID $22 and its own phase table. A successful emission fills integer coordinates only. The laser adds its directed 18-pixel X and -20-pixel Y offsets on arming. Contact and 2.25-pixel movement first become eligible on the following dispatch. The active lifetime allows at most 63 moves. Display failure retires a flying laser but does not cancel its muzzle phase. The home-distance override uses inclusive 128-pixel boundaries on both sides. A wall hit clears only the fractional velocity byte, so +1.5 becomes +1 and -1.5 becomes -2 pixels per update in stored velocity.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Ray Bit direct page | +$01 | 1 | Even byte displacement into the body phase table. Values 0, 2, 4 and 6 select initialization, standing, air and shooting respectively. | `87:D607`, `87:D609`, `87:D6C7`, `87:D6F1`, `87:D719`, `87:D855` |
| Ray Bit direct page | +$05 | 2 | Integer world X. Copied into the home anchor at initialization and the shot position on allocation. The preceding fractional byte is separate. | `87:D680`, `87:D79E`, `87:D836` |
| Ray Bit direct page | +$08 | 2 | Integer world Y copied to the new projectile before the charge offset. | `87:D83B` |
| Ray Bit direct page | +$0B | 1 | Descent latch. Phase two overwrites it with zero before each prepared jump. The first descending update writes one. The five packaged zero subtypes supply no distinct behavior here. | `87:D6D7`, `87:D732`, `87:D738` |
| Ray Bit direct page | +$0F | 1 | Current animation flags. Standing and firing both test exact equality with one before ticking. Shooting completion tests the sign separately. | `87:D698`, `87:D69C`, `87:D6E4`, `87:D74C`, `87:D74E`, `87:D759`, `87:D75B` |
| Ray Bit direct page | +$11 | 1 | Bit 6 selects rightward launch and projectile velocity. Bits 1 through 3 hold the palette bits saved at initialization. | `87:D655`, `87:D62C`, `87:D634`, `87:D76E`, `87:D7B1`, `87:D7C7`, `87:D81D` |
| Ray Bit direct page | +$1A | 2 | Signed 8.8 horizontal speed. Side contact clears its low byte only, mapping +$0180 to +$0100 and $FE80 to $FE00. | `87:D779`, `87:D783`, `87:D704`, `87:D70F` |
| Ray Bit direct page | +$1C | 2 | Signed 8.8 upward speed. Prepared at $0400. A negative value selects descent. | `87:D788`, `87:D72C`, `87:D72E` |
| Ray Bit direct page | +$1E | 1 | Gravity byte $40, equal to one quarter pixel per update squared. | `87:D78E`, `87:D6F6` |
| Ray Bit direct page | +$20 | 2 | Collider offset $D3F8 in the normal data bank $86. The reviewed terrain box has center offset (0,-1), half extents 12 and 11, and leg height 13. | `87:D67E`, `87:D6FA` |
| Ray Bit direct page | +$26 | 1 | Body contact damage initialized to four. | `87:D665` |
| Ray Bit direct page | +$27 | 1 | HP starts at four. The entry tests the whole byte before the weapon pass and the low seven bits after a reported hit. | `87:D65D`, `87:D60C`, `87:D616`, `87:D618` |
| Ray Bit direct page | +$28 | 1 | Weapon resistance selector one, independent of the argument one used later by the item drop routine. | `87:D661`, `87:D610` |
| Ray Bit direct page | +$2B | 1 | Terrain result. Bits 0 and 1 cause a low-byte speed clear. Bit 2 triggers landing even if a side bit was set. | `87:D6FE`, `87:D709`, `87:D711`, `87:D713` |
| Ray Bit direct page | +$2F | 1 | Airborne state byte initialized to $FF before the first standing phase. | `87:D66D` |
| Ray Bit direct page | +$33 | 1 | Standing countdown. Initial value one, normal value 30. The direction check occurs at 16 before decrement. Exact flag one bypasses it. | `87:D688`, `87:D69E`, `87:D6A0`, `87:D6B3`, `87:D6CF`, `87:D71F`, `87:D851` |
| Ray Bit direct page | +$34 | 1 | Saved normal attribute bits masked by $0E. Also used when building the projectile attribute. | `87:D659`, `87:D630`, `87:D80C` |
| Ray Bit direct page | +$35 | 1 | Preparation latch. Set after initializing sequence zero and cleared on jump entry or shooting completion. | `87:D66F`, `87:D6D1`, `87:D6DF`, `87:D6F3`, `87:D859` |
| Ray Bit direct page | +$36 | 1 | Action choice. Zero selects with RNG, one requests a jump and two requests shooting. Initial forced choice one bypasses the counted streak. | `87:D68F`, `87:D6B7`, `87:D71B`, `87:D7DD`, `87:D7E6`, `87:D7F2`, `87:D857` |
| Ray Bit direct page | +$37 | 1 | Emission latch. The caller sets it after an attempt and clears it at the end of shooting. | `87:D673`, `87:D748`, `87:D757`, `87:D767` |
| Ray Bit direct page | +$38 | 1 | Streak of nonzero random choices. Initialized to zero and reset on either route to shooting. The fourth such proposal is replaced by a shot. | `87:D675`, `87:D7DF`, `87:D7E8`, `87:D7EC`, `87:D7F4` |
| Ray Bit direct page | +$39 | 2 | Unsigned home X in whole pixels. The turn predicate uses normal word ordering and magnitude, with an inclusive threshold of 128. | `87:D682`, `87:D793`, `87:D7A1`, `87:D7A9`, `87:D7BF` |
| Ray Bit direct page | +$3B | 1 | Transient flag that suppresses refacing toward the player after a home-limit turn. | `87:D677`, `87:D6A7`, `87:D6B1`, `87:D7CB` |
| Enemy projectile slot | +$00 | 2 | The leading status and phase must both be zero for allocation. The emitter sets status one and the projectile then enters phases two and four. | `82:835D`, `87:D7FF`, `87:88B5`, `87:88C3`, `87:8924`, `82:83A5` |
| Enemy projectile slot | +$04 | 3 | Fraction followed by a little-endian integer X word. Emission overwrites the word only. Phase two adds signed 18 to the pixel word and flight then integrates the stored speed. | `87:D838`, `87:8910`, `87:8916`, `87:8946` |
| Enemy projectile slot | +$07 | 3 | Fraction followed by the integer Y word. Arm once at integer Y minus 20. The flight loop has no vertical integration call. | `87:D83D`, `87:8918`, `87:891E` |
| Enemy projectile slot | +$0A | 1 | Enemy projectile selector $22 reaches a separate dispatcher from the body. | `87:D804`, `80:D4F9`, `80:D4FD` |
| Enemy projectile slot | +$0B | 1 | Initial animation selector three chosen by the body and consumed by the projectile. | `87:D815`, `87:88D9`, `87:88DB` |
| Enemy projectile slot | +$0E | 1 | Display submission flag. Active flight retires on zero after the display call. Muzzle updates do not perform this test. | `82:80D6`, `82:80DD`, `87:892C`, `87:894E`, `87:8952`, `87:8954` |
| Enemy projectile slot | +$0F | 1 | Animation flags. The sign bit already present on entry triggers the transition into flight. | `87:88E0`, `87:88E2` |
| Enemy projectile slot | +$11 | 1 | The parent combines saved and live attribute bits before storing the projectile attribute. Bit 6 controls the directed muzzle offset. | `87:D80C`, `87:D80E`, `87:D810`, `87:88F1`, `87:88F3` |
| Enemy projectile slot | +$16 | 1 | Group $85 is set by Ray Bit. It differs from the optional $28 effect gate in the shared retirement path. | `87:D81A`, `87:8959`, `87:895B` |
| Enemy projectile slot | +$1A | 2 | Signed 8.8 horizontal velocity. The parent writes +$0240 or -$0240 for a displacement of 2.25 pixels on each active move. | `87:D828`, `87:D833`, `87:8946` |
| Enemy projectile slot | +$20 | 2 | Collider offset $D402 in the normal data bank. It is ten bytes after the body descriptor. | `87:D840`, `87:D843` |
| Enemy projectile slot | +$26 | 1 | Contact damage value two initialized before the active contact gate. | `87:88C9`, `87:8940` |
| Enemy projectile slot | +$27 | 1 | Initial projectile health two. | `87:88C5` |
| Enemy projectile slot | +$28 | 1 | Initialization increments the prior byte. A zero result would enable the additional weapon check. The ordinary nonzero route goes straight to player contact. | `87:88CB`, `87:8938`, `87:893A`, `87:893C` |
| Enemy projectile slot | +$39 | 1 | Lifetime starts at 64 and only phase four decrements it. There can be at most 63 moves before the zero check. | `87:88D7`, `87:8931`, `87:8933` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7D7` | `9E F8` | `80` | `80:F89E` | `80:D4FD` | Projectile selector $22 reads $80:F793 + 2 * $22, separate from type 3 actor dispatch. |
| `80:F89F` | `B5 88 87` | encoded | `87:88B5` | `80:F89E` | Long target for the Ray Bit laser. |
| `80:F995` | `5C FB` | `80` | `80:FB5C` | `80:D55A` | Selector $51 dispatch word at $80:F8F3 + 2 * $51 in the regular actor directory. |
| `80:FB5D` | `07 D6 87` | encoded | `87:D607` | `80:FB5C` | Three-byte target of the Ray Bit bridge. |
| `87:88BB` | `C1 88` | `87` | `87:88C1` | `87:88B7` | Phase zero initializes the muzzle. |
| `87:88BD` | `E0 88` | `87` | `87:88E0` | `87:88B7` | Phase two holds the body origin through the initial animation. |
| `87:88BF` | `31 89` | `87` | `87:8931` | `87:88B7` | Phase four enables the lifetime and contact pass. |
| `87:88E9` | `2C 89` | `87` | `87:892C` | `87:88E8` | Common muzzle submission. Failure to display does not cause a local clear here. |
| `87:8936` | `59 89` | `87` | `87:8959` | `87:8935` | The time limit and accepted contact share the group test. |
| `87:893D` | `43 9B 84` | encoded | `84:9B43` | `87:893C` | Conditional shared player-weapon scan for a zero response byte. |
| `87:8941` | `03 9B 84` | encoded | `84:9B03` | `87:8940` | Contact function entered before the active projectile moves. |
| `87:8947` | `3E 82 82` | encoded | `82:823E` | `87:8946` | Common horizontal integrator under the projectile direct page. |
| `87:894F` | `B4 80 82` | encoded | `82:80B4` | `87:894E` | Refresh the display byte that determines flight retirement. |
| `87:8957` | `63 89` | `87` | `87:8963` | `87:8956` | Display failure leads directly to the projectile clear. |
| `87:8964` | `A3 83 82` | encoded | `82:83A3` | `87:8963` | Projectile-specific clear leaves coordinate fractions and +$28 outside its writes. |
| `87:D611` | `43 9B 84` | encoded | `84:9B43` | `87:D610` | Post-action weapon test. |
| `87:D61D` | `AB A4 84` | encoded | `84:A4AB` | `87:D61C` | Request the fatal effect. |
| `87:D623` | `7F A3 84` | encoded | `84:A37F` | `87:D622` | Drop service with argument one in this revision. |
| `87:D637` | `03 9B 84` | encoded | `84:9B03` | `87:D636` | Player contact service. |
| `87:D63B` | `B4 80 82` | encoded | `82:80B4` | `87:D63A` | Submit the body if within the display window. |
| `87:D63F` | `6E 80 82` | encoded | `82:806E` | `87:D63E` | Camera lifetime test returns carry set outside the active window. |
| `87:D645` | `87 83 82` | encoded | `82:8387` | `87:D644` | Release the linked event when present and clear the body slot. |
| `87:D649` | `51 D6` | `87` | `87:D651` | `87:D609` | Phase zero initializes the body. |
| `87:D64B` | `98 D6` | `87` | `87:D698` | `87:D609` | Phase two waits, chooses the next action and prepares it. |
| `87:D64D` | `F6 D6` | `87` | `87:D6F6` | `87:D609` | Phase four applies airborne motion and terrain. |
| `87:D64F` | `48 D7` | `87` | `87:D748` | `87:D609` | Phase six gates the projectile request on an old animation marker. |
| `87:D652` | `7D 82 82` | encoded | `82:827D` | `87:D651` | Common actor initializer. ID $51 selects the two-byte record at $86:A684 under the normal data bank. |
| `87:D68B` | `6A D7` | `87` | `87:D76A` | `87:D68A` | Prepare initial movement from player facing. |
| `87:D6A5` | `91 D7` | `87` | `87:D791` | `87:D6A4` | Unsigned home-distance check at the 16-count boundary. |
| `87:D6AC` | `6A D7` | `87` | `87:D76A` | `87:D6AB` | Face the player if the home test did not override direction. |
| `87:D6CD` | `D3 D7` | `87` | `87:D7D3` | `87:D6CC` | Generate one decision when the standing timer first expires with choice zero. |
| `87:D6F7` | `E8 81 82` | encoded | `82:81E8` | `87:D6F6` | Shared gravity and movement service before collision resolution. |
| `87:D6FB` | `BE 91 84` | encoded | `84:91BE` | `87:D6FA` | Update terrain contact bits before the body reads +$2B. |
| `87:D753` | `F7 D7` | `87` | `87:D7F7` | `87:D752` | Attempt a single laser allocation per firing sequence. |
| `87:D765` | `49 D8` | `87` | `87:D849` | `87:D764` | Reset standing after the old terminal marker. |
| `87:D76B` | `D4 9E 87` | encoded | `87:9ED4` | `87:D76A` | Compare unsigned integer X coordinates to set facing. |
| `87:D7CE` | `6E D7` | `87` | `87:D76E` | `87:D7CD` | Use the forced facing without repeating the player comparison. |
| `87:D7D4` | `86 90 84` | encoded | `84:9086` | `87:D7D3` | Generator preserves the caller widths. Only its low two result bits matter. |
| `87:D7FA` | `58 83 82` | encoded | `82:8358` | `87:D7F9` | Enemy projectile allocation. The free record is returned in 16-bit X with Z set. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D4F3

Enemy projectile dispatch suffix. The outer loop sets byte indices at $80:D4A9.

```asm
; Source    M   X   Instruction       Interpretation
80:D4F3   8   8   SEP #$20          ; Ensure byte A for the projectile flag and ID.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear the old submission bit before dispatch.
80:D4F9   8   8   LDA $0A           ; Read the projectile ID, here $22.
80:D4FB   8   8   ASL A             ; Double to the byte displacement $44.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Read the program-bank word at $F793 plus the displacement.
```

### 80:D550

Regular actor dispatch suffix, reached with byte indices from the actor scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:D550   8   8   SEP #$20          ; Narrow A for the flag and ID reads.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the previous submission bit.
80:D556   8   8   LDA $0A           ; Load actor ID $51 on this path.
80:D558   8   8   ASL A             ; Double the ID to $A2.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Fetch the bank-local word at $F8F3 plus that offset.
```

### 80:F89E

Projectile $22 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F89E   8   8   JSL $8788B5       ; Enter the bank-$87 projectile controller.
80:F8A2   8   8   RTS               ; Return to the projectile loop.
```

### 80:FB5C

Type 3 selector $51 bridge in program bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:FB5C   8   8   JSL $87D607       ; Call the Ray Bit body in bank $87.
80:FB60   8   8   RTS               ; Return to the outer enemy loop.
```

### 82:80B4

Display window used by body and shot. The offscreen path clears the submission byte.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20          ; Use 16-bit pixel differences.
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D         ; Subtract the current camera left.
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020        ; Add a 32-pixel bias.
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject unsigned horizontal values at least $0140, corresponding to relative X outside -32 through 287.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50         ; Subtract the top scroll from Y.
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010        ; Add a 16-pixel bias.
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Relative Y from -16 through 239 takes the submission path.
82:80D4  16   8   SEP #$20          ; Narrow A before the rejection write.
82:80D6   8   8   STZ $0E           ; Clear +$0E. The active laser checks this byte.
82:80D8   8   8   RTL
```

### 82:80D9

Display admission prefix.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20          ; Restore byte A.
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Write $81 to +$0E before continuing into the submission machinery.
```

### 82:81E8

Airborne gravity is applied before movement. The caller has 8-bit A and indices.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP               ; Save caller status.
82:81E9   8   8   REP #$20          ; Widen A.
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E
82:81EE  16   8   AND #$00FF        ; Mask the gravity word to a byte.
82:81F1  16   8   SBC $1C           ; Subtract old upward speed from gravity.
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A             ; Complete the two-byte negation, producing old upward speed minus gravity.
82:81F7  16   8   STA $1C           ; Store the new speed before movement.
82:81F9  16   8   BRA $82:820B      ; Continue to horizontal and vertical integration with 16-bit A.
```

### 82:820B

Continuation from the gravity branch. Integrate two 16.8 coordinates using signed 8.8 velocities and propagate carry or borrow into the high pixel byte.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21          ; Widen A and clear carry.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add horizontal velocity to the low position word, which begins with the fraction.
82:8211  16   8   STA $04           ; Preserve the fractional sum and the low pixel byte.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B           ; Inspect the horizontal speed sign without altering carry.
82:8219   8   8   BPL $82:821C      ; A nonnegative speed keeps zero extension. A negative speed decrements A to $FF.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Add the sign extension and low-word carry to the high X byte.
82:821E   8   8   STA $06           ; Write the high X byte.
82:8220   8   8   REP #$20
82:8222  16   8   SEC               ; Set carry for subtraction of upward velocity.
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract the new upward speed from the low Y position word.
82:8227  16   8   STA $07           ; Store the low Y word including the fraction.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000         ; Prepare the high-byte extension without changing the subtraction carry.
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Negative speed uses $FF as its extension.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate the borrow through the high Y byte.
82:823A   8   8   STA $09           ; Store the high Y byte.
82:823C   8   8   PLP               ; Restore the original caller status.
```

### 82:823D

Return to the body terrain call.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Resume at $87:D6FA in the original byte widths.
```

### 82:833B

Free slot return.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z while preserving the word X index.
82:833D   8  16   RTL               ; Return the free slot address without clearing its remaining bytes.
```

### 82:8358

Laser allocation helper. Slot width, count and success ABI matter for repeated emissions.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8  16   REP #$30          ; Enter word mode for the scan.
82:835A  16  16   LDX #$1428        ; First projectile record at $1428.
82:835D  16  16   LDA $0000,X       ; Test status and phase as a single word.
82:8360  16  16   BEQ $82:833B      ; A zero leading word succeeds.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Advance by $40 bytes.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628        ; Stop before $1628, for eight candidates through $15E8.
82:836B  16  16   BCC $82:835D      ; Continue while the next slot is below the end.
82:836D  16  16   SEP #$20          ; Leave X at 16 bits and narrow A.
82:836F   8  16   LDA #$01          ; Return failure with Z clear.
82:8371   8  16   RTL
```

### 82:83A3

The projectile release helper clears four words rather than the complete slot.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20          ; Use word stores.
82:83A5  16   8   STZ $00           ; Clear status and phase.
82:83A7  16   8   STZ $02           ; Clear the following two bytes.
82:83A9  16   8   STZ $0E           ; Clear the display and animation flags.
82:83AB  16   8   STZ $2C           ; Clear the pair at +$2C. Neither +$28 nor either position fraction is in the cleared spans.
82:83AD  16   8   SEP #$20          ; Return to byte A.
82:83AF   8   8   RTL
```

### 87:88B5

The projectile has three phase words immediately before initialization.

```asm
; Source    M   X   Instruction       Interpretation
87:88B5   8   8   LDX $01           ; Use the laser phase directly as a byte displacement.
87:88B7   8   8   JSR ($88BB,X)     ; Select an in-bank initializer, muzzle or flight handler.
87:88BA   8   8   RTL               ; Return through the projectile bridge.
```

### 87:88C1

Projectile initialization uses the attributes and integer coordinates from the parent.

```asm
; Source    M   X   Instruction       Interpretation
87:88C1   8   8   LDA #$02
87:88C3   8   8   STA $01           ; Set the projectile phase to two.
87:88C5   8   8   STA $27           ; Store two in the HP byte.
87:88C7   8   8   LDA #$02
87:88C9   8   8   STA $26           ; Set the contact damage value to two. No contact call occurs in this phase.
87:88CB   8   8   INC $28           ; Increment the existing response byte instead of assigning a constant.
87:88CD   8   8   LDA #$02
87:88CF   8   8   STA $12           ; Set +$12 to two.
87:88D1   8   8   JSL $8280B4       ; Request display at the stored origin before initializing the sequence.
87:88D5   8   8   LDA #$40
87:88D7   8   8   STA $39           ; Start the flight counter at 64.
87:88D9   8   8   LDA $0B           ; Read selector three written by the emitter.
87:88DB   8   8   JSL $848F07       ; Initialize the muzzle sequence and return without decrementing the counter.
87:88DF   8   8   RTS
```

### 87:88E0

Test the old marker before ticking the muzzle.

```asm
; Source    M   X   Instruction       Interpretation
87:88E0   8   8   LDA $0F
87:88E2   8   8   BMI $87:88EB      ; Bit 7 set arms the shot immediately.
87:88E4   8   8   JSL $848EEA       ; Otherwise advance the sequence at the current coordinates.
87:88E8   8   8   JMP $892C         ; Submit without applying a lifetime check.
```

### 87:88EB

Arming chooses the directed horizontal offset.

```asm
; Source    M   X   Instruction       Interpretation
87:88EB   8   8   LDA #$04
87:88ED   8   8   JSL $848F07       ; Select sequence four.
87:88F1   8   8   LDA $11
87:88F3   8   8   AND #$40          ; Isolate the facing bit.
87:88F5   8   8   BEQ $87:8902      ; Clear selects the negative offset.
87:88F7   8   8   REP #$20          ; Widen A for whole-pixel arithmetic.
87:88F9  16   8   LDA #$0012
87:88FC  16   8   STA $0000         ; Store +18 pixels in the first scratch word.
87:88FF  16   8   JMP $890A         ; Join the vertical offset calculation with word A.
```

### 87:8902

Left-facing muzzle offset.

```asm
; Source    M   X   Instruction       Interpretation
87:8902   8   8   REP #$20          ; Widen A.
87:8904  16   8   LDA #$FFEE
87:8907  16   8   STA $0000         ; Save -18 pixels in the first scratch word.
```

### 87:890A

Apply the muzzle offset once. The arming dispatch does not integrate the stored horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
87:890A  16   8   LDA #$0014
87:890D  16   8   STA $0002         ; Save the vertical offset of 20 pixels.
87:8910  16   8   LDA $05
87:8912  16   8   CLC
87:8913  16   8   ADC $0000         ; Add the chosen X displacement to the integer word.
87:8916  16   8   STA $05           ; Store X without disturbing the fractional byte.
87:8918  16   8   LDA $08
87:891A  16   8   SEC
87:891B  16   8   SBC $0002         ; Subtract the vertical offset from the Y pixel word.
87:891E  16   8   STA $08           ; Store Y with the previous fraction intact.
87:8920  16   8   SEP #$20          ; Narrow A.
87:8922   8   8   LDA #$04
87:8924   8   8   STA $01           ; Commit phase four.
87:8926   8   8   LDA #$33
87:8928   8   8   JSL $8088A2       ; Invoke the release command service.
```

### 87:892C

Return from both muzzle outcomes.

```asm
; Source    M   X   Instruction       Interpretation
87:892C   8   8   JSL $8280B4       ; Submit the projectile. Unlike the active phase this path does not test the submission byte afterward.
87:8930   8   8   RTS
```

### 87:8931

Active flight decrements before testing contacts or moving.

```asm
; Source    M   X   Instruction       Interpretation
87:8931   8   8   DEC $39           ; Decrement the remaining lifetime.
87:8933   8   8   BNE $87:8938      ; A nonzero result permits contact and motion.
87:8935   8   8   JMP $8959         ; Expiration on count zero skips the entire movement pass.
```

### 87:8938

Contact is checked at the pre-move position. Only surviving shots integrate.

```asm
; Source    M   X   Instruction       Interpretation
87:8938   8   8   LDA $28           ; Check the projectile response byte set by the phase-zero increment.
87:893A   8   8   BNE $87:8940      ; Any nonzero value bypasses the shared weapon pass.
87:893C   8   8   JSL $849B43       ; Only a zero byte invokes the additional weapon scan.
87:8940   8   8   JSL $849B03       ; Test player contact before horizontal integration.
87:8944   8   8   BNE $87:8959      ; A nonzero contact result leads to retirement before movement.
87:8946   8   8   JSL $82823E       ; Add the signed 8.8 velocity to fractional X and the two pixel bytes.
87:894A   8   8   JSL $848EEA       ; Tick the flight animation.
87:894E   8   8   JSL $8280B4       ; Request display at the new position.
87:8952   8   8   LDA $0E           ; Read the current submission byte.
87:8954   8   8   BNE $87:8967      ; Nonzero returns with the slot intact.
87:8956   8   8   JMP $8963         ; Zero skips the group-specific effect check and clears the projectile.
```

### 87:8959

Lifetime or contact end checks for another group before freeing the projectile.

```asm
; Source    M   X   Instruction       Interpretation
87:8959   8   8   LDA $16
87:895B   8   8   CMP #$28          ; Compare the group byte with $28.
87:895D   8   8   BNE $87:8963      ; The Ray Bit emitter writes $85, so it skips this effect on the reviewed path.
87:895F   8   8   JSL $84A4AB       ; Request the effect only on the matching group.
87:8963   8   8   JSL $8283A3       ; Clear the projectile record through the common service.
87:8967   8   8   RTS               ; Shared return for both the retained and retired outcomes.
```

### 87:9ED4

Facing compares unsigned whole-pixel X before selecting the next body velocity.

```asm
; Source    M   X   Instruction       Interpretation
87:9ED4   8   8   REP #$20          ; Use word A for the coordinate subtraction.
87:9ED6  16   8   LDA $0BAD
87:9ED9  16   8   SEC
87:9EDA  16   8   SBC $05           ; Subtract the actor X from player X.
87:9EDC  16   8   BCC $87:9EE9      ; Borrow takes the left-facing branch. Equality stays on the right-facing path.
87:9EDE  16   8   SEP #$20          ; Restore byte A.
87:9EE0   8   8   LDA #$40
87:9EE2   8   8   ORA $11
87:9EE4   8   8   STA $11           ; Set bit 6 without changing other attribute bits.
87:9EE6   8   8   JMP $9EF1         ; Return through the shared long return.
```

### 87:9EE9

Player strictly to the left.

```asm
; Source    M   X   Instruction       Interpretation
87:9EE9  16   8   SEP #$20          ; Restore byte A.
87:9EEB   8   8   LDA #$BF
87:9EED   8   8   AND $11           ; Clear only facing bit 6.
87:9EEF   8   8   STA $11           ; Store the attribute.
87:9EF1   8   8   RTL               ; Return to the body velocity helper.
```

### 87:D607

Execute one body phase before resolving weapon hits.

```asm
; Source    M   X   Instruction       Interpretation
87:D607   8   8   LDX $01           ; Read the phase as a byte displacement.
87:D609   8   8   JSR ($D649,X)     ; Select one of four word entries in bank $87. The first handler starts after the eight-byte table.
87:D60C   8   8   LDA $27           ; Test the complete HP byte before checking a new weapon contact.
87:D60E   8   8   BEQ $87:D636      ; A zero byte skips the weapon and palette paths and goes to the player contact call.
87:D610   8   8   JSL $849B43       ; Run the common player-weapon test after the selected phase.
87:D614   8   8   BEQ $87:D630      ; No reported hit follows the normal palette path.
87:D616   8   8   LDA $27
87:D618   8   8   AND #$7F          ; Keep only the low seven HP bits for the fatality test.
87:D61A   8   8   BNE $87:D628      ; Remaining HP takes the hurt palette path.
87:D61C   8   8   JSL $84A4AB       ; Request the defeat effect.
87:D620   8   8   LDA #$01          ; Set drop argument one.
87:D622   8   8   JSL $84A37F       ; Invoke the shared item-drop service once.
87:D626   8   8   BRA $87:D644      ; Skip player contact, submission and camera testing on the fatal path.
```

### 87:D628

Nonfatal weapon impact.

```asm
; Source    M   X   Instruction       Interpretation
87:D628   8   8   LDA #$F1
87:D62A   8   8   AND $11           ; Mask the current attribute with $F1 to clear bits 1 through 3.
87:D62C   8   8   STA $11           ; Write the changed attribute.
87:D62E   8   8   BRA $87:D636      ; Join the contact pass without restoring the normal bits this update.
```

### 87:D630

Normal palette and common body tail. The fatal path enters at the cleanup call.

```asm
; Source    M   X   Instruction       Interpretation
87:D630   8   8   LDA $34           ; Read the saved attribute bits.
87:D632   8   8   ORA $11           ; Merge them into the live attribute.
87:D634   8   8   STA $11           ; Publish the result.
87:D636   8   8   JSL $849B03       ; Test contact against the player.
87:D63A   8   8   JSL $8280B4       ; Request display submission.
87:D63E   8   8   JSL $82806E       ; Check lifetime separately from display eligibility.
87:D642   8   8   BCC $87:D648      ; Carry clear retains the body.
87:D644   8   8   JSL $828387       ; Fatal or distant bodies use the same slot cleanup.
```

### 87:D648

Width-independent long return. A retained actor normally reaches this instruction with X8 and retirement can leave X16.

```asm
; Source    M   X   Instruction       Interpretation
87:D648   8   8   RTL               ; The linked cleanup may leave X16. Return has no width-dependent operand.
```

### 87:D651

Initialize a forced first jump and retain the home column.

```asm
; Source    M   X   Instruction       Interpretation
87:D651   8   8   JSL $82827D       ; Common regular actor setup writes phase two and establishes the actor attributes.
87:D655   8   8   LDA $11
87:D657   8   8   AND #$0E          ; Isolate attribute bits 1 through 3.
87:D659   8   8   STA $34           ; Save the bits used by the no-hit path.
87:D65B   8   8   LDA #$04
87:D65D   8   8   STA $27           ; Initialize HP to four.
87:D65F   8   8   LDA #$01
87:D661   8   8   STA $28           ; Select resistance row one.
87:D663   8   8   LDA #$04
87:D665   8   8   STA $26           ; Initialize contact damage to four.
87:D667   8   8   LDA #$04
87:D669   8   8   STA $12           ; Write four to the submission selector.
87:D66B   8   8   LDA #$FF
87:D66D   8   8   STA $2F           ; Initialize the airborne byte to $FF.
87:D66F   8   8   STZ $35           ; Clear the preparation flag.
87:D671   8   8   STZ $36           ; Reset the action choice.
87:D673   8   8   STZ $37           ; Clear the one-shot emission latch.
87:D675   8   8   STZ $38           ; Reset the counted jump streak.
87:D677   8   8   STZ $3B           ; Clear the home-limit override.
87:D679   8   8   REP #$20          ; Use word A for the collider and coordinate.
87:D67B  16   8   LDA #$D3F8
87:D67E  16   8   STA $20           ; Store the collider offset $D3F8.
87:D680  16   8   LDA $05
87:D682  16   8   STA $39           ; Save the original integer X as the fixed home column.
87:D684  16   8   SEP #$20          ; Restore byte A.
87:D686   8   8   LDA #$01
87:D688   8   8   STA $33           ; Set the initial wait to one.
87:D68A   8   8   JSR $D76A         ; Face the player and prepare motion.
87:D68D   8   8   LDA #$01
87:D68F   8   8   STA $36           ; Force choice one without calling the generator.
87:D691   8   8   LDA #$05
87:D693   8   8   JSL $848F07       ; Select sequence five and return without moving.
87:D697   8   8   RTS
```

### 87:D698

The exact flag value one takes priority over standing logic.

```asm
; Source    M   X   Instruction       Interpretation
87:D698   8   8   LDA $0F
87:D69A   8   8   CMP #$01
87:D69C   8   8   BEQ $87:D6E8      ; A match advances the sequence without decrementing the timer.
87:D69E   8   8   LDA $33
87:D6A0   8   8   CMP #$10
87:D6A2   8   8   BNE $87:D6B3      ; Test for a home check only when the old countdown equals 16.
87:D6A4   8   8   JSR $D791         ; Evaluate the distance from the saved home column.
87:D6A7   8   8   LDA $3B
87:D6A9   8   8   BNE $87:D6B1      ; A forced inward turn suppresses player facing this update.
87:D6AB   8   8   JSR $D76A         ; Otherwise refresh facing and launch velocity against the player.
87:D6AE   8   8   JMP $D6B3         ; Continue at the shared decrement.
```

### 87:D6B1

Consume an override if present and test the existing action choice when the timer expires.

```asm
; Source    M   X   Instruction       Interpretation
87:D6B1   8   8   STZ $3B           ; Clear the one-update turn flag.
87:D6B3   8   8   DEC $33           ; Count down only after marker processing.
87:D6B5   8   8   BNE $87:D6F5      ; A nonzero counter returns immediately.
87:D6B7   8   8   LDA $36
87:D6B9   8   8   BEQ $87:D6CC      ; An unset choice calls the random selector.
87:D6BB   8   8   CMP #$01
87:D6BD   8   8   BEQ $87:D6CF      ; Choice one enters jump preparation.
87:D6BF   8   8   LDA #$02
87:D6C1   8   8   JSL $848F07       ; Any other committed choice selects shooting sequence two.
87:D6C5   8   8   LDA #$06
87:D6C7   8   8   STA $01           ; Enter phase six.
87:D6C9   8   8   JMP $D6F5         ; Return without emitting on this transition.
```

### 87:D6CC

A fresh random decision falls through to preparation even when the result is shooting.

```asm
; Source    M   X   Instruction       Interpretation
87:D6CC   8   8   JSR $D7D3         ; Call the selector only for an unset choice.
87:D6CF   8   8   INC $33           ; Increment the just-expired timer back to one.
87:D6D1   8   8   LDA $35
87:D6D3   8   8   BNE $87:D6E4      ; If preparation has already started, inspect the existing marker.
87:D6D5   8   8   LDA #$00
87:D6D7   8   8   STA $0B           ; Clear the descent latch in the original subtype byte.
87:D6D9   8   8   JSL $848F07       ; Select sequence zero.
87:D6DD   8   8   LDA #$01
87:D6DF   8   8   STA $35           ; Mark preparation started.
87:D6E1   8   8   JMP $D6F5         ; Return without advancing the new sequence.
```

### 87:D6E4

Advance the current preparation sequence or enter the jump.

```asm
; Source    M   X   Instruction       Interpretation
87:D6E4   8   8   LDA $0F
87:D6E6   8   8   BNE $87:D6EF      ; A nonzero old flag reaching this point completes preparation. Exact one was handled before countdown.
87:D6E8   8   8   JSL $848EEA       ; Advance the current sequence, also used for the earlier exact-one case.
87:D6EC   8   8   JMP $D6F5         ; Return without checking the newly loaded marker.
```

### 87:D6EF

Enter the airborne phase without integrating on this dispatch.

```asm
; Source    M   X   Instruction       Interpretation
87:D6EF   8   8   LDA #$04
87:D6F1   8   8   STA $01           ; Set phase four.
87:D6F3   8   8   STZ $35           ; Clear the preparation latch.
87:D6F5   8   8   RTS               ; Shared return for all standing outcomes.
```

### 87:D6F6

Integrate before testing terrain contacts.

```asm
; Source    M   X   Instruction       Interpretation
87:D6F6   8   8   JSL $8281E8       ; Apply the shared gravity and position update.
87:D6FA   8   8   JSL $8491BE       ; Resolve level contacts against the body collider.
87:D6FE   8   8   LDA $2B
87:D700   8   8   AND #$01
87:D702   8   8   BEQ $87:D709      ; Test horizontal bit 1 only if bit 0 is clear.
87:D704   8   8   STZ $1A           ; Byte STZ clears only the low byte of the stored horizontal speed.
87:D706   8   8   JMP $D711         ; Continue at the floor test.
```

### 87:D709

A landing resets the choice and timer before the descent path.

```asm
; Source    M   X   Instruction       Interpretation
87:D709   8   8   LDA $2B
87:D70B   8   8   AND #$02
87:D70D   8   8   BEQ $87:D711      ; Bit 1 clear skips the second horizontal clear.
87:D70F   8   8   STZ $1A           ; Clear only the low velocity byte for contact bit 1 as well.
87:D711   8   8   LDA $2B
87:D713   8   8   AND #$04
87:D715   8   8   BEQ $87:D72A      ; If bit 2 is clear, test the vertical speed instead.
87:D717   8   8   LDA #$02
87:D719   8   8   STA $01           ; Set standing phase two.
87:D71B   8   8   STZ $36           ; Remove the previous choice.
87:D71D   8   8   LDA #$1E
87:D71F   8   8   STA $33           ; Set a 30-count wait.
87:D721   8   8   LDA #$05
87:D723   8   8   JSL $848F07       ; Select sequence five. This branch does not clear the stored vertical speed.
87:D727   8   8   JMP $D747         ; Return without changing the descent latch here.
```

### 87:D72A

Test upward velocity as a signed word.

```asm
; Source    M   X   Instruction       Interpretation
87:D72A   8   8   REP #$20          ; Select word A before reading the sign.
87:D72C  16   8   LDA $1C
87:D72E  16   8   BPL $87:D741      ; Nonnegative speed advances the rising sequence.
87:D730  16   8   SEP #$20          ; Return to byte A on the descending path.
87:D732   8   8   LDA $0B
87:D734   8   8   BNE $87:D747      ; A set descent latch holds the current sequence without another advance.
87:D736   8   8   LDA #$01
87:D738   8   8   STA $0B           ; Set the latch once.
87:D73A   8   8   JSL $848F07       ; Select sequence one.
87:D73E   8   8   JMP $D747         ; Return with the descending pose held.
```

### 87:D741

Rising or stationary airborne body.

```asm
; Source    M   X   Instruction       Interpretation
87:D741  16   8   SEP #$20          ; Restore byte A.
87:D743   8   8   JSL $848EEA       ; Advance the sequence only on this path.
```

### 87:D747

Airborne update return.

```asm
; Source    M   X   Instruction       Interpretation
87:D747   8   8   RTS               ; All airborne paths return in byte mode.
```

### 87:D748

Shooting tests the current marker before the sequence tick.

```asm
; Source    M   X   Instruction       Interpretation
87:D748   8   8   LDA $37
87:D74A   8   8   BNE $87:D759      ; Suppress repeated attempts while the latch is set.
87:D74C   8   8   LDA $0F
87:D74E   8   8   CMP #$01
87:D750   8   8   BNE $87:D759      ; Only an exact marker of one allows an attempt.
87:D752   8   8   JSR $D7F7         ; Try to allocate one enemy projectile.
87:D755   8   8   LDA #$01
87:D757   8   8   STA $37           ; Set the latch even if no slot was available.
87:D759   8   8   LDA $0F
87:D75B   8   8   BMI $87:D764      ; A negative old flag ends the firing phase.
87:D75D   8   8   JSL $848EEA       ; Otherwise tick the animation.
87:D761   8   8   JMP $D769         ; Return without rechecking the new marker.
```

### 87:D764

Shooting completion.

```asm
; Source    M   X   Instruction       Interpretation
87:D764   8   8   JSR $D849         ; Restore standing state and wait.
87:D767   8   8   STZ $37           ; Reopen the emission gate for a later shot.
87:D769   8   8   RTS
```

### 87:D76A

Face the player unless the home-turn path enters at $87:D76E.

```asm
; Source    M   X   Instruction       Interpretation
87:D76A   8   8   JSL $879ED4       ; Bit 6 becomes set when player X is at least the current actor X.
87:D76E   8   8   LDA $11
87:D770   8   8   AND #$40
87:D772   8   8   BEQ $87:D77E      ; Bit clear selects the negative speed.
87:D774   8   8   REP #$20          ; Widen A for signed 8.8 velocity.
87:D776  16   8   LDA #$0180
87:D779  16   8   STA $1A           ; Write +384 subpixels per update.
87:D77B  16   8   JMP $D785         ; Join the vertical setup with word A.
```

### 87:D77E

Left-facing launch preparation.

```asm
; Source    M   X   Instruction       Interpretation
87:D77E   8   8   REP #$20          ; Widen A.
87:D780  16   8   LDA #$FE80
87:D783  16   8   STA $1A           ; Store -384 subpixels per update.
```

### 87:D785

Both facing paths install the same vertical motion.

```asm
; Source    M   X   Instruction       Interpretation
87:D785  16   8   LDA #$0400
87:D788  16   8   STA $1C           ; Write upward velocity $0400 or four pixels per update.
87:D78A  16   8   SEP #$20          ; Narrow A.
87:D78C   8   8   LDA #$40
87:D78E   8   8   STA $1E           ; Write gravity $40 in the low byte.
87:D790   8   8   RTS
```

### 87:D791

Check the right-hand home limit with unsigned words.

```asm
; Source    M   X   Instruction       Interpretation
87:D791   8   8   REP #$20          ; Use 16-bit A.
87:D793  16   8   LDA $39
87:D795  16   8   STA $0002         ; Store the fixed anchor in scratch.
87:D798  16   8   LDA #$0080
87:D79B  16   8   STA $0000         ; Set the distance threshold to 128 pixels.
87:D79E  16   8   LDA $05
87:D7A0  16   8   SEC
87:D7A1  16   8   SBC $0002         ; Subtract home from current integer X.
87:D7A4  16   8   BCC $87:D7B6      ; Borrow selects the left-hand test.
87:D7A6  16   8   CMP $0000
87:D7A9  16   8   BCC $87:D7D0      ; Distance below 128 returns without forcing a direction.
87:D7AB  16   8   SEP #$20
87:D7AD   8   8   LDA $11
87:D7AF   8   8   AND #$BF          ; Clear facing bit 6 to direct motion left.
87:D7B1   8   8   STA $11           ; Save the inward facing.
87:D7B3   8   8   JMP $D7C9         ; Skip the negative-difference path.
```

### 87:D7B6

Left of home, form the magnitude before comparing.

```asm
; Source    M   X   Instruction       Interpretation
87:D7B6  16   8   REP #$20
87:D7B8  16   8   EOR #$FFFF        ; Complement and increment the borrowed result.
87:D7BB  16   8   INC A
87:D7BC  16   8   CMP $0000
87:D7BF  16   8   BCC $87:D7D0      ; Distances below 128 do not override facing.
87:D7C1  16   8   SEP #$20
87:D7C3   8   8   LDA $11
87:D7C5   8   8   ORA #$40          ; Set bit 6 to face right.
87:D7C7   8   8   STA $11           ; Write the inward direction.
```

### 87:D7C9

Commit a home override.

```asm
; Source    M   X   Instruction       Interpretation
87:D7C9   8   8   LDA #$01
87:D7CB   8   8   STA $3B           ; Mark the turn as already decided.
87:D7CD   8   8   JSR $D76E         ; Enter velocity preparation after the face-player call.
```

### 87:D7D0

Return from either home check.

```asm
; Source    M   X   Instruction       Interpretation
87:D7D0  16   8   SEP #$20          ; Normalize A to eight bits. Short distances enter with word A, forced turns with byte A.
87:D7D2   8   8   RTS
```

### 87:D7D3

Make a random action choice.

```asm
; Source    M   X   Instruction       Interpretation
87:D7D3   8   8   JSL $849086       ; Advance the generator once.
87:D7D7   8   8   AND #$03          ; Keep the low two bits.
87:D7D9   8   8   BNE $87:D7E4      ; A nonzero sample tries the counted jump path.
87:D7DB   8   8   LDA #$02
87:D7DD   8   8   STA $36           ; Zero selects shooting.
87:D7DF   8   8   STZ $38           ; Clear the streak.
87:D7E1   8   8   JMP $D7F6         ; Return to preparation without testing the new choice again.
```

### 87:D7E4

Count proposed jumps and override the fourth consecutive proposal.

```asm
; Source    M   X   Instruction       Interpretation
87:D7E4   8   8   LDA #$01
87:D7E6   8   8   STA $36           ; Set choice one provisionally.
87:D7E8   8   8   INC $38           ; Increment the streak byte.
87:D7EA   8   8   LDA #$03
87:D7EC   8   8   CMP $38           ; Compare three against the new count.
87:D7EE   8   8   BPL $87:D7F6      ; BPL tests the subtraction sign. For reachable counts one through four this retains choices one through three.
87:D7F0   8   8   LDA #$02
87:D7F2   8   8   STA $36           ; Count four forces shooting.
87:D7F4   8   8   STZ $38           ; Clear the streak for the next decision.
87:D7F6   8   8   RTS
```

### 87:D7F7

Create an independent laser record only on successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
87:D7F7   8   8   REP #$10          ; Widen X and Y before the allocator.
87:D7F9   8  16   JSL $828358       ; Scan eight projectile records with a $40-byte stride.
87:D7FD   8  16   BNE $87:D846      ; On failure skip all slot writes and restore widths.
87:D7FF   8  16   INC $0000,X       ; Mark the free status byte active.
87:D802   8  16   LDA #$22
87:D804   8  16   STA $000A,X       ; Set enemy projectile ID $22.
87:D807   8  16   LDA $18
87:D809   8  16   STA $0018,X       ; Copy the body resource byte.
87:D80C   8  16   LDA $34
87:D80E   8  16   ORA $11           ; Combine the saved normal attribute bits with the live attribute.
87:D810   8  16   STA $0011,X       ; Store the recombined shot attribute.
87:D813   8  16   LDA #$03
87:D815   8  16   STA $000B,X       ; Install sequence selector three.
87:D818   8  16   LDA #$85
87:D81A   8  16   STA $0016,X       ; Set group $85.
87:D81D   8  16   LDA $11
87:D81F   8  16   AND #$40
87:D821   8  16   BEQ $87:D82E      ; Facing bit clear selects leftward velocity.
87:D823   8  16   REP #$20
87:D825  16  16   LDA #$0240
87:D828  16  16   STA $001A,X       ; Store +576 subpixels or 2.25 pixels per update.
87:D82B  16  16   JMP $D836         ; Continue with word A and word indices.
```

### 87:D82E

Prepare the leftward laser.

```asm
; Source    M   X   Instruction       Interpretation
87:D82E   8  16   REP #$20          ; Select word A.
87:D830  16  16   LDA #$FDC0
87:D833  16  16   STA $001A,X       ; Write -576 subpixels per active movement.
```

### 87:D836

Copy integer coordinates only, leaving both slot fractions intact.

```asm
; Source    M   X   Instruction       Interpretation
87:D836  16  16   LDA $05
87:D838  16  16   STA $0005,X       ; Store parent X without an immediate muzzle offset.
87:D83B  16  16   LDA $08
87:D83D  16  16   STA $0008,X       ; Store parent Y.
87:D840  16  16   LDA #$D402
87:D843  16  16   STA $0020,X       ; Write the projectile collider offset $D402. No owner link is written by the producer.
```

### 87:D846

Return regardless of pool availability.

```asm
; Source    M   X   Instruction       Interpretation
87:D846  16  16   SEP #$30          ; Success enters with word A and exhaustion with byte A. SEP normalizes both widths before the caller sets its latch.
87:D848   8   8   RTS
```

### 87:D849

Reset the post-shot standing state.

```asm
; Source    M   X   Instruction       Interpretation
87:D849   8   8   LDA #$05
87:D84B   8   8   JSL $848F07       ; Restore sequence five.
87:D84F   8   8   LDA #$1E
87:D851   8   8   STA $33           ; Set the 30-count wait.
87:D853   8   8   LDA #$02
87:D855   8   8   STA $01           ; Set phase two.
87:D857   8   8   STZ $36           ; Clear the choice.
87:D859   8   8   STZ $35           ; Clear the preparation latch.
87:D85B   8   8   RTS
```

## Sources

- `docs/enemies/native/raybit-controller.md`
- `docs/enemies/native/raybit-source.json`
- `docs/levels/entity-proximity-activation.md`
- `docs/parity/penguin-stage-begin/raybit-fix/README.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharpShared/Engine/Enemies/X1/X1RayBitControl.cs`
- `XSharp/Engine/Entities/Enemies/RayBit/RayBit.cs`
- `XSharp/Engine/Entities/Enemies/RayBit/RayBitShot.cs`
- `XSharp.Tests/X1RayBitControlTests.cs`

## Open questions

- This is a static review of X1 USA 1.0. The five placement records are not evidence of simultaneous admission. The existing Penguin capture review covers a bounded prefix and does not establish whole-scene parity or other revisions.
- The shared collision, animation, drop and camera services are identified at their call boundaries. Geometry, damage from each weapon and the actual occupancy of the projectile pool on a given update are not reconstructed here.
- The slot clear at $82:83A3 and the free-word test leave +$28 untouched. A previous $FF would wrap to zero on INC and expose the weapon-scan branch. RayBitShot.OnSpawn instead sets Invincible and ignores hit responses. No in-game occurrence of such an inherited value or resulting damage difference has been established.
- The native body reaches its post-phase weapon test even after initialization. The XSharp player-first adapter defers CheckOriginalWeapons when the current frame equals initializedFrame. Native admission to a hit also depends on the slot submission flag. Call ordering alone does not prove a first-frame contact discrepancy.
