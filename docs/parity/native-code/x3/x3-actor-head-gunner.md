# X3 — Head Gunner firing, receiver order and Parasitic Bomb links

Static X3 USA review, SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. Type 3 ID $18 reaches $07:C43F. The 15 native stage streams contain 36 standard placements across decimal stages 0, 1, 3, 4 and 5. Their subtypes are 0 (33 times), 1 (once) and 2 (twice). The nine $80 placements in stage 10 belong to the Customer variant. These counts agree with the packaged event lists where present. For standard placements Blast Hornet ownership governs reinforcement. A failed horizontal allocation still consumes the release marker. Receiver $04 column $08 yields $84 and dispatches by byte offset 4. The resulting reciprocal link returns zero to the gun's upper scan, so the base scan remains possible. The bomb becomes attack $1E and selects a stationary carrier. A separate auxiliary slot allocation gates the native countdown seed. The code uses byte A and indexes at actor dispatch, with explicit widening for coordinates, link pointers and slot scans. Absolute data tables assume the documented X3 data bank $06.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Head Gunner direct page | +$01 | 1 | Even routine byte offset. The link replaces active routine 2 with $0A without directly damaging HP. | `07:C43F`, `07:C4B1`, `07:C54F`, `04:D022`, `02:DE9E` |
| Head Gunner direct page | +$02 | 1 | Action offset zero for horizontal fire, two for the reinforced alternate. Routine 4 interprets zero as defeat with effects and nonzero as silent retirement. | `07:C4B3`, `07:C508`, `07:C545`, `07:C54B`, `07:C558`, `07:C5D8`, `02:DE7A` |
| Head Gunner direct page | +$0B | 1 | Placed subtype. Bit 7 selects the separate Customer class. Low values zero, one and two select player, right and left in the standard placements. | `07:C45B`, `07:C475`, `07:C4A5` |
| Head Gunner direct page | +$0F | 1 | Current script flags. Bit 7 returns to idle. Exact value one can trigger the horizontal shot. | `07:C5E3`, `07:C5F6` |
| Head Gunner direct page | +$11 | 1 | Bit 6 encodes facing and selects the mirrored muzzle pair. | `07:C467`, `07:C46D`, `07:C4FC`, `07:C677`, `07:C723` |
| Head Gunner direct page | +$20 | 2 | Short receiver descriptor pointer in bank $06, changed before each weapon scan. | `07:C51B`, `07:C52C` |
| Head Gunner direct page | +$26 | 1 | Contact damage starts at 4 and reinforcement adds 2. | `07:C487`, `07:C48C` |
| Head Gunner direct page | +$27 | 1 | Base HP 12, plus 6 when reinforced. The scan clears bit 7 before checking HP. | `07:C480`, `07:C485`, `04:CB76`, `04:CB7A` |
| Head Gunner direct page | +$28 | 1 | Receiver row 4 from the event initializer. The word fetch masks out the neighboring byte. | `04:CEEC`, `04:CEF3` |
| Head Gunner direct page | +$33 | 2 | Weapon slot address while linked. The low byte is checked before the word is loaded. | `04:D028`, `02:DE63`, `02:DE69` |
| Head Gunner direct page | +$35 | 1 | Horizontal delay measured in eligible dispatches. The initial 48 decrements are independent of the marker. | `07:C4CF`, `07:C5A3`, `07:C5B1`, `07:C5C9` |
| Head Gunner direct page | +$36 | 1 | Muzzle index. The first release uses zero and the second uses one. | `07:C4CB`, `07:C5AD`, `07:C5C5`, `07:C672` |
| Head Gunner direct page | +$38 | 1 | Reinforcement byte for stats, box, reload and shot behavior. | `07:C473`, `07:C4A3`, `07:C50D`, `07:C5B6`, `07:C66A` |
| Head Gunner direct page | +$39 | 1 | Release latch cleared on a newly armed attack. Allocation failure leaves it set. | `07:C5A7`, `07:C5FA`, `07:C600` |
| Hostile projectile slot indexed by X | +$05 | 2 | Integer muzzle X, leaving the fraction at +$04 intact. | `07:C68B` |
| Hostile projectile slot indexed by X | +$08 | 2 | Integer muzzle Y, leaving the fraction at +$07 intact. | `07:C694` |
| Hostile projectile slot indexed by X | +$38 | 1 | Inherited reinforcement flag, distinct from the player bomb's two-byte link at the same offset. | `07:C66C` |
| Player bomb and carrier slot | +$00 | 1 | Bit 6 requests the wide coordinate copy when the receiver follows the carrier. | `01:976B`, `02:DE6B`, `02:DE6E` |
| Player bomb and carrier slot | +$02 | 1 | Link marker $FF, then wrap phase zero, then anchor phase 4. | `04:D019`, `01:9761`, `01:976F`, `01:9803` |
| Player bomb and carrier slot | +$03 | 1 | Response-table displacement 4 before wrap completion. Then a separate first-dispatch latch. | `04:D01D`, `01:97D5`, `01:9801`, `01:9805`, `01:98C8` |
| Player bomb and carrier slot | +$0A | 1 | Player attack ID changes from $08 to $1E before carrier dispatch. | `04:CEE3`, `01:9767`, `00:DBFF` |
| Player bomb and carrier slot | +$37 | 1 | Anchor countdown. Seeded to 240 only on the successful allocation branch. The first stationary update bypasses decrement. | `01:97DE`, `01:98D9` |
| Player bomb and carrier slot | +$38 | 2 | Direct-page address of the captured gun. Distinct from the impact words written at +$33 and +$35. | `04:D02B`, `01:9783` |
| Bank $06 tables | $E301 | 5 | Record $18 at $E28E plus 5 times 23. Assembly $2A, graphics $28, damage 4, HP 12, receiver 4. | `07:C451` |
| Bank $06 tables | $C0B3 | 16 | Four signed integer X,Y word pairs, stride 4 bytes. Left offsets are (-12,-8) and (-15,-4). Right offsets are (12,-8) and (15,-4). | `07:C688`, `07:C691` |
| Bank $06 tables | $E4AD | 2 | Relative word $0104 selects the row at $E5A9. Its column 8 at $E5B1 is $84, not numeric damage. | `04:CEF3`, `04:CEF7` |
| Bank $06 tables | $B93A | 1 | Index one in the carrier timer table. Displacement 4 maps to the byte $F0. | `01:97D9`, `01:97DB` |
| Shared low memory | $1FBE | 1 | Bit 6 represents Blast Hornet ownership. A standard placement reads it only during setup. | `07:C479`, `07:C47C` |
| Shared low memory | $1F2F | 1 | Shared live attack column. Another hit before the gun's next dispatch can change the drop-row input. | `04:CF03`, `07:C580` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA5F` | `7F FB` | `00` | `00:FB7F` | `00:DD24` | Event $18. Bank-zero table starts at $FA2F with two-byte stride. |
| `07:C445` | `51 C4` | `07` | `07:C451` | `07:C441` | Routine zero initializes a placement. |
| `07:C447` | `FA C4` | `07` | `07:C4FA` | `07:C441` | Routine 2 updates and checks receivers. |
| `07:C449` | `56 C5` | `07` | `07:C556` | `07:C441` | Routine 4 selects defeat effects or silent release. |
| `07:C44B` | `E2 C4` | `07` | `07:C4E2` | `07:C441` | Routine 6 examines the separate reaction gate. |
| `07:C44D` | `EF C4` | `07` | `07:C4EF` | `07:C441` | Routine 8 resumes ordinary processing. |
| `07:C44F` | `F5 C4` | `07` | `07:C4F5` | `07:C441` | Routine $0A follows the response helper. |
| `07:C552` | `9E C5` | `07` | `07:C59E` | `07:C50A` | Action 0 controls horizontal fire. |
| `07:C554` | `06 C6` | `07` | `07:C606` | `07:C50A` | Action 2 selects the reinforced mortar cycle. |
| `04:CFE8` | `0E D0` | `04` | `04:D00E` | `04:CF19` | Response $84 selects offset 4 into the table at $CFE4. |
| `00:F7B8` | `1C F8` | `00` | `00:F81C` | `00:DC03` | Column $08 indexes the player weapon table at $F7A8. |
| `00:F7E4` | `8A F8` | `00` | `00:F88A` | `00:DC03` | Column $1E after converting the shot. |
| `01:96F5` | `61 97` | `01` | `01:9761` | `01:96EC` | Weapon routine 6 processes the link marker. |
| `01:97B0` | `BC 97` | `01` | `01:97BC` | `01:97AD` | Initialize the carrier. |
| `01:97B2` | `EA 97` | `01` | `01:97EA` | `01:97AD` | Run its phase without repeating allocation. |
| `01:97BA` | `FA 99` | `01` | `01:99FA` | `01:97AD` | Carrier cleanup at routine $0A. |
| `01:97EF` | `F7 97` | `01` | `01:97F7` | `01:97EC` | Carrier phase zero processes the wrap. |
| `01:97F3` | `C2 98` | `01` | `01:98C2` | `01:97EC` | Carrier phase 4 anchors this receiver. |
| `00:FB80` | `3F C4 07` | encoded | `07:C43F` | `00:FB7F` | Run the gunner's outer dispatch. |
| `07:C452` | `5C E1 02` | encoded | `02:E15C` | `07:C451` | Install the event record. |
| `07:C4F6` | `F6 DD 02` | encoded | `02:DDF6` | `07:C4F5` | Bypass normal attack logic for a linked receiver. |
| `07:C520` | `74 CB 04` | encoded | `04:CB74` | `07:C51F` | Scan against the upper box. |
| `07:C531` | `74 CB 04` | encoded | `04:CB74` | `07:C530` | Scan against the base on zero. |
| `07:C59F` | `17 C7` | `07` | `07:C717` | `07:C59E` | Test facing before decrementing. |
| `07:C603` | `4B C6` | `07` | `07:C64B` | `07:C602` | Attempt one horizontal child after latching. |
| `07:C64E` | `DE D8 02` | encoded | `02:D8DE` | `07:C64D` | Allocate a hostile shot. |
| `04:CBB1` | `DC CE` | `04` | `04:CEDC` | `04:CBB0` | Resolve the active receiver against the overlapping shot. |
| `00:F81D` | `EA 96 01` | encoded | `01:96EA` | `00:F81C` | Dispatch the original bomb. |
| `00:F88B` | `AB 97 01` | encoded | `01:97AB` | `00:F88A` | Dispatch the converted carrier. |
| `01:97C3` | `73 D8 02` | encoded | `02:D873` | `01:97C2` | Acquire an auxiliary record before seeding the countdown. |
| `01:98E5` | `EF 99` | `01` | `01:99EF` | `01:98E4` | Begin timeout processing. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DD20

Select the type 3 event veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:DD20   8   8   LDA $0A           ; Read the actor ID as a byte.
00:DD22   8   8   ASL A             ; Double for a word displacement.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Event $18 selects the word at $00:FA5F.
```

### 00:FB7F

Enter the shared gunner body.

```asm
; Source    M   X   Instruction       Interpretation
00:FB7F   8   8   JSL $07C43F       ; Call the bank-$07 actor and return to the local dispatch loop.
00:FB83   8   8   RTS
```

### 07:C43F

Dispatch the gun routine.

```asm
; Source    M   X   Instruction       Interpretation
07:C43F   8   8   LDX $01           ; Read the even byte offset at +$01.
07:C441   8   8   JSR ($C445,X)     ; Six program-bank words select routines $00 through $0A.
07:C444   8   8   RTL
```

### 07:C451

Establish base stats and an explicit left-facing placement.

```asm
; Source    M   X   Instruction       Interpretation
07:C451   8   8   JSL $02E15C       ; ID $18 gives record $06:E301 at $E28E plus five times $17. It supplies contact 4, HP 12 and receiver 4.
07:C455   8   8   LDA #$06
07:C457   8   8   STA $12
07:C459   8   8   STZ $2F
07:C45B   8   8   LDA $0B
07:C45D   8   8   AND #$7F          ; Mask off the Customer bit before testing orientation.
07:C45F   8   8   BEQ $07:C46F      ; Zero defers facing to the player comparison.
07:C461   8   8   CMP #$01
07:C463   8   8   BEQ $07:C46B      ; One selects right.
07:C465   8   8   LDA #$40
07:C467   8   8   TRB $11           ; Remaining nonzero values clear bit 6.
07:C469   8   8   BRA $07:C46F
```

### 07:C46B

Set the forced right-facing direction.

```asm
; Source    M   X   Instruction       Interpretation
07:C46B   8   8   LDA #$40
07:C46D   8   8   TSB $11           ; Set bit 6 without replacing the other attributes.
```

### 07:C46F

Distinguish a standard gun's reinforcement from variant identity.

```asm
; Source    M   X   Instruction       Interpretation
07:C46F   8   8   LDA $11
07:C471   8   8   STA $10           ; Cache the attributes before the player-facing call.
07:C473   8   8   STZ $38           ; Default to unreinforced.
07:C475   8   8   LDA $0B
07:C477   8   8   BMI $07:C480      ; The signed subtype branch bypasses the weapon check for the other variant.
07:C479   8   8   LDA $1FBE
07:C47C   8   8   BIT #$40
07:C47E   8   8   BNE $07:C4A5      ; A standard gun skips reinforcement only with bit 6 of $1FBE set.
07:C480   8   8   LDA $27
07:C482   8   8   CLC
07:C483   8   8   ADC #$06
07:C485   8   8   STA $27           ; Raise HP to 18.
07:C487   8   8   LDA $26
07:C489   8   8   CLC
07:C48A   8   8   ADC #$02
07:C48C   8   8   STA $26           ; Raise contact damage to 6.
07:C48E   8   8   REP #$10
07:C490   8  16   LDA $11
07:C492   8  16   AND #$0E
07:C494   8  16   ASL A
07:C495   8  16   ASL A
07:C496   8  16   ASL A
07:C497   8  16   TAX
07:C498   8  16   LDY #$01D2
07:C49B   8  16   JSL $01804A       ; Pass the selected attribute offset and resource to the common service.
07:C49F   8  16   SEP #$10
07:C4A1   8   8   LDA #$01
07:C4A3   8   8   STA $38           ; Flag reinforcement independently of the placement subtype.
```

### 07:C4A5

Position the stationary body and seed the first delay.

```asm
; Source    M   X   Instruction       Interpretation
07:C4A5   8   8   LDA $0B
07:C4A7   8   8   AND #$7F
07:C4A9   8   8   BNE $07:C4AF      ; Fixed directions skip the player comparison.
07:C4AB   8   8   JSL $02E13F       ; Face the player only for subtype low bits zero.
07:C4AF   8   8   LDA #$02
07:C4B1   8   8   STA $01           ; Enter routine 2 and clear the action.
07:C4B3   8   8   STZ $02
07:C4B5   8   8   REP #$20
07:C4B7  16   8   LDA $08
07:C4B9  16   8   SEC
07:C4BA  16   8   SBC #$0008
07:C4BD  16   8   STA $08           ; Subtract eight from integer Y without changing its fraction.
07:C4BF  16   8   STZ $1A           ; Clear both velocity words.
07:C4C1  16   8   STZ $1C
07:C4C3  16   8   SEP #$20
07:C4C5   8   8   STZ $1F
07:C4C7   8   8   STZ $1E
07:C4C9   8   8   LDA #$01
07:C4CB   8   8   STA $36           ; Set the muzzle byte to one so the first attack clears it.
07:C4CD   8   8   LDA #$30
07:C4CF   8   8   STA $35           ; Seed 48 eligible dispatches.
07:C4D1   8   8   LDA #$03
07:C4D3   8   8   STA $37           ; Seed the separate three-round counter.
07:C4D5   8   8   LDA #$01
07:C4D7   8   8   BRA $07:C4DB      ; Always initialize with selector 1, skipping the intervening load of zero.
```

### 07:C4DB

Initialize the pose without executing an attack.

```asm
; Source    M   X   Instruction       Interpretation
07:C4DB   8   8   JSL $04B967       ; Install the selected script.
07:C4DF   8   8   LDA $27           ; Load HP and return from initialization.
07:C4E1   8   8   RTS
```

### 07:C4F5

Bypass ordinary attack logic in routine $0A.

```asm
; Source    M   X   Instruction       Interpretation
07:C4F5   8   8   JSL $02DDF6       ; The linked carrier and drill response enter the same shared helper.
07:C4F9   8   8   RTS
```

### 07:C4FA

Retire outside the margin or run one action before receiver checks.

```asm
; Source    M   X   Instruction       Interpretation
07:C4FA   8   8   LDA $10
07:C4FC   8   8   TSB $11           ; Merge saved attributes.
07:C4FE   8   8   JSL $02D636       ; Refresh submission.
07:C502   8   8   JSL $02D58A       ; Check the retirement margin.
07:C506   8   8   BCS $07:C549      ; Carry set selects silent retirement.
07:C508   8   8   LDX $02
07:C50A   8   8   JSR ($C552,X)     ; Index by action byte. Zero is horizontal fire.
07:C50D   8   8   LDA $38           ; Read reinforcement after the action.
07:C50F   8   8   REP #$20
07:C511  16   8   BEQ $07:C518      ; The zero flag survives REP and selects the standard receiver.
07:C513  16   8   LDA #$C095
07:C516  16   8   BRA $07:C51B      ; Otherwise carry $C095 to the first test.
```

### 07:C518

Probe the upper region first, then the base only on a zero return.

```asm
; Source    M   X   Instruction       Interpretation
07:C518  16   8   LDA #$C09F        ; Select the unreinforced upper record.
07:C51B  16   8   STA $20           ; Install the upper pointer as a word, then narrow A.
07:C51D  16   8   SEP #$20
07:C51F   8   8   JSL $04CB74       ; Run the first weapon pass.
07:C523   8   8   BMI $07:C545      ; Negative ends combat.
07:C525   8   8   BNE $07:C538      ; Positive skips the base. The bomb link can return zero despite side effects.
07:C527   8   8   REP #$20
07:C529  16   8   LDA #$C0A9
07:C52C  16   8   STA $20           ; Install the base for a second pass.
07:C52E  16   8   SEP #$20
07:C530   8   8   JSL $04CB74       ; Rescan the slot range with the other box.
07:C534   8   8   BEQ $07:C53C      ; A zero result skips the palette mask change.
07:C536   8   8   BMI $07:C545      ; Negative enters defeat.
07:C538   8   8   LDA #$0E
07:C53A   8   8   TRB $11           ; Clear attribute bits 1 through 3 for the positive result.
07:C53C   8   8   JSL $04B94A       ; Tick the animation after both tests.
07:C540   8   8   JSL $04CB31       ; Check player contact with the last selected descriptor.
07:C544   8   8   RTS
```

### 07:C545

Select defeat with effects.

```asm
; Source    M   X   Instruction       Interpretation
07:C545   8   8   STZ $02           ; Clear the action before entering routine 4.
07:C547   8   8   BRA $07:C54D
```

### 07:C549

Separate retirement from a lethal hit.

```asm
; Source    M   X   Instruction       Interpretation
07:C549   8   8   LDA #$02
07:C54B   8   8   STA $02           ; Preserve a nonzero action for the silent route.
07:C54D   8   8   LDA #$04
07:C54F   8   8   STA $01           ; Both paths select routine 4.
07:C551   8   8   RTS
```

### 07:C59E

Count only eligible shots and arm the first muzzle.

```asm
; Source    M   X   Instruction       Interpretation
07:C59E   8   8   JSR $C717         ; Test signed body X minus player X against facing.
07:C5A1   8   8   BNE $07:C5E3      ; A target behind the gun skips the decrement but still reaches marker logic.
07:C5A3   8   8   DEC $35
07:C5A5   8   8   BNE $07:C5E3      ; An unfinished timer follows the same marker path.
07:C5A7   8   8   STZ $39           ; Reset the one-shot latch only on expiry.
07:C5A9   8   8   LDA $36
07:C5AB   8   8   BEQ $07:C5C3      ; A cleared muzzle selects the other height.
07:C5AD   8   8   STZ $36           ; Choose muzzle zero.
07:C5AF   8   8   LDA #$30
07:C5B1   8   8   STA $35           ; Reload 48 by default.
07:C5B3   8   8   LDA #$02
07:C5B5   8   8   XBA               ; Park selector 2 in the hidden accumulator byte.
07:C5B6   8   8   LDA $38
07:C5B8   8   8   BEQ $07:C5DD      ; Unreinforced guns keep this selector.
07:C5BA   8   8   LDA #$40
07:C5BC   8   8   STA $35           ; Reinforced guns wait 64 and use selector 3.
07:C5BE   8   8   LDA #$03
07:C5C0   8   8   XBA
07:C5C1   8   8   BRA $07:C5DD
```

### 07:C5C3

Arm the other muzzle and choose the next action.

```asm
; Source    M   X   Instruction       Interpretation
07:C5C3   8   8   LDA #$01
07:C5C5   8   8   STA $36           ; Set muzzle one.
07:C5C7   8   8   LDA #$60
07:C5C9   8   8   STA $35           ; A standard unreinforced gun reloads for 96.
07:C5CB   8   8   LDA #$04
07:C5CD   8   8   XBA
07:C5CE   8   8   LDA $38
07:C5D0   8   8   BEQ $07:C5DD      ; Keep selector 4 when unreinforced.
07:C5D2   8   8   LDA #$90
07:C5D4   8   8   STA $35           ; Reinforcement reloads 144.
07:C5D6   8   8   LDA #$02
07:C5D8   8   8   STA $02           ; Transfer future action dispatch to offset 2.
07:C5DA   8   8   LDA #$05
07:C5DC   8   8   XBA
07:C5DD   8   8   XBA               ; Recover the chosen selector from the hidden byte.
07:C5DE   8   8   JSL $04B967       ; Initialize the script without processing its marker this call.
07:C5E2   8   8   RTS
```

### 07:C5E3

Examine flags even when the player moved behind the gun.

```asm
; Source    M   X   Instruction       Interpretation
07:C5E3   8   8   LDA $0F
07:C5E5   8   8   BPL $07:C5F6      ; Nonnegative flags continue to the release test.
07:C5E7   8   8   LDA $38
07:C5E9   8   8   BEQ $07:C5EF      ; The unreinforced end marker returns to selector zero.
07:C5EB   8   8   LDA #$01
07:C5ED   8   8   BRA $07:C5F1      ; Reinforcement returns to selector one.
```

### 07:C5EF

Reset the idle script.

```asm
; Source    M   X   Instruction       Interpretation
07:C5EF   8   8   LDA #$00
07:C5F1   8   8   JSL $04B967       ; Install the selected idle script.
07:C5F5   8   8   RTS
```

### 07:C5F6

Consume one horizontal release marker.

```asm
; Source    M   X   Instruction       Interpretation
07:C5F6   8   8   CMP #$01          ; Require the entire flags byte to equal one.
07:C5F8   8   8   BNE $07:C605
07:C5FA   8   8   LDA $39
07:C5FC   8   8   BNE $07:C605      ; A previously consumed marker suppresses retries.
07:C5FE   8   8   LDA #$01
07:C600   8   8   STA $39           ; Latch before attempting allocation.
07:C602   8   8   JSR $C64B         ; A failed request cannot retry on the next tick of this marker.
07:C605   8   8   RTS
```

### 07:C64B

Allocate a horizontal child and preserve slot fractions.

```asm
; Source    M   X   Instruction       Interpretation
07:C64B   8   8   REP #$10          ; Widen indexes for the slot address.
07:C64D   8  16   JSL $02D8DE       ; Request a free projectile slot.
07:C651   8  16   BNE $07:C6A2      ; Failure jumps past all child writes and the success notification.
07:C653   8  16   INC $0000,X       ; Activate the returned slot.
07:C656   8  16   LDA #$0B
07:C658   8  16   STA $000A,X       ; Write projectile ID $0B.
07:C65B   8  16   LDA $18
07:C65D   8  16   STA $0018,X       ; Copy the object tile offset.
07:C660   8  16   LDA $16
07:C662   8  16   STA $0016,X       ; Copy the assembly.
07:C665   8  16   LDA $11
07:C667   8  16   STA $0011,X       ; Inherit facing and other attributes.
07:C66A   8  16   LDA $38
07:C66C   8  16   STA $0038,X       ; Store the reinforcement byte at child +$38. This is not a parent pointer.
07:C66F   8  16   STZ $000B,X       ; Zero subtype marks horizontal flight.
07:C672   8  16   LDA $36
07:C674   8  16   ASL A
07:C675   8  16   ASL A
07:C676   8  16   TAY               ; Multiply the muzzle by four for two signed words.
07:C677   8  16   LDA $11
07:C679   8  16   BIT #$40
07:C67B   8  16   REP #$20
07:C67D  16  16   BEQ $07:C685      ; A clear bit 6 uses the first two offsets.
07:C67F  16  16   TYA
07:C680  16  16   CLC
07:C681  16  16   ADC #$0008        ; Right facing advances eight bytes.
07:C684  16  16   TAY
07:C685  16  16   LDA $05
07:C687  16  16   CLC
07:C688  16  16   ADC $C0B3,Y
07:C68B  16  16   STA $0005,X       ; Write only integer child X.
07:C68E  16  16   LDA $08
07:C690  16  16   CLC
07:C691  16  16   ADC $C0B5,Y
07:C694  16  16   STA $0008,X       ; Write only integer child Y.
07:C697  16  16   STZ $001C,X       ; Clear vertical speed.
07:C69A  16  16   SEP #$30
07:C69C   8   8   LDA #$13
07:C69E   8   8   JSL $01802B
07:C6A2   8   8   SEP #$30          ; Normalize both widths on success or failure.
07:C6A4   8   8   RTS
```

### 07:C717

Compare the signed word difference with the facing bit.

```asm
; Source    M   X   Instruction       Interpretation
07:C717   8   8   REP #$20
07:C719  16   8   LDA $05
07:C71B  16   8   SEC
07:C71C  16   8   SBC $09DD         ; Compute body X minus player X with 16-bit wrap.
07:C71F  16   8   LSR A             ; Shift the sign into bit 14.
07:C720  16   8   SEP #$20
07:C722   8   8   XBA               ; Exchange accumulator halves after narrowing A.
07:C723   8   8   EOR $11
07:C725   8   8   AND #$40          ; A zero result permits countdown. Equal X permits a left-facing gun only.
07:C727   8   8   RTS
```

### 07:C4E2

Distinguish the separate timed mode from linked routine $0A.

```asm
; Source    M   X   Instruction       Interpretation
07:C4E2   8   8   LDA $33
07:C4E4   8   8   BMI $07:C4EA      ; Negative +$33 takes the shared handoff immediately.
07:C4E6   8   8   DEC $30
07:C4E8   8   8   BNE $07:C4FA      ; A nonzero timer permits ordinary processing.
07:C4EA   8   8   JSL $02DB3F       ; Call the shared state helper on expiry.
07:C4EE   8   8   RTS
```

### 07:C4EF

Reenter routine 2 on the same dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:C4EF   8   8   LDA #$02
07:C4F1   8   8   STA $01           ; Restore the ordinary routine before the attack path.
07:C4F3   8   8   BRA $07:C4FA
```

### 07:C556

Branch around defeat effects on a silent exit.

```asm
; Source    M   X   Instruction       Interpretation
07:C556   8   8   LDA $02
07:C558   8   8   BNE $07:C599      ; Nonzero action goes straight to release.
07:C55A   8   8   LDA #$02
07:C55C   8   8   STA $0000
07:C55F   8   8   LDA #$2B
07:C561   8   8   STA $0001
07:C564   8   8   LDA #$00
07:C566   8   8   JSL $02D96D       ; Start the four fragment requests.
07:C56A   8   8   LDA #$01
07:C56C   8   8   JSL $02D96D
07:C570   8   8   LDA #$02
07:C572   8   8   JSL $02D96D
07:C576   8   8   LDA #$03
07:C578   8   8   JSL $02D96D       ; Issue the last fragment before the explosion.
07:C57C   8   8   JSL $04D6E0       ; Request the explosion.
07:C580   8   8   LDX $1F2F         ; The drop selector is a live global weapon column.
07:C583   8   8   LDA $BC26,X       ; Read the corresponding classification byte.
07:C586   8   8   BEQ $07:C593      ; Zero selects row zero.
07:C588   8   8   DEC A
07:C589   8   8   BEQ $07:C58F      ; One selects row seven.
07:C58B   8   8   LDA #$08
07:C58D   8   8   BRA $07:C595      ; Other values use row eight.
```

### 07:C58F

Select the special health row.

```asm
; Source    M   X   Instruction       Interpretation
07:C58F   8   8   LDA #$07
07:C591   8   8   BRA $07:C595      ; Join the common drop request with row seven.
```

### 07:C593

Finish the drop or release directly.

```asm
; Source    M   X   Instruction       Interpretation
07:C593   8   8   LDA #$00
07:C595   8   8   JSL $04D5E5       ; Submit the chosen item row.
07:C599   8   8   JSL $02D917       ; Release the actor on either exit.
07:C59D   8   8   RTS
```

### 04:CB74

Scan eligible weapon slots against the selected receiver.

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50          ; REP clears overflow and widens indexes only.
04:CB76   8  16   LDA $27
04:CB78   8  16   AND #$7F
04:CB7A   8  16   STA $27           ; Remove the previous HP high flag.
04:CB7C   8  16   BEQ $04:CBBF      ; Zero HP exits the scan.
04:CB7E   8  16   LDA $30
04:CB80   8  16   BNE $04:CBBF      ; A nonzero reaction timer blocks it.
04:CB82   8  16   LDA $0E
04:CB84   8  16   BEQ $04:CBBF      ; Skip an unsubmitted receiver.
04:CB86   8  16   LDX #$10D8        ; Begin at slot $10D8.
04:CB89   8  16   SEP #$20
04:CB8B   8  16   LDA $0000,X
04:CB8E   8  16   BEQ $04:CBB3      ; Skip inactive slots.
04:CB90   8  16   LDA $0030,X
04:CB93   8  16   BNE $04:CBB3      ; Skip shots with a nonzero timer.
04:CB95   8  16   LDA $000A,X
04:CB98   8  16   CMP #$12
04:CB9A   8  16   BNE $04:CBA2      ; Column $08 reaches the ordinary comparison path.
04:CB9C   8  16   LDA $2F
04:CB9E   8  16   BNE $04:CBB3
04:CBA0   8  16   BRA $04:CBAA      ; The special $12 path rejoins the contact test.
```

### 04:CBA2

Resolve an overlapping shot.

```asm
; Source    M   X   Instruction       Interpretation
04:CBA2   8  16   CMP #$0C
04:CBA4   8  16   BEQ $04:CBBF      ; Column $0C terminates this pass.
04:CBA6   8  16   CMP #$15
04:CBA8   8  16   BEQ $04:CBBF      ; Column $15 also terminates it.
04:CBAA   8  16   JSL $04CC5C       ; Test the current weapon against the gun's active box.
04:CBAE   8  16   BCC $04:CBB3      ; A miss advances the slot pointer.
04:CBB0   8  16   JMP $CEDC         ; Enter response resolution with wide X.
```

### 04:CBB3

Advance in 64-byte records or report no hit.

```asm
; Source    M   X   Instruction       Interpretation
04:CBB3   8  16   REP #$21
04:CBB5  16  16   TXA
04:CBB6  16  16   ADC #$0040        ; Add the slot stride.
04:CBB9  16  16   TAX
04:CBBA  16  16   CMP #$1318
04:CBBD  16  16   BCC $04:CB89      ; Stop before $1318. This gives nine candidate slots.
04:CBBF  16  16   SEP #$30          ; Return both widths to byte mode.
04:CBC1   8   8   LDA #$00          ; Return zero on exhaustion.
04:CBC3   8   8   RTL
```

### 04:CEDC

Dispatch the column-$08 response using a relative receiver row.

```asm
; Source    M   X   Instruction       Interpretation
04:CEDC   8  16   STZ $33           ; Clear the low byte of the previous receiver link.
04:CEDE   8  16   REP #$20
04:CEE0  16  16   STX $1F30         ; Preserve the full attacker address.
04:CEE3  16  16   LDA $000A,X
04:CEE6  16  16   AND #$00FF
04:CEE9  16  16   STA $0000         ; Keep the attack ID as a zero-extended column.
04:CEEC  16  16   LDA $28
04:CEEE  16  16   AND #$00FF
04:CEF1  16  16   ASL A
04:CEF2  16  16   TAY
04:CEF3  16  16   LDA $E4A5,Y       ; Receiver 4 selects the word at $06:E4AD. It is $0104 relative to $E4A5.
04:CEF6  16  16   CLC
04:CEF7  16  16   ADC $0000         ; Add the column. Eight reaches $06:E5B1.
04:CEFA  16  16   TAY
04:CEFB  16  16   SEP #$20
04:CEFD   8  16   STZ $0005
04:CF00   8  16   LDA $0000
04:CF03   8  16   STA $1F2F         ; Publish the current column globally.
04:CF06   8  16   LDA #$01
04:CF08   8  16   STA $0004         ; Default the result to one.
04:CF0B   8  16   LDA #$00
04:CF0D   8  16   XBA               ; Ensure a zero hidden byte before the response can enter wide X.
04:CF0E   8  16   LDA $E4A5,Y       ; Load $84 for this combination.
04:CF11   8  16   BPL $04:CF22      ; Negative responses bypass numeric HP subtraction.
04:CF13   8  16   STX $0000         ; Save the attacker address for the response.
04:CF16   8  16   AND #$7F          ; Keep byte offset 4, without doubling.
04:CF18   8  16   TAX
04:CF19   8  16   JSR ($CFE4,X)     ; Call through $04:CFE8.
04:CF1C   8  16   LDX $0000         ; Restore attacker X.
04:CF1F   8  16   JMP $CFA3         ; Continue through the common result path.
```

### 04:D00E

Link the gun and bomb in both directions.

```asm
; Source    M   X   Instruction       Interpretation
04:D00E   8  16   TXY               ; Preserve the response-table displacement in Y.
04:D00F   8  16   LDX $0000         ; Recover the weapon slot in X.
04:D012   8  16   LDA #$06
04:D014   8  16   STA $0001,X       ; Set weapon routine 6.
04:D017   8  16   LDA #$FF
04:D019   8  16   STA $0002,X       ; Set the nonzero attachment marker.
04:D01C   8  16   TYA
04:D01D   8  16   STA $0003,X       ; Store displacement 4 for the stationary carrier.
04:D020   8  16   LDA #$0A
04:D022   8  16   STA $01           ; Put the receiver in routine $0A.
04:D024   8  16   REP #$20
04:D026  16  16   STA $33           ; This temporary word is immediately replaced.
04:D028  16  16   STX $33           ; Save the full weapon address at gun +$33.
04:D02A  16  16   TDC
04:D02B  16  16   STA $0038,X       ; Store the receiver direct page at weapon +$38.
04:D02E  16  16   SEP #$20
04:D030   8  16   STZ $0004         ; Clear the reported result without undoing either link.
04:D033   8  16   RTS
```

### 04:CFA3

Select the impact direction before returning a special response.

```asm
; Source    M   X   Instruction       Interpretation
04:CFA3   8  16   LDA #$00
04:CFA5   8  16   STA $1F2D         ; Default the direction byte to zero.
04:CFA8   8  16   LDY $001A,X
04:CFAB   8  16   BEQ $04:CFB6      ; A zero horizontal word uses position instead.
04:CFAD   8  16   BPL $04:CFBF      ; A positive velocity retains zero.
04:CFAF   8  16   LDA #$40
04:CFB1   8  16   STA $1F2D         ; Record the opposite direction.
04:CFB4   8  16   BRA $04:CFBF
```

### 04:CFB6

Compare integer coordinates when horizontal speed is zero.

```asm
; Source    M   X   Instruction       Interpretation
04:CFB6   8  16   LDY $0005,X
04:CFB9   8  16   CPY $05
04:CFBB   8  16   BCC $04:CFBF      ; An attacker to the left keeps the zero direction.
04:CFBD   8  16   BRA $04:CFAF      ; Otherwise write $40.
```

### 04:CFBF

Return the saved result to the gun independently of the link.

```asm
; Source    M   X   Instruction       Interpretation
04:CFBF   8  16   LDA $0004
04:CFC2   8  16   PHA               ; Save the result byte before computing the contact point.
04:CFC3   8  16   LDA $0005
04:CFC6   8  16   PHA
04:CFC7   8  16   PHX
04:CFC8   8  16   JSL $04D781       ; Compute contact data while preserving slot X on the stack.
04:CFCC   8  16   PLX
04:CFCD   8  16   REP #$20
04:CFCF  16  16   LDA $0000
04:CFD2  16  16   STA $0033,X       ; Write the computed word to weapon +$33, separate from the gun's own +$33.
04:CFD5  16  16   LDA $0002
04:CFD8  16  16   STA $0035,X       ; Store the adjacent weapon word.
04:CFDB  16  16   SEP #$30          ; Restore byte widths.
04:CFDD   8   8   PLA
04:CFDE   8   8   BEQ $04:CFE2      ; Skip the overflow flag for a zero side-status byte.
04:CFE0   8   8   SEP #$40
04:CFE2   8   8   PLA               ; Pull the original result, which is zero for the link. The caller tests this immediately.
04:CFE3   8   8   RTL
```

### 02:DDF6

Select the gun's version of routine $0A.

```asm
; Source    M   X   Instruction       Interpretation
02:DDF6   8   8   LDA #$00
02:DDF8   8   8   STA $7FCFE0       ; Clear the global flag to retain submission and retirement checks.
02:DDFC   8   8   BRA $02:DE04      ; Skip the alternate entry's nonzero flag.
```

### 02:DE04

Choose the special-mode path using player state.

```asm
; Source    M   X   Instruction       Interpretation
02:DE04   8   8   JSR $DEA7         ; Invoke the common attribute helper.
02:DE07   8   8   LDA $0A0B
02:DE0A   8   8   CMP #$10
02:DE0C   8   8   BEQ $02:DE3B      ; Value $10 follows the drill branch.
02:DE0E   8   8   CMP #$04
02:DE10   8   8   BEQ $02:DE63      ; Value 4 selects the linked-weapon branch at $02:DE63.
02:DE12   8   8   BIT $27
02:DE14   8   8   BVS $02:DE1C      ; The other paths depend on HP bit 6 and a timer.
02:DE16   8   8   DEC $30
02:DE18   8   8   BMI $02:DE2F
02:DE1A   8   8   BRA $02:DE88
```

### 02:DE2F

Recover without a live low link byte.

```asm
; Source    M   X   Instruction       Interpretation
02:DE2F   8   8   LDA #$40
02:DE31   8   8   TRB $27           ; Clear HP bit 6.
02:DE33   8   8   STZ $30           ; Clear the response timer.
02:DE35   8   8   LDA #$02
02:DE37   8   8   STA $01           ; Resume ordinary routine 2 during the next dispatch.
02:DE39   8   8   BRA $02:DE88
```

### 02:DE63

Test the linked weapon slot before following it.

```asm
; Source    M   X   Instruction       Interpretation
02:DE63   8   8   LDA $33
02:DE65   8   8   BEQ $02:DE2F      ; A zero low pointer byte selects recovery.
02:DE67   8   8   REP #$30
02:DE69  16  16   LDX $33           ; Load the full pointer after widening both registers.
02:DE6B  16  16   LDA $0000,X
02:DE6E  16  16   AND #$0040
02:DE71  16  16   BNE $02:DE7E      ; Weapon bit 6 reaches the coordinate copy with 16-bit A.
02:DE73  16  16   SEP #$20          ; The alternate path narrows A to a byte.
02:DE75   8  16   LDA #$00
02:DE77   8  16   EOR $000E,X
02:DE7A   8  16   STA $02           ; Store the weapon's +$0E byte in the gun's action.
02:DE7C   8  16   BEQ $02:DE9C      ; Zero goes to routine 4. A nonzero byte falls through with narrow A.
```

### 02:DE7E

Follow an active carrier's integer position.

```asm
; Source    M   X   Instruction       Interpretation
02:DE7E  16  16   LDA $0005,X       ; Shown for the bit-6 path. The narrow alternate fall-through has the same instruction lengths but copies only low bytes.
02:DE81  16  16   STA $05           ; Replace the gun's integer X on the wide path.
02:DE83  16  16   LDA $0008,X
02:DE86  16  16   STA $08           ; Replace integer Y without touching fractions.
```

### 02:DE88

Apply visibility and retire when needed.

```asm
; Source    M   X   Instruction       Interpretation
02:DE88  16  16   SEP #$30          ; All incoming widths normalize here.
02:DE8A   8   8   LDA $7FCFE0
02:DE8E   8   8   BNE $02:DEA0      ; The gun's entry has cleared the bypass flag.
02:DE90   8   8   JSL $02D636       ; Refresh submission.
02:DE94   8   8   JSL $02D58A       ; Check the margin even though the ordinary attack path was skipped.
02:DE98   8   8   BCC $02:DEA0      ; Carry clear returns without changing the mode.
02:DE9A   8   8   INC $01
02:DE9C   8   8   LDA #$04
02:DE9E   8   8   STA $01           ; Set routine 4 without reinitializing +$02 here.
02:DEA0   8   8   SEP #$10          ; Restore byte indexes.
02:DEA2   8   8   RTL
```

### 00:DBFF

Dispatch the active player attack by column.

```asm
; Source    M   X   Instruction       Interpretation
00:DBFF   8   8   LDA $0A           ; Read its current +$0A byte.
00:DC01   8   8   ASL A
00:DC02   8   8   TAX
00:DC03   8   8   JMP ($F7A8,X)     ; The same index table selects the initial bomb and the subsequent carrier.
```

### 00:F81C

Enter the ordinary bomb.

```asm
; Source    M   X   Instruction       Interpretation
00:F81C   8   8   JSL $0196EA       ; Call the handler for attack $08.
00:F820   8   8   RTS
```

### 00:F88A

Enter the carrier after the link handoff.

```asm
; Source    M   X   Instruction       Interpretation
00:F88A   8   8   JSL $0197AB       ; Call the handler for attack $1E.
00:F88E   8   8   RTS
```

### 01:96EA

Follow the ordinary bomb's routine selector.

```asm
; Source    M   X   Instruction       Interpretation
01:96EA   8   8   LDX $01
01:96EC   8   8   JMP ($96EF,X)     ; Offset 6 selects the link conversion.
```

### 01:9761

Change the linked shot to a carrier.

```asm
; Source    M   X   Instruction       Interpretation
01:9761   8   8   LDA $02
01:9763   8   8   BEQ $01:9791      ; Zero misses the conversion. The link supplied $FF.
01:9765   8   8   LDA #$1E
01:9767   8   8   STA $0A           ; Switch the attack ID to $1E.
01:9769   8   8   LDA #$40
01:976B   8   8   TSB $00           ; Set bit 6 for the receiver's word-copy path.
01:976D   8   8   STZ $01           ; Reset the routine and phase while keeping +$03.
01:976F   8   8   STZ $02
01:9771   8   8   LDA #$02
01:9773   8   8   STA $12
01:9775   8   8   LDA #$01
01:9777   8   8   JSL $04B967       ; Start the wrapping sequence.
01:977B   8   8   LDA #$3B
01:977D   8   8   JSL $01802B
01:9781   8   8   REP #$30
01:9783  16  16   LDX $38           ; Read the gun address written by the link.
01:9785  16  16   LDA $0005,X
01:9788  16  16   STA $05           ; Copy the integer gun X into the carrier.
01:978A  16  16   LDA $0008,X
01:978D  16  16   STA $08           ; Copy integer Y.
01:978F  16  16   BRA $01:979C      ; Continue through the visibility gate.
```

### 01:979C

Check carrier submission after conversion or updates.

```asm
; Source    M   X   Instruction       Interpretation
01:979C  16  16   SEP #$30          ; Normalize widths for all entries.
01:979E   8   8   LDA $0E
01:97A0   8   8   BNE $01:97A7      ; Nonzero submission reaches the shared update.
01:97A2   8   8   LDA #$0A
01:97A4   8   8   STA $01           ; Otherwise enter the cleanup routine.
01:97A6   8   8   RTL
```

### 01:97A7

Continue a submitted carrier.

```asm
; Source    M   X   Instruction       Interpretation
01:97A7   8   8   JML $02D636       ; Tail-transfer to refresh visibility.
```

### 01:97AB

Dispatch the new attack ID.

```asm
; Source    M   X   Instruction       Interpretation
01:97AB   8   8   LDX $01
01:97AD   8   8   JMP ($97B0,X)     ; Routine zero enters the auxiliary allocation. Routine two skips it.
```

### 01:97BC

Attempt to initialize the carrier timer and an auxiliary slot.

```asm
; Source    M   X   Instruction       Interpretation
01:97BC   8   8   INC $01
01:97BE   8   8   INC $01           ; Advance the routine to 2 before checking space.
01:97C0   8   8   REP #$10
01:97C2   8  16   JSL $02D873       ; Search the auxiliary pool with wide X.
01:97C6   8  16   BNE $01:97E8      ; Failure skips all writes through the parent link, including the countdown seed.
01:97C8   8  16   INC $0000,X       ; Activate the chosen slot.
01:97CB   8  16   LDA #$03
01:97CD   8  16   STA $000A,X       ; Store auxiliary ID 3.
01:97D0   8  16   LDA $03
01:97D2   8  16   STA $000B,X       ; Copy response displacement 4 to the child subtype.
01:97D5   8  16   LDA $03
01:97D7   8  16   DEC A
01:97D8   8  16   DEC A
01:97D9   8  16   LSR A             ; Compute (4 minus 2) divided by 2, giving index 1.
01:97DA   8  16   TAY
01:97DB   8  16   LDA $B939,Y       ; Read $F0 at $06:B93A.
01:97DE   8  16   STA $37           ; Seed the carrier's own timer, separate from gun +$37.
01:97E0   8  16   STZ $3E
01:97E2   8  16   REP #$20
01:97E4  16  16   TDC
01:97E5  16  16   STA $000C,X       ; Store the carrier direct page in the auxiliary slot.
01:97E8  16  16   SEP #$30          ; Both allocation outcomes restore byte widths.
01:97EA   8   8   LDX $02
01:97EC   8   8   JMP ($97EF,X)     ; Dispatch by even phase. The first phase is zero.
```

### 02:D873

Bound the allocation that controls the timer seed.

```asm
; Source    M   X   Instruction       Interpretation
02:D873   8  16   REP #$30
02:D875  16  16   LDX #$0B48        ; Begin at $0B48.
02:D878  16  16   LDA $0000,X
02:D87B  16  16   BEQ $02:D8C1      ; A zero first word reports success.
02:D87D  16  16   TXA
02:D87E  16  16   CLC
02:D87F  16  16   ADC #$0020        ; Advance by $20 bytes.
02:D882  16  16   TAX
02:D883  16  16   CPX #$0CC8
02:D886  16  16   BCC $02:D878      ; Scan twelve slots, stopping before $0CC8.
02:D888  16  16   SEP #$20
02:D88A   8  16   LDA #$01          ; Return nonzero on exhaustion.
02:D88C   8  16   RTL
```

### 02:D8C1

Return an available auxiliary slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z and byte A while leaving X wide.
02:D8C3   8  16   RTL
```

### 01:97F7

Activate the stationary phase at the wrapping marker.

```asm
; Source    M   X   Instruction       Interpretation
01:97F7   8   8   JSL $04B94A       ; Advance the script before checking bit 7.
01:97FB   8   8   LDA $0F
01:97FD   8   8   BPL $01:9827      ; Delay the transition until the marker.
01:97FF   8   8   STZ $30
01:9801   8   8   LDA $03
01:9803   8   8   STA $02           ; Move response displacement 4 to the phase byte.
01:9805   8   8   STZ $03           ; Clear +$03 for the anchor's first update.
01:9807   8   8   STZ $1F
01:9809   8   8   STZ $1E
01:980B   8   8   STZ $1C
01:980D   8   8   STZ $1D
01:980F   8   8   LDA $02
01:9811   8   8   CMP #$06
01:9813   8   8   BEQ $01:9819      ; Only phase 6 retains horizontal velocity.
01:9815   8   8   STZ $1A           ; Clear both horizontal velocity bytes on the anchor path.
01:9817   8   8   STZ $1B
01:9819   8   8   LDA #$02
01:981B   8   8   JSL $04B967       ; Begin carrier animation 2.
01:981F   8   8   LDA #$2F
01:9821   8   8   STA $20
01:9823   8   8   LDA #$B9
01:9825   8   8   STA $21           ; Finish the contact pointer $B92F.
01:9827   8   8   JMP $979C         ; Rejoin the visibility check.
```

### 01:98C2

Handle the first stationary dispatch separately.

```asm
; Source    M   X   Instruction       Interpretation
01:98C2   8   8   REP #$10
01:98C4   8  16   LDA $03
01:98C6   8  16   BNE $01:98D9      ; Only a previously set +$03 starts decrementing the timer.
01:98C8   8  16   INC $03           ; Mark the first anchor update without touching +$37.
01:98CA   8  16   LDA #$2F
01:98CC   8  16   STA $20
01:98CE   8  16   LDA #$B9
01:98D0   8  16   STA $21
01:98D2   8  16   JSL $04B94A       ; Advance animation and return to submission.
01:98D6   8  16   JMP $979C
```

### 01:98D9

Count the stationary interval.

```asm
; Source    M   X   Instruction       Interpretation
01:98D9   8  16   DEC $37           ; Decrement the timer before testing it.
01:98DB   8  16   BEQ $01:98E4      ; The 240th decrement expires a successfully seeded countdown.
01:98DD   8  16   JSL $04B94A       ; Nonzero time advances animation.
01:98E1   8  16   JMP $979C         ; Return to the shared visibility check.
```

### 01:98E4

Begin timeout cleanup.

```asm
; Source    M   X   Instruction       Interpretation
01:98E4   8  16   JMP $99EF         ; Transfer to common retirement.
```

### 01:99EF

Prepare the carrier's cleanup routine.

```asm
; Source    M   X   Instruction       Interpretation
01:99EF   8  16   SEP #$20
01:99F1   8  16   LDA #$0A
01:99F3   8  16   STA $01           ; Select routine $0A.
01:99F5   8  16   INC $30           ; Increment the hit gate and clear the cleanup phase.
01:99F7   8  16   STZ $02
01:99F9   8  16   RTL
```

### 02:DE61

Separate the adjacent branch operand from the carrier entry.

```asm
; Source    M   X   Instruction       Interpretation
02:DE61   8   8   BRA $02:DE88      ; The branch to $DE88 occupies $DE61 and $DE62. The player-state branch targets $DE63.
```

## Sources

- `docs/enemies/native/review/X3-HeadGunner.md`
- `docs/parity/x3-parasitic-bomb/README.md`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HeadGunner.cs`
- `XSharp/Engine/Entities/Weapons/X3ParasiticBombWeapon.cs`
- `XSharp.Tests/X3HeadGunnerReviewTests.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/05.xlevel`

## Open questions

- HeadGunner.GetWeaponDamage maps $84 to zero and the receiver regression checks that result. This does not establish the native reciprocal writes, the second scan after an upper link, or ordering with another weapon. TryAttach in X3ParasiticBombWeapon records references separately. Simultaneous contacts need a trace.
- The native first anchor dispatch increments +$03 without decrementing +$37. With a successful allocation, uninterrupted anchor dispatches reach the timeout branch on call 241, counting that setup call. Managed Mode.Carry checks ticks >= 240 and has no equivalent auxiliary allocation gate in this method. Start phases and removal order must be aligned before inferring any visible frame difference.
- A failed auxiliary allocation skips the $F0 seed. The prior contents of +$37 on this path are unresolved. The captured gun's fallback when carrier bit 6 is clear can copy only coordinate low bytes. Whether that fallback occurs for a normal linked bomb is unverified.
- The ordinary gun may enter the reinforced mortar action, but the Customer-specific route and ballistic calculations are outside this review. Placement counts do not establish active spawns, runtime timing or scene parity.
- The cited bomb notes label the follow path $02:DE62. The actual branch target is $02:DE63, after a two-byte BRA at $02:DE61. The wide copy starts at $02:DE7E. The shared $1F2F drop input can change before defeat, whereas HeadGunner.OnDamaged snapshots a row. The simultaneous-kill outcome remains untested.
