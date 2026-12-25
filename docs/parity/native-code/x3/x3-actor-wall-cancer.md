# X3 — Wall Cancer firing gates, linked hits and orb collisions

X3 USA, SHA1 B226F7EC59283B05C1E276E2F433893F45027CAC. The 14 default level packages contain 19 type-3 ID $0E placements. Decimal stages 3, 6, 7, 9 and 12 contribute 1, 4, 5, 5 and 4 records respectively. Eight have subtype zero and eleven have subtype one. The ordinary projectile pass precedes the owner pass. Newly emitted orbs therefore initialize on a later scan. Owner +$35 packs travel direction, pattern and attack stage. The shot uses its own timer to choose ordinary or powered launch. A powered first impact spends one of four contacts and rejoins ordinary movement with the higher damage retained. Separately, response $84 links the body to weapon $08 and redirects it to a width-sensitive position copy. Bank $80 denotes the high LoROM mirror of bank zero for the dispatchers. The absolute data tables use DBR $06.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body in D | +$01 | 1 | Even routine selector. Zero initializes, two acts, four retires and $0A delegates to the linked receiver. | `07:ACC1`, `07:ACFB`, `07:AD5B`, `07:AD62`, `04:D022` |
| Body in D | +$02 | 1 | Action offsets zero, two, four and six select crawl, horizontal, vertical and charged behavior. During retirement zero requests effects. | `07:AD43`, `07:AD45`, `07:AD5D`, `07:AD64`, `07:AD71` |
| Body in D | +$0B | 1 | Any nonzero placement variant flips the initial horizontal bit. | `07:ACDB`, `07:ACDD`, `07:ACE1` |
| Body in D | +$10 | 1 | Saved copy of the orientation byte, restored on entry to active processing. | `07:ACE7`, `07:AD33`, `07:AD35` |
| Body in D | +$20 | 2 | Bank-$06 box pointer $BD5B. Signed center offsets are -7 and zero, with horizontal and vertical radii of 16 pixels. | `07:AD03`, `07:AD06` |
| Body in D | +$27 | 1 | Low seven bits hold HP. The initial value is 12. An admitted response $84 does not go through ordinary subtraction. | `02:E187`, `04:CB7A`, `04:CF11`, `04:CF1F` |
| Body in D | +$28 | 1 | Response row five from descriptor $06:E2CF. The relative directory offset $012A gives $06:E5CF, whose column eight is $84. | `02:E18C`, `04:CEEC`, `04:CEF3`, `04:CF0E` |
| Body in D | +$33 | 2 | Pointer to the linked weapon. The word occupies the byte otherwise used for the attack countdown at +$34. | `04:D026`, `04:D028`, `07:ACE9` |
| Weapon in X | +$38 | 2 | Body address copied from D on the response-$84 path. Distinct from projectile +$3E. | `04:D02A`, `04:D02B` |
| Weapon in X | +$03 | 1 | Stores the masked special response, four, after the dispatch index has been copied to Y. | `04:CF16`, `04:D00E`, `04:D01D` |
| Player in low WRAM | $0A0B | 1 | Selector four reaches the pointer follow. The shared service checks this byte again, separately from the receiver lookup. | `02:DE07`, `02:DE10` |
| Linked weapon in X | +$00 | 1 | Status bit 6 selects full coordinate words. When clear, a nonzero draw byte permits only the low integer bytes to be copied. | `02:DE6B`, `02:DE6E`, `02:DE71`, `02:DE73`, `02:DE77` |
| Body in D | +$05 | 2 | Integer X in pixels. The incoming M width at the shared copy decides if both bytes or only the low byte are replaced. | `02:DE7E`, `02:DE81` |
| Body in D | +$08 | 2 | Integer Y follows with the same conditional width as X. | `02:DE83`, `02:DE86` |
| Body in D | +$34 | 1 | Attack countdown in admitted body updates. One starts the ordinary delay, 48 is reused across phases and 90 is the committed charge interval. | `07:ADB0`, `07:AE80`, `07:AE8E`, `07:AE9E` |
| Body in D | +$35 | 1 | Packed direction and attack stage. Bit 0 means travel down, bit 1 requests a horizontal ordinary attack, bits 2 to 7 store the owner's stage read by waiting projectiles. | `07:ACF7`, `07:ADBE`, `07:AE96`, `07:AE9A`, `07:AEAB`, `07:AEFE`, `07:AF17` |
| Body in D | +$36 | 1 | Bit 0 latches a movement until one tick remains. Zero-displacement poses skip the movement path. | `07:AEB2`, `07:AEBD`, `07:AEE5` |
| Body in D | +$37 | 1 | Ordinary attack cadence. Charge selection bypasses this decrement, including when the ensuing charge aborts. | `07:ACEF`, `07:ADAA`, `07:ADB4` |
| Body in D | +$38 | 1 | Six supported straight steps before forced reversal. Forward obstruction and missing support bypass the decrement. | `07:ACF3`, `07:B000`, `07:AF1B` |
| Player record $09D8 | +$57 | 1 | Raw charge counter at $0A2F. Zero during either of the first two charge stages requests recovery before the countdown can tick. | `07:AD95`, `07:AE4F`, `07:AE52` |
| Muzzle table in bank $06 | $BD65 | 16 | Four little-endian word pairs in pixels. Input Y is zero or four. The mirror bit adds eight, yielding X offsets -23 or +23 and Y offsets -8 or +9. | `07:AF4D`, `07:AF56`, `07:AF5A`, `07:AF61`, `07:AF6A` |
| Projectile in X | +$3E | 2 | Body address from TDC, shared by both spawn methods. | `07:AF70`, `07:AF71`, `07:AFB3`, `07:AFB4` |
| Orb in D | +$01 | 1 | Main offsets zero, two and four select initialization, the active update and release respectively. | `13:D2AE`, `13:D2CF`, `13:D374`, `13:D4EA` |
| Orb in D | +$02 | 1 | Action offsets zero, two, four and six correspond to ordinary horizontal, charged, wall-following and fading behavior. | `13:D2F3`, `13:D30A`, `13:D319`, `13:D364`, `13:D4BE` |
| Orb in D | +$03 | 1 | A zero nested state requires an extant parent. A nonzero state bypasses the owner checks, including the one-update armed delay. | `13:D33E`, `13:D340`, `13:D3A7`, `13:D42C`, `13:D4AE` |
| Orb in D | +$26 | 1 | Damage starts at four, reaches eight on charged launch and survives the switch to ordinary movement. | `13:D2F8`, `13:D44D`, `13:D485` |
| Orb in D | +$2B | 1 | Collision result. Mask $7F admits a hit. Mask $0C has priority only on the ordinary movement path. | `13:D3D3`, `13:D3D9`, `13:D477`, `13:D47B` |
| Orb in D | +$35 | 1 | Pair index zero or one. Chooses the deflection's vertical sign and the direction of wall travel. | `07:AF4D`, `07:AFA4`, `13:D4F7`, `13:D4FE`, `13:D547` |
| Orb in D | +$37 | 1 | Independent charge countdown or fade countdown. Both initialize to 48. Release tests the old value before any decrement. | `13:D2FC`, `13:D424`, `13:D458`, `13:D4C2`, `13:D4E5` |
| Orb in D | +$38 | 1 | Direction index cached across the two calls on a powered collision. | `13:D507`, `13:D52D` |
| Orb in D | +$39 | 1 | Shared contact budget starting at four. The powered first collision leaves three ordinary contacts. | `13:D2EB`, `13:D300`, `13:D3E9`, `13:D400`, `13:D483` |
| Bank $06 | $D1C7 | 4 | Direction byte indices $1A, $16, $06 and $0A address four-byte velocity pairs at $E18E. Raw X is -457 for the first two, +457 for the others. Native Y is +228 for pair zero and -228 for pair one. | `13:D4F9`, `13:D504`, `13:D50E`, `13:D51C` |
| Body in D | +$0C | 2 | Optional WRAM offset. Release temporarily selects bank $7E and clears one byte there. | `02:D91B`, `02:D91D`, `02:D924` |
| Body in D | +$0E | 1 | Draw result refreshed before animation and contact. A zero result queues effect-free retirement. | `07:AD37`, `07:AD3B`, `07:AD3D`, `07:AD5D` |
| Projectile record | +$00 | 2 | Status and main routine form the availability word. Eight records of $40 bytes occupy $1318 through $1517. A retirement mark alone does not make either byte reusable. | `02:D8E3`, `02:D8EE`, `13:D374`, `02:D935` |
| Global low WRAM | $1F26 | 1 | Projectile pool selector. Zero runs the ordinary $1318 scan before the body selector is sampled. | `80:D9B1`, `80:D9B4`, `80:D9BB` |
| Global low WRAM | $1F27 | 1 | Body pool selector. Zero visits up to fifteen $40-byte records from $0D18 through $1098. | `80:D9CB`, `80:D9CE`, `80:D9D5`, `80:DCC2`, `80:DCD7`, `80:DCDA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA4B` | `4D FB` | `80` | `80:FB4D` | `80:DD24` | ID $0E, word at $FA2F plus twice the ID. |
| `80:FB4E` | `C1 AC 07` | encoded | `07:ACC1` | `80:FB4D` | Body veneer long-call operand. |
| `07:ACC7` | `D3 AC` | `07` | `07:ACD3` | `07:ACC3` | Routine zero selects initialization. |
| `07:ACC9` | `33 AD` | `07` | `07:AD33` | `07:ACC3` | Routine two selects the live body. |
| `07:ACCB` | `6F AD` | `07` | `07:AD6F` | `07:ACC3` | Routine four selects retirement. |
| `07:ACD1` | `2E AD` | `07` | `07:AD2E` | `07:ACC3` | Routine $0A selects the special receiver delegate. |
| `07:ACD4` | `5C E1 02` | encoded | `02:E15C` | `07:ACD3` | Shared descriptor installer. |
| `07:AD4D` | `74 CB 04` | encoded | `04:CB74` | `07:AD4C` | Scan weapons after the action. |
| `04:CBB1` | `DC CE` | `04` | `04:CEDC` | `04:CBB0` | Bank-local jump for a successful overlap. |
| `04:CFE8` | `0E D0` | `04` | `04:D00E` | `04:CF19` | Masked response $04 picks the third special-handler word. |
| `07:AD2F` | `F6 DD 02` | encoded | `02:DDF6` | `07:AD2E` | Linked-state service for this body. |
| `02:DE05` | `A7 DE` | `02` | `02:DEA7` | `02:DE04` | Refresh attributes using the current record's pool. |
| `01:96F5` | `61 97` | `01` | `01:9761` | `01:96EC` | Weapon routine six receives a nonzero marker from the linked response. |
| `80:F81D` | `EA 96 01` | encoded | `01:96EA` | `80:F81C` | Initial Parasitic Bomb attack veneer. |
| `07:AD67` | `81 AD` | `07` | `07:AD81` | `07:AD45` | Action zero handles crawling. |
| `07:AD69` | `CD AD` | `07` | `07:ADCD` | `07:AD45` | Action two handles the ordinary side pair. |
| `07:AD6B` | `09 AE` | `07` | `07:AE09` | `07:AD45` | Action four produces wall followers. |
| `07:AD6D` | `47 AE` | `07` | `07:AE47` | `07:AD45` | Action six handles the charged pair. |
| `07:AE75` | `1E AF` | `07` | `07:AF1E` | `07:AE74` | Charged first side port in the same program bank. |
| `07:AE24` | `78 AF` | `07` | `07:AF78` | `07:AE23` | First wall follower in the same program bank. |
| `07:AF24` | `DE D8 02` | encoded | `02:D8DE` | `07:AF23` | Side projectile allocator. |
| `07:AF7D` | `DE D8 02` | encoded | `02:D8DE` | `07:AF7C` | Wall follower allocator. |
| `07:AF62` | `65 BD` | `06` | `06:BD65` | `07:AF61` | Data-bank operand for the X word at each four-byte port. |
| `07:AF6B` | `67 BD` | `06` | `06:BD67` | `07:AF6A` | Data-bank operand for the Y word in each port. |
| `80:F8E4` | `57 F9` | `80` | `80:F957` | `80:DCBD` | Word at $F8D8 plus twice projectile ID six. |
| `80:F958` | `AC D2 13` | encoded | `13:D2AC` | `80:F957` | Projectile entry long-call operand. |
| `13:D2B2` | `BE D2` | `13` | `13:D2BE` | `13:D2AE` | Projectile initialization. |
| `13:D2B4` | `3E D3` | `13` | `13:D33E` | `13:D2AE` | Active projectile pass. |
| `13:D2B6` | `81 D3` | `13` | `13:D381` | `13:D2AE` | Queued projectile release. |
| `13:D2DF` | `E5 D2` | `13` | `13:D2E5` | `13:D2CA` | Subtype zero is the ordinary side port. |
| `13:D2E1` | `F6 D2` | `13` | `13:D2F6` | `13:D2CA` | Subtype two is the charged side port. |
| `13:D2E3` | `0D D3` | `13` | `13:D30D` | `13:D2CA` | Subtype four is the wall follower. |
| `13:D379` | `8A D3` | `13` | `13:D38A` | `13:D364` | Ordinary horizontal action. |
| `13:D37B` | `0B D4` | `13` | `13:D40B` | `13:D364` | Charged horizontal action. |
| `13:D37D` | `8C D4` | `13` | `13:D48C` | `13:D364` | Vertical action. |
| `13:D37F` | `C5 D4` | `13` | `13:D4C5` | `13:D364` | Fade action. |
| `13:D390` | `96 D3` | `13` | `13:D396` | `13:D38C` | Wait for the owner. |
| `13:D392` | `AA D3` | `13` | `13:D3AA` | `13:D38C` | Armed launch. |
| `13:D394` | `CB D3` | `13` | `13:D3CB` | `13:D38C` | Ordinary free flight. |
| `13:D411` | `15 D4` | `13` | `13:D415` | `13:D40D` | Pre-launch check. |
| `13:D413` | `6F D4` | `13` | `13:D46F` | `13:D40D` | Powered free flight. |
| `13:D492` | `96 D4` | `13` | `13:D496` | `13:D48E` | Wait for the vertical release. |
| `13:D494` | `B3 D4` | `13` | `13:D4B3` | `13:D48E` | Detached wall following. |
| `13:D4FA` | `C7 D1` | `06` | `06:D1C7` | `13:D4F9` | Absolute direction-table operand in DBR $06. |
| `13:D50F` | `8E E1` | `06` | `06:E18E` | `13:D50E` | First signed word in the four-byte direction record. |
| `13:D51D` | `90 E1` | `06` | `06:E190` | `13:D51C` | Second signed word in the direction record. |
| `80:D9BC` | `59 DC` | `80` | `80:DC59` | `80:D9BB` | Normal projectile scan. |
| `80:D9D6` | `C0 DC` | `80` | `80:DCC0` | `80:D9D5` | Normal body scan. |
| `07:AD7D` | `17 D9 02` | encoded | `02:D917` | `07:AD7C` | Body and event release. |
| `13:D386` | `33 D9 02` | encoded | `02:D933` | `13:D385` | Projectile release. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DCC0

Select regular enemy records.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC0   8   8   REP #$20
80:DCC2  16   8   LDA #$0D18        ; Start with direct page $0D18.
80:DCC5  16   8   TCD
80:DCC6  16   8   SEP #$30          ; Reassert byte data and indexes on each slot.
80:DCC8   8   8   LDA $00
80:DCCA   8   8   BEQ $80:DCCF      ; Skip a vacant record.
80:DCCC   8   8   JSR $DD10         ; Dispatch an occupied body.
80:DCCF   8   8   LDA $1F27
80:DCD2   8   8   BNE $80:DCFD      ; A nonzero pool flag diverts to the alternate scan.
80:DCD4   8   8   REP #$21
80:DCD6  16   8   TDC
80:DCD7  16   8   ADC #$0040        ; Add the $40-byte stride.
80:DCDA  16   8   CMP #$10D8
80:DCDD  16   8   BCC $80:DCC5      ; Keep bases below $10D8, giving fifteen slots.
80:DCDF  16   8   SEP #$30
80:DCE1   8   8   RTS
```

### 80:DD10

Prepare an enemy record and choose its bank-$80 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save prior integer X.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save prior integer Y.
80:DD1A  16   8   SEP #$20
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear bit 7 of the draw byte before the controller.
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A             ; Double the ID for the word directory.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; ID $0E selects $80:FA4B.
```

### 80:FB4D

Body veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:FB4D   8   8   JSL $07ACC1       ; Enter the Wall Cancer controller with its record in D.
80:FB51   8   8   RTS
```

### 07:ACC1

Dispatch the body's even routine byte.

```asm
; Source    M   X   Instruction       Interpretation
07:ACC1   8   8   LDX $01           ; Load +$01 as a byte offset.
07:ACC3   8   8   JSR ($ACC7,X)     ; Six words cover offsets zero through $0A.
07:ACC6   8   8   RTL               ; The common return is shown in the normal byte mode. Body retirement via $02:D917 can reach it with X16.
```

### 07:ACD3

Initialize the placed body.

```asm
; Source    M   X   Instruction       Interpretation
07:ACD3   8   8   JSL $02E15C       ; Apply the five-byte enemy descriptor.
07:ACD7   8   8   LDA #$08
07:ACD9   8   8   STA $12           ; Write eight to the local presentation byte.
07:ACDB   8   8   LDA $0B
07:ACDD   8   8   BEQ $07:ACE5      ; Variant zero preserves the orientation from the common initializer.
07:ACDF   8   8   LDA $11
07:ACE1   8   8   EOR #$40          ; Any nonzero variant toggles bit 6.
07:ACE3   8   8   STA $11
07:ACE5   8   8   LDA $11
07:ACE7   8   8   STA $10           ; Preserve the resulting attributes for each active pass.
07:ACE9   8   8   STZ $34           ; Clear the attack timer.
07:ACEB   8   8   STZ $36           ; Clear the movement latch.
07:ACED   8   8   LDA #$04
07:ACEF   8   8   STA $37           ; Four ordinary decisions until the first attack.
07:ACF1   8   8   LDA #$06
07:ACF3   8   8   STA $38           ; Six supported decisions until a forced reversal.
07:ACF5   8   8   LDA #$01
07:ACF7   8   8   STA $35           ; Start descending with the wall-following volley selected.
07:ACF9   8   8   LDA #$02
07:ACFB   8   8   STA $01           ; Select active dispatch.
07:ACFD   8   8   STZ $02           ; Clear the action byte.
07:ACFF   8   8   STZ $03           ; Clear the nested state.
07:AD01   8   8   REP #$20
07:AD03  16   8   LDA #$BD5B
07:AD06  16   8   STA $20           ; Install the $06:BD5B rectangle.
07:AD08  16   8   SEP #$20
07:AD0A   8   8   LDA #$02
07:AD0C   8   8   JSL $04B967       ; Start selector two.
07:AD10   8   8   RTS
```

### 02:E15C

Resolve enemy $0E's five-byte descriptor.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30
02:E15E  16  16   STZ $30           ; Clear the contact timer and adjacent byte.
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF        ; Isolate the ID from the adjacent variant.
02:E165  16  16   DEC A             ; Convert from one-based ID to zero-based index.
02:E166  16  16   STA $0000         ; Cache that index in scratch.
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Form five times the index. ID $0E gives $0041.
02:E16F  16  16   STA $0000         ; Save the resulting byte offset.
02:E172  16  16   TAX
02:E173  16  16   STZ $1A           ; Clear the horizontal velocity word.
02:E175  16  16   STZ $1C           ; Clear the vertical velocity word.
02:E177  16  16   STZ $1E           ; Clear the acceleration word.
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Select active routine two.
02:E17F   8  16   LDA $E290,X       ; Read contact damage two at $06:E2D1.
02:E182   8  16   STA $26
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27           ; Store initial HP twelve.
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28           ; Store receiver index five.
02:E18E   8  16   LDA $E28E,X
02:E191   8  16   STA $16           ; Store assembly ID $24.
02:E193   8  16   LDA $E28F,X       ; Read lookup key $16 from the second byte.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA               ; With A reassembled as $0016, X receives the attribute lookup index.
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X
02:E19F   8  16   STA $18           ; Copy the first bank-$7F lookup byte.
02:E1A1   8  16   LDA $7F8300,X
02:E1A5   8  16   STA $11           ; Load the initial orientation byte from the parallel table.
02:E1A7   8  16   STZ $10           ; Clear +$10 before returning to the body.
02:E1A9   8  16   SEP #$30          ; Restore both byte widths.
02:E1AB   8   8   RTL
```

### 07:AD2E

Special receiver state.

```asm
; Source    M   X   Instruction       Interpretation
07:AD2E   8   8   JSL $02DDF6       ; Routine $0A delegates to the linked-state service. It does not run the ordinary attack switch on this entry.
07:AD32   8   8   RTS
```

### 07:AD33

Active body order.

```asm
; Source    M   X   Instruction       Interpretation
07:AD33   8   8   LDA $10
07:AD35   8   8   STA $11           ; Restore saved attributes before visibility testing.
07:AD37   8   8   JSL $02D636       ; Update the draw window.
07:AD3B   8   8   LDA $0E
07:AD3D   8   8   BEQ $07:AD59      ; Offscreen bodies bypass animation, firing and contacts.
07:AD3F   8   8   JSL $04B94A       ; Advance the animation before action dispatch.
07:AD43   8   8   LDX $02
07:AD45   8   8   JSR ($AD67,X)     ; Four action entries use the already-even offset at +$02.
07:AD48   8   8   JSL $04CB31       ; Check contact with the player after the action.
07:AD4C   8   8   JSL $04CB74       ; Check the weapon slots last.
07:AD50   8   8   BEQ $07:AD58      ; Zero leaves the body's current routine alone, including a special routine written by the receiver.
07:AD52   8   8   BMI $07:AD60      ; A negative result selects lethal cleanup.
07:AD54   8   8   LDA #$0E
07:AD56   8   8   TRB $11           ; Clear bits 1 through 3 of the working attributes for a positive result.
07:AD58   8   8   RTS
```

### 07:AD59

Offscreen retirement.

```asm
; Source    M   X   Instruction       Interpretation
07:AD59   8   8   LDA #$04
07:AD5B   8   8   STA $01           ; Select retirement.
07:AD5D   8   8   STA $02           ; A nonzero nested byte skips the defeat effects.
07:AD5F   8   8   RTS
```

### 07:AD60

Lethal retirement.

```asm
; Source    M   X   Instruction       Interpretation
07:AD60   8   8   LDA #$04
07:AD62   8   8   STA $01           ; Select retirement.
07:AD64   8   8   STZ $02           ; Zero makes the next dispatch run the effects first.
07:AD66   8   8   RTS
```

### 07:AD6F

Run lethal effects before releasing the slot.

```asm
; Source    M   X   Instruction       Interpretation
07:AD6F   8   8   LDA $02
07:AD71   8   8   BNE $07:AD7C      ; A nonzero substate goes straight to release.
07:AD73   8   8   INC $02           ; Leave the zero entry before invoking effects.
07:AD75   8   8   JSR $AFE1         ; Roll the drop and invoke defeat effects.
07:AD78   8   8   JSR $AFBA         ; Request the fragments after the drop.
07:AD7B   8   8   RTS
```

### 07:AD7C

Release the body record.

```asm
; Source    M   X   Instruction       Interpretation
07:AD7C   8   8   JSL $02D917       ; Call the body cleanup helper and return.
```

### 04:CB74

Find incoming weapons after the body action.

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50          ; Clear overflow and use word indexes.
04:CB76   8  16   LDA $27
04:CB78   8  16   AND #$7F
04:CB7A   8  16   STA $27           ; Retain only the low seven HP bits.
04:CB7C   8  16   BEQ $04:CBBF      ; Empty HP exits immediately.
04:CB7E   8  16   LDA $30
04:CB80   8  16   BNE $04:CBBF      ; A nonzero receiver gate exits.
04:CB82   8  16   LDA $0E
04:CB84   8  16   BEQ $04:CBBF      ; A zero draw byte also exits.
04:CB86   8  16   LDX #$10D8        ; Begin at $10D8.
04:CB89   8  16   SEP #$20          ; Return to byte data after each stride.
04:CB8B   8  16   LDA $0000,X
04:CB8E   8  16   BEQ $04:CBB3      ; Skip vacant records.
04:CB90   8  16   LDA $0030,X
04:CB93   8  16   BNE $04:CBB3      ; Skip slots blocked by their +$30.
04:CB95   8  16   LDA $000A,X
04:CB98   8  16   CMP #$12
04:CB9A   8  16   BNE $04:CBA2      ; ID $08 follows the ordinary overlap path.
04:CB9C   8  16   LDA $2F
04:CB9E   8  16   BNE $04:CBB3      ; The ID $12 exception also checks receiver +$2F.
04:CBA0   8  16   BRA $04:CBAA      ; Continue to the overlap service.
```

### 04:CBA2

Test overlap and enter the common receiver.

```asm
; Source    M   X   Instruction       Interpretation
04:CBA2   8  16   CMP #$0C
04:CBA4   8  16   BEQ $04:CBBF      ; ID $0C exits the scan.
04:CBA6   8  16   CMP #$15
04:CBA8   8  16   BEQ $04:CBBF      ; ID $15 also exits.
04:CBAA   8  16   JSL $04CC5C       ; Test the weapon and body rectangles.
04:CBAE   8  16   BCC $04:CBB3      ; Carry clear skips this slot.
04:CBB0   8  16   JMP $CEDC         ; A hit retains the body in D and the weapon address in X.
```

### 04:CBB3

Move to the next weapon or report no contact.

```asm
; Source    M   X   Instruction       Interpretation
04:CBB3   8  16   REP #$21
04:CBB5  16  16   TXA
04:CBB6  16  16   ADC #$0040        ; Advance $40 bytes.
04:CBB9  16  16   TAX
04:CBBA  16  16   CMP #$1318
04:CBBD  16  16   BCC $04:CB89      ; Check nine slots below $1318.
04:CBBF  16  16   SEP #$30          ; Return in byte mode.
04:CBC1   8   8   LDA #$00          ; Report zero.
04:CBC3   8   8   RTL
```

### 04:CEDC

Resolve Wall Cancer's response row and dispatch the special column.

```asm
; Source    M   X   Instruction       Interpretation
04:CEDC   8  16   STZ $33           ; Clear the prior receiver scratch byte.
04:CEDE   8  16   REP #$20
04:CEE0  16  16   STX $1F30         ; Store the weapon address.
04:CEE3  16  16   LDA $000A,X
04:CEE6  16  16   AND #$00FF
04:CEE9  16  16   STA $0000         ; Preserve its zero-extended ID as the column.
04:CEEC  16  16   LDA $28
04:CEEE  16  16   AND #$00FF
04:CEF1  16  16   ASL A             ; Double response index five for offset ten.
04:CEF2  16  16   TAY
04:CEF3  16  16   LDA $E4A5,Y       ; Read relative word $012A at $06:E4AF.
04:CEF6  16  16   CLC
04:CEF7  16  16   ADC $0000         ; Add the column ID. Column eight selects $06:E5D7.
04:CEFA  16  16   TAY
04:CEFB  16  16   SEP #$20
04:CEFD   8  16   STZ $0005         ; Initialize the special-result byte.
04:CF00   8  16   LDA $0000
04:CF03   8  16   STA $1F2F         ; Record the weapon ID.
04:CF06   8  16   LDA #$01
04:CF08   8  16   STA $0004         ; Default the result to one.
04:CF0B   8  16   LDA #$00
04:CF0D   8  16   XBA               ; Zero the hidden accumulator high byte before transferring a byte selector into X.
04:CF0E   8  16   LDA $E4A5,Y       ; Read $84 in column eight of row five.
04:CF11   8  16   BPL $04:CF22      ; Ordinary responses take the separate HP path.
04:CF13   8  16   STX $0000         ; Save the weapon address before reusing X.
04:CF16   8  16   AND #$7F          ; Strip bit 7. The remaining four is a byte offset.
04:CF18   8  16   TAX
04:CF19   8  16   JSR ($CFE4,X)     ; Entry $04:CFE8 dispatches the special link.
04:CF1C   8  16   LDX $0000         ; Restore the weapon address.
04:CF1F   8  16   JMP $CFA3         ; Skip ordinary health subtraction and join common contact bookkeeping.
```

### 04:D00E

Pair the weapon and body without debiting HP.

```asm
; Source    M   X   Instruction       Interpretation
04:D00E   8  16   TXY               ; Preserve the special selector in Y before recovering the weapon pointer.
04:D00F   8  16   LDX $0000         ; Reload the weapon slot into X.
04:D012   8  16   LDA #$06
04:D014   8  16   STA $0001,X       ; Set weapon main state six.
04:D017   8  16   LDA #$FF
04:D019   8  16   STA $0002,X       ; Set its substate to $FF.
04:D01C   8  16   TYA
04:D01D   8  16   STA $0003,X       ; Store selector four at weapon +$03.
04:D020   8  16   LDA #$0A
04:D022   8  16   STA $01           ; Put the body in main routine $0A.
04:D024   8  16   REP #$20
04:D026  16  16   STA $33           ; The temporary word write is immediately replaced by the slot address.
04:D028  16  16   STX $33           ; Store the weapon address at body +$33.
04:D02A  16  16   TDC
04:D02B  16  16   STA $0038,X       ; Store the body direct-page address at weapon +$38.
04:D02E  16  16   SEP #$20
04:D030   8  16   STZ $0004         ; Clear the result byte so the caller does not take the ordinary lethal or flash branch.
04:D033   8  16   RTS
```

### 02:DDF6

Enter Wall Cancer's special handler.

```asm
; Source    M   X   Instruction       Interpretation
02:DDF6   8   8   LDA #$00
02:DDF8   8   8   STA $7FCFE0       ; Select the normal draw path by clearing the bank-$7F switch.
02:DDFC   8   8   BRA $02:DE04      ; Enter the shared receiver continuation.
```

### 02:DE04

Choose the special behavior by the player selector.

```asm
; Source    M   X   Instruction       Interpretation
02:DE04   8   8   JSR $DEA7         ; Refresh the receiver's display attributes.
02:DE07   8   8   LDA $0A0B
02:DE0A   8   8   CMP #$10
02:DE0C   8   8   BEQ $02:DE3B      ; Value $10 branches to a different handling path.
02:DE0E   8   8   CMP #$04
02:DE10   8   8   BEQ $02:DE63      ; Value four selects the linked-record path. This is a separate test from the original attack column.
```

### 02:DE2F

Return to active behavior on a zero link byte.

```asm
; Source    M   X   Instruction       Interpretation
02:DE2F   8   8   LDA #$40
02:DE31   8   8   TRB $27           ; Clear bit 6 in the current HP byte.
02:DE33   8   8   STZ $30           ; Clear the contact gate.
02:DE35   8   8   LDA #$02
02:DE37   8   8   STA $01           ; Restore main routine two.
02:DE39   8   8   BRA $02:DE88      ; Continue through common drawing.
```

### 02:DE63

Distinguish a live link, a disappearing weapon and a missing pointer.

```asm
; Source    M   X   Instruction       Interpretation
02:DE63   8   8   LDA $33           ; The first test reads only the low byte of the weapon address. Every normal weapon base from $10D8 to $12D8 has a nonzero low byte.
02:DE65   8   8   BEQ $02:DE2F      ; Zero skips following and restores routine two.
02:DE67   8   8   REP #$30
02:DE69  16  16   LDX $33           ; Load the full pointer now that indexes are words.
02:DE6B  16  16   LDA $0000,X
02:DE6E  16  16   AND #$0040        ; Test bit 6 in the weapon status byte.
02:DE71  16  16   BNE $02:DE7E      ; If set, keep M16 and copy both full coordinate words.
02:DE73  16  16   SEP #$20          ; With bit 6 clear, only the accumulator returns to byte mode.
02:DE75   8  16   LDA #$00
02:DE77   8  16   EOR $000E,X       ; XOR with zero reads the weapon's draw byte unchanged.
02:DE7A   8  16   STA $02           ; Copy the byte into the body's substate.
02:DE7C   8  16   BEQ $02:DE9C      ; Zero writes a zero substate and queues retirement. A nonzero value proceeds with byte data.
```

### 02:DE7E

Follow the linked weapon. The shown M16 entry is the status-bit-set path.

```asm
; Source    M   X   Instruction       Interpretation
02:DE7E  16  16   LDA $0005,X       ; The same four instructions also run in M8 on a nonzero draw byte with status bit 6 clear. Neither addressing mode uses an immediate operand, so the instruction boundaries coincide.
02:DE81  16  16   STA $05           ; Set integer X. The M8 path replaces only the low byte, preserving the former high byte.
02:DE83  16  16   LDA $0008,X
02:DE86  16  16   STA $08           ; Apply the same width distinction to integer Y. Both paths leave fractions alone.
02:DE88  16  16   SEP #$30          ; Normalize both widths.
02:DE8A   8   8   LDA $7FCFE0
02:DE8E   8   8   BNE $02:DEA0      ; Skip the checks if the shared switch has been changed.
02:DE90   8   8   JSL $02D636       ; Run the draw-window service.
02:DE94   8   8   JSL $02D58A       ; Check the separate bounds condition.
02:DE98   8   8   BCC $02:DEA0      ; Carry clear preserves the current main state.
02:DE9A   8   8   INC $01           ; This increment is superseded by the next routine assignment.
```

### 02:DE9C

Queue body retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:DE9C   8  16   LDA #$04
02:DE9E   8  16   STA $01           ; Set main state four. If the draw byte was zero at $02:DE7A, the zero substate leads to defeat effects on the next dispatch.
02:DEA0   8  16   SEP #$10          ; Restore byte indexes. The draw path arrives with X already eight bits.
02:DEA2   8   8   RTL
```

### 02:DEA7

Distinguish a body slot from a projectile record.

```asm
; Source    M   X   Instruction       Interpretation
02:DEA7   8   8   PHP               ; Preserve the entry widths.
02:DEA8   8   8   REP #$20
02:DEAA  16   8   TDC
02:DEAB  16   8   CMP #$1318
02:DEAE  16   8   BCC $02:DEB8      ; Body bases are below $1318 and branch to the descriptor lookup.
02:DEB0  16   8   SEP #$20
02:DEB2   8   8   LDA $10
02:DEB4   8   8   STA $11           ; The other pool restores the saved attribute byte.
02:DEB6   8   8   BRA $02:DED3      ; Return through the shared status restore.
```

### 02:DEB8

Recover presentation bits for the linked enemy.

```asm
; Source    M   X   Instruction       Interpretation
02:DEB8   8   8   SEP #$30
02:DEBA   8   8   LDA $0A
02:DEBC   8   8   DEC A
02:DEBD   8   8   STA $0000         ; Cache body ID minus one.
02:DEC0   8   8   ASL A
02:DEC1   8   8   ASL A
02:DEC2   8   8   CLC
02:DEC3   8   8   ADC $0000         ; Multiply that byte by five for the descriptor offset.
02:DEC6   8   8   TAX
02:DEC7   8   8   LDA $E28F,X       ; For body $0E the second descriptor byte supplies key $16.
02:DECA   8   8   TAX
02:DECB   8   8   LDA $7F8300,X     ; Load the matching bank-$7F attribute byte.
02:DECF   8   8   AND #$0E
02:DED1   8   8   TSB $11           ; Merge only bits 1 to 3 into the current body attributes.
02:DED3   8   8   PLP               ; Recover the saved flags.
```

### 02:DED4

Return to the special selector.

```asm
; Source    M   X   Instruction       Interpretation
02:DED4   8   8   RTS               ; The body call resumes in byte mode.
```

### 04:CFBF

Preserve the special handler's zero result around the impact calculation.

```asm
; Source    M   X   Instruction       Interpretation
04:CFBF   8  16   LDA $0004
04:CFC2   8  16   PHA               ; Save the result byte that the link handler cleared.
04:CFC3   8  16   LDA $0005
04:CFC6   8  16   PHA               ; Save the separate flag byte.
04:CFC7   8  16   PHX
04:CFC8   8  16   JSL $04D781       ; Compute the impact point while the weapon address is saved.
04:CFCC   8  16   PLX
04:CFCD   8  16   REP #$20
04:CFCF  16  16   LDA $0000
04:CFD2  16  16   STA $0033,X       ; Write impact X to the weapon, distinct from the body's pointer at the same offset.
04:CFD5  16  16   LDA $0002
04:CFD8  16  16   STA $0035,X       ; Store impact Y.
04:CFDB  16  16   SEP #$30          ; Normalize both widths.
04:CFDD   8   8   PLA
04:CFDE   8   8   BEQ $04:CFE2      ; A clear secondary result skips the overflow update.
04:CFE0   8   8   SEP #$40
04:CFE2   8   8   PLA               ; Recover the original result last. For $84 it returns zero to $07:AD50.
04:CFE3   8   8   RTL
```

### 80:F81C

Ordinary weapon $08 entry used by the linked reaction.

```asm
; Source    M   X   Instruction       Interpretation
80:F81C   8   8   JSL $0196EA       ; After contact the slot still enters the ordinary handler until it switches its own ID.
80:F820   8   8   RTS
```

### 01:96EA

Weapon dispatch after receiver $84 writes routine six.

```asm
; Source    M   X   Instruction       Interpretation
01:96EA   8   8   LDX $01           ; Load the weapon state byte.
01:96EC   8   8   JMP ($96EF,X)     ; The fourth word routes the linked result to $01:9761.
```

### 01:9761

Promote an attached bomb before its next body follow.

```asm
; Source    M   X   Instruction       Interpretation
01:9761   8   8   LDA $02
01:9763   8   8   BEQ $01:9791      ; A zero substate skips attachment. Response $84 wrote $FF.
01:9765   8   8   LDA #$1E
01:9767   8   8   STA $0A           ; Change the weapon ID to $1E.
01:9769   8   8   LDA #$40
01:976B   8   8   TSB $00           ; Set the status bit checked at $02:DE6E. This selects full integer coordinate following.
01:976D   8   8   STZ $01           ; Reset the weapon's main routine.
01:976F   8   8   STZ $02           ; Clear the prior $FF marker.
01:9771   8   8   LDA #$02
01:9773   8   8   STA $12           ; Set the weapon's local presentation byte.
01:9775   8   8   LDA #$01
01:9777   8   8   JSL $04B967       ; Begin the linked pose.
01:977B   8   8   LDA #$3B
01:977D   8   8   JSL $01802B       ; Invoke the shared command service.
```

### 01:9781

Place the newly linked weapon on its target.

```asm
; Source    M   X   Instruction       Interpretation
01:9781   8   8   REP #$30
01:9783  16  16   LDX $38           ; Read the body pointer written by the receiver.
01:9785  16  16   LDA $0005,X
01:9788  16  16   STA $05           ; Copy body integer X to the weapon.
01:978A  16  16   LDA $0008,X
01:978D  16  16   STA $08           ; Copy body integer Y. Neither fraction is copied.
01:978F  16  16   BRA $01:979C      ; Continue through the window check.
```

### 07:AD81

Only decide after a marked final crawl tick.

```asm
; Source    M   X   Instruction       Interpretation
07:AD81   8   8   JSR $AEAE         ; Apply a movement increment when the pose allows it.
07:AD84   8   8   LDA $0F
07:AD86   8   8   BPL $07:ADCC      ; Require bit 7 of the pose metadata.
07:AD88   8   8   LDA $13
07:AD8A   8   8   DEC A
07:AD8B   8   8   BNE $07:ADCC      ; Require exactly one remaining tick. DEC affects the accumulator only.
07:AD8D   8   8   JSR $AFF6         ; Probe the wall and direction limit before the charge decision.
07:AD90   8   8   BEQ $07:AD95      ; Zero preserves the current direction.
07:AD92   8   8   JSR $AF03         ; Reverse and reset the supported-step budget.
07:AD95   8   8   LDA $0A2F         ; Read the raw charge counter.
07:AD98   8   8   BEQ $07:ADAA      ; Only the ordinary path decrements +$37.
07:AD9A   8   8   LDA #$30
07:AD9C   8   8   STA $34           ; Start a 48-tick delay.
07:AD9E   8   8   LDA #$00
07:ADA0   8   8   JSL $04B967       ; Select the resting pose.
07:ADA4   8   8   LDA #$06
07:ADA6   8   8   STA $02           ; Enter charged action six.
07:ADA8   8   8   BRA $07:ADCC      ; Return without changing the ordinary attack counter.
```

### 07:ADAA

Choose the next ordinary pattern.

```asm
; Source    M   X   Instruction       Interpretation
07:ADAA   8   8   DEC $37           ; Consume one ordinary crawl decision.
07:ADAC   8   8   BNE $07:ADCC      ; Continue crawling until the count reaches zero.
07:ADAE   8   8   LDA #$01
07:ADB0   8   8   STA $34           ; Delay emission until the next attack dispatch.
07:ADB2   8   8   LDA #$04
07:ADB4   8   8   STA $37           ; Restore the four-decision interval.
07:ADB6   8   8   LDA #$00
07:ADB8   8   8   JSL $04B967       ; Return to pose zero.
07:ADBC   8   8   LDA $35
07:ADBE   8   8   BIT #$02
07:ADC0   8   8   BEQ $07:ADC8      ; A clear bit 1 selects wall followers.
07:ADC2   8   8   LDA #$02
07:ADC4   8   8   STA $02           ; Select horizontal action two.
07:ADC6   8   8   BRA $07:ADCC      ; Join the shared return.
```

### 07:ADC8

Select the initial ordinary volley.

```asm
; Source    M   X   Instruction       Interpretation
07:ADC8   8   8   LDA #$04
07:ADCA   8   8   STA $02           ; Action four creates wall followers.
07:ADCC   8   8   RTS
```

### 07:ADCD

Horizontal countdown and recovery.

```asm
; Source    M   X   Instruction       Interpretation
07:ADCD   8   8   DEC $34
07:ADCF   8   8   BNE $07:AE08      ; Stay in the current stage until the timer expires.
07:ADD1   8   8   LDA $35
07:ADD3   8   8   LSR A
07:ADD4   8   8   LSR A
07:ADD5   8   8   BEQ $07:ADE5      ; Stage zero creates two orbs.
07:ADD7   8   8   CMP #$01
07:ADD9   8   8   BEQ $07:ADF7      ; Stage one starts recovery.
07:ADDB   8   8   LDA #$FC
07:ADDD   8   8   TRB $35           ; Clear bits 2 to 7, preserving direction and volley selection.
07:ADDF   8   8   STZ $02           ; Resume crawling.
07:ADE1   8   8   JSR $AEE8         ; Choose its pose and toggle the volley bit.
07:ADE4   8   8   RTS
```

### 07:ADE5

Request the two ordinary side shots.

```asm
; Source    M   X   Instruction       Interpretation
07:ADE5   8   8   LDA #$00
07:ADE7   8   8   LDY #$00
07:ADE9   8   8   JSR $AF1E         ; Request subtype zero at port offset zero.
07:ADEC   8   8   LDA #$00
07:ADEE   8   8   LDY #$04
07:ADF0   8   8   JSR $AF1E         ; Make a separate request at offset four even if the first failed.
07:ADF3   8   8   LDA #$03
07:ADF5   8   8   BRA $07:ADF9      ; Select pose three on this path.
```

### 07:ADF7

Advance the horizontal attack stage.

```asm
; Source    M   X   Instruction       Interpretation
07:ADF7   8   8   LDA #$00          ; Select pose zero during recovery.
07:ADF9   8   8   JSL $04B967       ; Commit the pose.
07:ADFD   8   8   LDA #$30
07:ADFF   8   8   STA $34           ; Load 48 ticks.
07:AE01   8   8   LDA $35
07:AE03   8   8   CLC
07:AE04   8   8   ADC #$04          ; Add four, preserving the two low flags.
07:AE06   8   8   STA $35           ; Store the next packed stage.
07:AE08   8   8   RTS
```

### 07:AE09

Wall-follower countdown and recovery.

```asm
; Source    M   X   Instruction       Interpretation
07:AE09   8   8   DEC $34
07:AE0B   8   8   BNE $07:AE46      ; Wait until the local timer expires.
07:AE0D   8   8   LDA $35
07:AE0F   8   8   LSR A
07:AE10   8   8   LSR A
07:AE11   8   8   BEQ $07:AE21      ; Stage zero emits the pair.
07:AE13   8   8   CMP #$01
07:AE15   8   8   BEQ $07:AE35      ; Stage one starts recovery.
07:AE17   8   8   LDA #$FC
07:AE19   8   8   TRB $35           ; Clear only the stage bits.
07:AE1B   8   8   JSR $AEE8         ; Resume the correct crawl pose and toggle the pattern.
07:AE1E   8   8   STZ $02           ; Reset the action.
07:AE20   8   8   RTS
```

### 07:AE21

Request wall followers independently.

```asm
; Source    M   X   Instruction       Interpretation
07:AE21   8   8   LDY #$00
07:AE23   8   8   JSR $AF78         ; Request pair index zero, which travels downward.
07:AE26   8   8   LDY #$01
07:AE28   8   8   JSR $AF78         ; Request index one regardless of allocation success above.
07:AE2B   8   8   LDA #$47
07:AE2D   8   8   JSL $01802B       ; Invoke the shared command service after both attempts.
07:AE31   8   8   LDA #$03
07:AE33   8   8   BRA $07:AE37      ; Use attack pose three.
```

### 07:AE35

Advance the wall-follower attack stage.

```asm
; Source    M   X   Instruction       Interpretation
07:AE35   8   8   LDA #$00
07:AE37   8   8   JSL $04B967       ; Install the selected pose.
07:AE3B   8   8   LDA #$30
07:AE3D   8   8   STA $34           ; Load the next 48-tick interval.
07:AE3F   8   8   LDA $35
07:AE41   8   8   CLC
07:AE42   8   8   ADC #$04
07:AE44   8   8   STA $35           ; Increment the packed upper field by one stage.
07:AE46   8   8   RTS
```

### 07:AE47

Sample charge only while the first two stages can still abort.

```asm
; Source    M   X   Instruction       Interpretation
07:AE47   8   8   LDA $35
07:AE49   8   8   LSR A
07:AE4A   8   8   LSR A
07:AE4B   8   8   CMP #$02
07:AE4D   8   8   BPL $07:AE54      ; Shifted stages two and higher bypass the player counter test.
07:AE4F   8   8   LDA $0A2F
07:AE52   8   8   BEQ $07:AE94      ; An empty counter jumps directly to final recovery, before the timer decrement.
07:AE54   8   8   DEC $34           ; Decrement the current stage timer.
07:AE56   8   8   BNE $07:AEAD      ; Stay in this stage unless it expires.
07:AE58   8   8   LDA $35
07:AE5A   8   8   LSR A
07:AE5B   8   8   LSR A
07:AE5C   8   8   BEQ $07:AE70      ; Stage zero emits both side shots.
07:AE5E   8   8   CMP #$01
07:AE60   8   8   BEQ $07:AE8C      ; Stage one starts the 90-tick phase.
07:AE62   8   8   CMP #$02
07:AE64   8   8   BEQ $07:AE94      ; Stage two enters recovery.
07:AE66   8   8   LDA #$FC
07:AE68   8   8   TRB $35           ; Clear only the upper stage bits after recovery.
07:AE6A   8   8   STZ $02           ; Resume crawling.
07:AE6C   8   8   JSR $AEE8         ; Toggle the ordinary pattern even after an aborted charge.
07:AE6F   8   8   RTS
```

### 07:AE70

Allocate the two charged side slots.

```asm
; Source    M   X   Instruction       Interpretation
07:AE70   8   8   LDA #$02
07:AE72   8   8   LDY #$00
07:AE74   8   8   JSR $AF1E         ; Request charged subtype two at port zero.
07:AE77   8   8   LDA #$02
07:AE79   8   8   LDY #$04
07:AE7B   8   8   JSR $AF1E         ; Request it again at port four.
07:AE7E   8   8   LDA #$30
07:AE80   8   8   STA $34           ; Hold this stage for 48 updates.
07:AE82   8   8   LDA #$47
07:AE84   8   8   JSL $01802B       ; Invoke the common command after both attempts.
07:AE88   8   8   LDA #$03
07:AE8A   8   8   BRA $07:AEA2      ; Advance using pose three.
```

### 07:AE8C

Commit a sustained charge.

```asm
; Source    M   X   Instruction       Interpretation
07:AE8C   8   8   LDA #$5A
07:AE8E   8   8   STA $34           ; Set the timer to 90.
07:AE90   8   8   LDA #$04
07:AE92   8   8   BRA $07:AEA2      ; Advance using pose four.
```

### 07:AE94

Normalize any abort to the last attack stage.

```asm
; Source    M   X   Instruction       Interpretation
07:AE94   8   8   LDA #$08
07:AE96   8   8   TSB $35           ; Set bit 3 in the packed progress byte.
07:AE98   8   8   LDA #$04
07:AE9A   8   8   TRB $35           ; Clear bit 2. For incoming stages zero to two this forces stage two before the common increment.
07:AE9C   8   8   LDA #$30
07:AE9E   8   8   STA $34           ; Schedule 48 recovery ticks.
07:AEA0   8   8   LDA #$00
07:AEA2   8   8   JSL $04B967       ; Set the selected pose.
07:AEA6   8   8   LDA $35
07:AEA8   8   8   CLC
07:AEA9   8   8   ADC #$04          ; Advance the upper field one step.
07:AEAB   8   8   STA $35           ; Recovery publishes stage three to the waiting charged children.
07:AEAD   8   8   RTS
```

### 07:AEAE

Consume at most one displacement per crawl pose.

```asm
; Source    M   X   Instruction       Interpretation
07:AEAE   8   8   LDA $36
07:AEB0   8   8   AND #$01
07:AEB2   8   8   BNE $07:AEE0      ; A set latch skips the displacement but still checks its timeout.
07:AEB4   8   8   LDA $0F
07:AEB6   8   8   AND #$0F          ; Use the pose's low nibble as the pixel count.
07:AEB8   8   8   BEQ $07:AEE7      ; A zero movement nibble returns immediately.
07:AEBA   8   8   TAX
07:AEBB   8   8   LDA #$01
07:AEBD   8   8   TSB $36           ; Mark movement consumed.
07:AEBF   8   8   LDA #$02
07:AEC1   8   8   TRB $36           ; Clear the second latch bit.
07:AEC3   8   8   LDA $35
07:AEC5   8   8   BIT #$01
07:AEC7   8   8   REP #$20
07:AEC9  16   8   BNE $07:AED5      ; Bit 0 set chooses increasing Y.
07:AECB  16   8   TXA
07:AECC  16   8   EOR #$FFFF        ; Begin negating the count.
07:AECF  16   8   INC A
07:AED0  16   8   ORA #$FF00        ; Fill the high byte for upward movement.
07:AED3  16   8   BRA $07:AED9      ; Join the signed pixel addition.
```

### 07:AED5

Apply the crawl step and release the movement latch.

```asm
; Source    M   X   Instruction       Interpretation
07:AED5  16   8   TXA
07:AED6  16   8   AND #$00FF        ; Zero-extend the downward count.
07:AED9  16   8   CLC
07:AEDA  16   8   ADC $08
07:AEDC  16   8   STA $08           ; Add the signed movement directly to integer Y, preserving its fraction.
07:AEDE  16   8   SEP #$20
07:AEE0   8   8   LDA $13
07:AEE2   8   8   DEC A
07:AEE3   8   8   BNE $07:AEE7      ; The movement latch survives until exactly one pose tick remains.
07:AEE5   8   8   STZ $36           ; Clear it for the next pose.
07:AEE7   8   8   RTS
```

### 07:AEE8

Restore the crawl pose after an attack.

```asm
; Source    M   X   Instruction       Interpretation
07:AEE8   8   8   LDA $35
07:AEEA   8   8   BIT #$01
07:AEEC   8   8   BNE $07:AEF6      ; A set travel bit requests selector two.
07:AEEE   8   8   LDA #$01
07:AEF0   8   8   JSL $04B967       ; Use selector one during ascent.
07:AEF4   8   8   BRA $07:AEFC      ; Both paths toggle the pattern.
```

### 07:AEF6

Toggle the ordinary volley bit.

```asm
; Source    M   X   Instruction       Interpretation
07:AEF6   8   8   LDA #$02
07:AEF8   8   8   JSL $04B967       ; Restore selector two on descent.
07:AEFC   8   8   LDA $35
07:AEFE   8   8   EOR #$02          ; Complement bit 1 without affecting the direction bit.
07:AF00   8   8   STA $35           ; Write the packed flags.
07:AF02   8   8   RTS
```

### 07:AF03

Choose the opposite travel pose.

```asm
; Source    M   X   Instruction       Interpretation
07:AF03   8   8   LDA $35
07:AF05   8   8   BIT #$01
07:AF07   8   8   BNE $07:AF0D      ; Descending selects the ascent pose.
07:AF09   8   8   LDA #$02
07:AF0B   8   8   BRA $07:AF0F      ; Ascending requests selector two.
```

### 07:AF0D

Commit a reversal.

```asm
; Source    M   X   Instruction       Interpretation
07:AF0D   8   8   LDA #$01
07:AF0F   8   8   JSL $04B967       ; Install the opposite crawl selector.
07:AF13   8   8   LDA $35
07:AF15   8   8   EOR #$01
07:AF17   8   8   STA $35           ; Toggle travel bit 0 only.
07:AF19   8   8   LDA #$06
07:AF1B   8   8   STA $38           ; Reset the six-step support budget.
07:AF1D   8   8   RTS
```

### 07:AFF6

Choose whether to reverse.

```asm
; Source    M   X   Instruction       Interpretation
07:AFF6   8   8   JSR $B00A         ; Test the travel direction first.
07:AFF9   8   8   BNE $07:B007      ; Obstruction requests an immediate reversal.
07:AFFB   8   8   JSR $B01F         ; Only a clear forward probe leads to the support test.
07:AFFE   8   8   BEQ $07:B007      ; Missing support also reverses immediately.
07:B000   8   8   DEC $38           ; Consume a step only with free space and valid wall support.
07:B002   8   8   BEQ $07:B007      ; Reverse when the sixth supported step consumes the budget.
07:B004   8   8   LDA #$00
07:B006   8   8   RTS
```

### 07:B007

Signal reversal.

```asm
; Source    M   X   Instruction       Interpretation
07:B007   8   8   LDA #$01          ; Return one, consumed by the branch after $07:AD8D.
07:B009   8   8   RTS
```

### 07:B00A

Sample the forward cell.

```asm
; Source    M   X   Instruction       Interpretation
07:B00A   8   8   LDX #$18
07:B00C   8   8   LDA $35
07:B00E   8   8   BIT #$01
07:B010   8   8   BNE $07:B014      ; Bit 0 set retains +24 pixels.
07:B012   8   8   LDX #$E8
07:B014   8   8   STX $2A           ; Set the vertical probe offset to +24 or -24.
07:B016   8   8   STZ $29           ; Clear the horizontal probe offset.
07:B018   8   8   JSL $04BE4F       ; Probe the map.
07:B01C   8   8   AND #$7F          ; Exclude bit 7 from the terrain result.
07:B01E   8   8   RTS
```

### 07:B01F

Sample the support cell at the same forward distance.

```asm
; Source    M   X   Instruction       Interpretation
07:B01F   8   8   LDX #$0A
07:B021   8   8   LDA $0B
07:B023   8   8   BEQ $07:B027      ; Variant zero retains +10. Other variants choose -10.
07:B025   8   8   LDX #$F6
07:B027   8   8   STX $29           ; Change only the horizontal probe byte.
07:B029   8   8   JSL $04BE4F       ; Resample the map using the retained Y offset.
07:B02D   8   8   AND #$7F          ; Keep the low seven terrain bits.
07:B02F   8   8   RTS
```

### 07:AF1E

Build one side projectile with a back-pointer to the body.

```asm
; Source    M   X   Instruction       Interpretation
07:AF1E   8   8   PHA               ; Save the subtype across allocation.
07:AF1F   8   8   SEP #$20
07:AF21   8   8   REP #$10
07:AF23   8  16   JSL $02D8DE       ; Look for a free projectile record with X16.
07:AF27   8  16   BNE $07:AF74      ; Failure skips all child writes but restores the saved argument.
07:AF29   8  16   INC $0000,X       ; Activate the slot.
07:AF2C   8  16   LDA #$06
07:AF2E   8  16   STA $000A,X       ; Set projectile ID six.
07:AF31   8  16   LDA $11
07:AF33   8  16   STA $0011,X       ; Inherit the parent's current orientation.
07:AF36   8  16   LDA $18
07:AF38   8  16   STA $0018,X       ; Copy +$18.
07:AF3B   8  16   LDA $16
07:AF3D   8  16   STA $0016,X       ; Inherit the assembly byte.
07:AF40   8  16   LDA #$00
07:AF42   8  16   STA $0001,X       ; Start at main state zero.
07:AF45   8  16   PLA
07:AF46   8  16   STA $000B,X       ; Store the saved subtype, zero or two.
07:AF49   8  16   PHA               ; Re-push it for the balanced return.
07:AF4A   8  16   TYA
07:AF4B   8  16   LSR A
07:AF4C   8  16   LSR A
07:AF4D   8  16   STA $0035,X       ; Divide the incoming port offset by four to make pair index zero or one.
07:AF50   8  16   LDA $11
07:AF52   8  16   BIT #$40
07:AF54   8  16   REP #$20
07:AF56  16  16   BEQ $07:AF5E      ; A clear horizontal bit uses the first two displacement pairs.
07:AF58  16  16   TYA
07:AF59  16  16   CLC
07:AF5A  16  16   ADC #$0008        ; A set bit skips eight bytes to the other wall's two pairs.
07:AF5D  16  16   TAY
07:AF5E  16  16   LDA $05
07:AF60  16  16   CLC
07:AF61  16  16   ADC $BD65,Y       ; Add the signed horizontal displacement.
07:AF64  16  16   STA $0005,X       ; Write only integer X.
07:AF67  16  16   LDA $08
07:AF69  16  16   CLC
07:AF6A  16  16   ADC $BD67,Y       ; Add the signed vertical displacement.
07:AF6D  16  16   STA $0008,X       ; Write only integer Y.
07:AF70  16  16   TDC
07:AF71  16  16   STA $003E,X       ; Save the parent's direct page in the child.
07:AF74  16  16   SEP #$30          ; Normalize widths after the M16 success path or M8 allocation failure.
07:AF76   8   8   PLA               ; Pop the saved argument.
07:AF77   8   8   RTS
```

### 07:AF78

Create a wall follower at the body center.

```asm
; Source    M   X   Instruction       Interpretation
07:AF78   8   8   SEP #$20
07:AF7A   8   8   REP #$10
07:AF7C   8  16   JSL $02D8DE       ; Search the same eight-record pool.
07:AF80   8  16   BNE $07:AFB7      ; Allocation failure skips creation and restores byte indexes.
07:AF82   8  16   INC $0000,X       ; Activate the new record.
07:AF85   8  16   LDA #$06
07:AF87   8  16   STA $000A,X       ; Set projectile ID six.
07:AF8A   8  16   LDA $11
07:AF8C   8  16   STA $0011,X       ; Copy the orientation.
07:AF8F   8  16   LDA $18
07:AF91   8  16   STA $0018,X       ; Copy +$18.
07:AF94   8  16   LDA $16
07:AF96   8  16   STA $0016,X       ; Copy the assembly.
07:AF99   8  16   LDA #$00
07:AF9B   8  16   STA $0001,X       ; Clear main state.
07:AF9E   8  16   LDA #$04
07:AFA0   8  16   STA $000B,X       ; Set subtype four.
07:AFA3   8  16   TYA
07:AFA4   8  16   STA $0035,X       ; Here Y already contains the pair index.
07:AFA7   8  16   REP #$20
07:AFA9  16  16   LDA $05
07:AFAB  16  16   STA $0005,X       ; Start at the body's integer X.
07:AFAE  16  16   LDA $08
07:AFB0  16  16   STA $0008,X       ; Copy integer Y.
07:AFB3  16  16   TDC
07:AFB4  16  16   STA $003E,X       ; Store D as the parent pointer.
07:AFB7  16  16   SEP #$30          ; Normalize widths after either allocation result.
07:AFB9   8   8   RTS
```

### 02:D8DE

Search only the projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318        ; Start with record $1318.
02:D8E3  16  16   LDA $0000,X       ; Test the first word, so both status and main routine must be zero.
02:D8E6  16  16   BEQ $02:D8F8      ; Only an empty word reaches the success tail.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Advance by $40 bytes.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Stop at $1518 exclusive, after eight records.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Report failure with Z clear.
02:D8F7   8  16   RTL
```

### 02:D8F8

Return a usable slot with X still a word.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Initialize the slot's receiver byte to three.
02:D8FF   8  16   SEP #$22          ; Set Z and select byte data without narrowing the slot index.
02:D901   8  16   RTL
```

### 80:DC59

Select active projectile records.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; Start at $1318.
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30          ; Select byte widths for each slot.
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; Skip empty status.
80:DC65   8   8   JSR $DCA9         ; Dispatch the occupied record.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A nonzero pool flag moves to the alternate scan.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Add the record stride.
80:DC73  16   8   CMP #$1518
80:DC76  16   8   BCC $80:DC5E      ; Continue below the exclusive limit of $1518.
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DCA9

Save the previous integer position and select projectile ID six.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Save X.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Save Y.
80:DCB3  16   8   SEP #$20
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear bit 7 of the previous draw result.
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A             ; Double the projectile ID.
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Use the word directory at $80:F8D8.
```

### 80:F957

Projectile veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F957   8   8   JSL $13D2AC       ; Dispatch ID $06 through bank $13.
80:F95B   8   8   RTS
```

### 13:D2AC

Dispatch projectile main state.

```asm
; Source    M   X   Instruction       Interpretation
13:D2AC   8   8   LDX $01
13:D2AE   8   8   JSR ($D2B2,X)     ; Use the even byte in +$01 for the six-word directory.
13:D2B1   8   8   RTL
```

### 13:D2BE

Initialize the common projectile fields.

```asm
; Source    M   X   Instruction       Interpretation
13:D2BE   8   8   LDA #$01
13:D2C0   8   8   STA $27           ; Start with one HP.
13:D2C2   8   8   STZ $30           ; Clear the contact gate.
13:D2C4   8   8   LDA #$04
13:D2C6   8   8   STA $12           ; Set +$12 to four.
13:D2C8   8   8   LDX $0B
13:D2CA   8   8   JSR ($D2DF,X)     ; The body already supplied an even subtype for the three-word directory.
13:D2CD   8   8   LDA #$02
13:D2CF   8   8   STA $01           ; Select active main state two.
13:D2D1   8   8   REP #$20
13:D2D3  16   8   STZ $1A           ; Clear both speed words in order.
13:D2D5  16   8   STZ $1C
13:D2D7  16   8   LDA #$D1B3
13:D2DA  16   8   STA $20           ; Install box $06:D1B3.
13:D2DC  16   8   SEP #$20
13:D2DE   8   8   RTS
```

### 13:D2E5

Ordinary horizontal subtype.

```asm
; Source    M   X   Instruction       Interpretation
13:D2E5   8   8   LDA #$04
13:D2E7   8   8   STA $26           ; Set contact damage to four.
13:D2E9   8   8   LDA #$04
13:D2EB   8   8   STA $39           ; Assign four impacts.
13:D2ED   8   8   LDA #$05
13:D2EF   8   8   JSL $04B967       ; Begin selector five.
13:D2F3   8   8   STZ $02           ; Select horizontal waiting.
13:D2F5   8   8   RTS
```

### 13:D2F6

Charged horizontal subtype.

```asm
; Source    M   X   Instruction       Interpretation
13:D2F6   8   8   LDA #$04
13:D2F8   8   8   STA $26           ; Begin at contact damage four.
13:D2FA   8   8   LDA #$30
13:D2FC   8   8   STA $37           ; Seed the child's own 48-update timer.
13:D2FE   8   8   LDA #$04
13:D300   8   8   STA $39           ; Allow four contacts in total.
13:D302   8   8   LDA #$05
13:D304   8   8   JSL $04B967       ; Begin selector five.
13:D308   8   8   LDA #$02
13:D30A   8   8   STA $02           ; Select charged waiting.
13:D30C   8   8   RTS
```

### 13:D30D

Wall-following subtype.

```asm
; Source    M   X   Instruction       Interpretation
13:D30D   8   8   LDA #$04
13:D30F   8   8   STA $26           ; Set contact damage to four.
13:D311   8   8   LDA #$05
13:D313   8   8   JSL $04B967       ; Begin selector five.
13:D317   8   8   LDA #$04
13:D319   8   8   STA $02           ; Select wall following without a ricochet counter.
13:D31B   8   8   RTS
```

### 13:D33E

Gate an orb on owner status only while its nested state is zero.

```asm
; Source    M   X   Instruction       Interpretation
13:D33E   8   8   LDA $03
13:D340   8   8   BNE $13:D352      ; Once armed, flying or fading, skip parent dereference.
13:D342   8   8   REP #$10
13:D344   8  16   LDX $3E           ; Read the raw owner address as a word index.
13:D346   8  16   LDA $0000,X
13:D349   8  16   BEQ $13:D370      ; Cancel on zero owner status.
13:D34B   8  16   LDA $0001,X
13:D34E   8  16   CMP #$04
13:D350   8  16   BEQ $13:D370      ; Cancel on body routine four. This path tests neither its ID nor a generation number.
13:D352   8  16   SEP #$10          ; Normalize both the attached and detached paths to byte indexes.
13:D354   8   8   LDA $02
13:D356   8   8   CMP #$06
13:D358   8   8   BEQ $13:D362      ; Phase six bypasses the ordinary draw-window gate.
13:D35A   8   8   JSL $02D636       ; Check visibility before movement.
13:D35E   8   8   LDA $0E
13:D360   8   8   BEQ $13:D370      ; A zero draw byte retires without entering the action.
13:D362   8   8   LDX $02
13:D364   8   8   JSR ($D379,X)     ; Dispatch the current projectile action.
13:D367   8   8   JSL $04CB31       ; Run the player contact helper even after an action that queued retirement.
13:D36B   8   8   JSL $04B94A       ; Advance animation after that helper.
13:D36F   8   8   RTS
```

### 13:D370

Queue retirement after an invalid parent or failed draw check.

```asm
; Source    M   X   Instruction       Interpretation
13:D370   8  16   SEP #$10          ; Both missing-owner and failed-window paths select byte indexes here.
13:D372   8   8   LDA #$04
13:D374   8   8   STA $01           ; Select retirement.
13:D376   8   8   STA $02           ; Mark substate four.
13:D378   8   8   RTS
```

### 13:D381

Retire a projectile on the following dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:D381   8   8   LDA $02
13:D383   8   8   BNE $13:D385      ; A taken branch and fallthrough both reach the same instruction.
13:D385   8   8   JSL $02D933       ; Release the projectile slot.
13:D389   8   8   RTS
```

### 13:D38A

Dispatch an ordinary orb's nested state.

```asm
; Source    M   X   Instruction       Interpretation
13:D38A   8   8   LDX $03
13:D38C   8   8   JSR ($D390,X)     ; The three entries select waiting, armed and moving.
13:D38F   8   8   RTS
```

### 13:D396

Wait for ordinary horizontal release.

```asm
; Source    M   X   Instruction       Interpretation
13:D396   8   8   REP #$10
13:D398   8  16   LDX $3E
13:D39A   8  16   LDA $0035,X       ; Read owner +$35.
13:D39D   8  16   SEP #$10
13:D39F   8   8   LSR A
13:D3A0   8   8   LSR A             ; After two shifts only the stage remains.
13:D3A1   8   8   CMP #$02
13:D3A3   8   8   BNE $13:D3A9      ; Require stage two.
13:D3A5   8   8   LDA #$02
13:D3A7   8   8   STA $03           ; Arm for the next dispatch. This write also ends future owner validation.
13:D3A9   8   8   RTS
```

### 13:D3AA

Choose the sign of ordinary launch speed.

```asm
; Source    M   X   Instruction       Interpretation
13:D3AA   8   8   LDA $11
13:D3AC   8   8   BIT #$40
13:D3AE   8   8   REP #$20
13:D3B0  16   8   BEQ $13:D3B7      ; Bit 6 clear selects -768 native subpixels per update.
13:D3B2  16   8   LDA #$0300
13:D3B5  16   8   BRA $13:D3BA      ; A set bit takes the +768 value to the shared store.
```

### 13:D3B7

Finish horizontal launch without displacement.

```asm
; Source    M   X   Instruction       Interpretation
13:D3B7  16   8   LDA #$FD00
13:D3BA  16   8   STA $1A           ; Publish the X word.
13:D3BC  16   8   STZ $1C           ; Clear Y velocity.
13:D3BE  16   8   SEP #$20
13:D3C0   8   8   LDA #$06
13:D3C2   8   8   JSL $04B967       ; Begin selector six.
13:D3C6   8   8   LDA #$04
13:D3C8   8   8   STA $03           ; Select the moving nested state.
13:D3CA   8   8   RTS
```

### 13:D3CB

Ordinary contact gives the vertical bits priority.

```asm
; Source    M   X   Instruction       Interpretation
13:D3CB   8   8   JSL $02D78E       ; Integrate the current velocity.
13:D3CF   8   8   JSL $04C0F7       ; Refresh the terrain result.
13:D3D3   8   8   LDA $2B
13:D3D5   8   8   AND #$7F
13:D3D7   8   8   BEQ $13:D40A      ; Ignore contacts with no low-seven-bit result.
13:D3D9   8   8   BIT #$0C
13:D3DB   8   8   BEQ $13:D3E9      ; If neither bit 2 nor bit 3 is set, take the horizontal branch.
13:D3DD   8   8   REP #$20
13:D3DF  16   8   LDA $1C
13:D3E1  16   8   EOR #$FFFF
13:D3E4  16   8   INC A
13:D3E5  16   8   STA $1C           ; Otherwise negate the Y word, even if a side bit was also present.
13:D3E7  16   8   BRA $13:D3FE      ; Go directly to the shared budget decrement.
```

### 13:D3E9

Allow table deflection only while all four contacts remain.

```asm
; Source    M   X   Instruction       Interpretation
13:D3E9   8   8   LDA $39
13:D3EB   8   8   CMP #$04
13:D3ED   8   8   BNE $13:D3F4      ; Later side impacts simply negate X.
13:D3EF   8   8   JSR $D4EF         ; First side contact uses the signed half-plus-component helper.
13:D3F2   8   8   BRA $13:D3FE      ; This return is in M8, unlike the two word-negation paths.
```

### 13:D3F4

Spend one contact per admitted collision.

```asm
; Source    M   X   Instruction       Interpretation
13:D3F4   8   8   REP #$20
13:D3F6  16   8   LDA $1A
13:D3F8  16   8   EOR #$FFFF
13:D3FB  16   8   INC A
13:D3FC  16   8   STA $1A           ; Store the negated horizontal velocity on subsequent side contacts.
13:D3FE  16   8   SEP #$20          ; Both word negations and the M8 table path join at this unconditional byte-mode reset.
13:D400   8   8   DEC $39           ; Decrease the remaining budget once.
13:D402   8   8   BNE $13:D40A      ; Keep flying if any contacts remain.
13:D404   8   8   LDA #$04
13:D406   8   8   STA $01           ; Select retirement on the fourth contact.
13:D408   8   8   STA $02           ; Mark the retiring action.
13:D40A   8   8   RTS
```

### 13:D40B

Dispatch a charged projectile.

```asm
; Source    M   X   Instruction       Interpretation
13:D40B   8   8   LDX $03
13:D40D   8   8   JSR ($D411,X)     ; The two entries select charge handling or powered flight.
13:D410   8   8   RTS
```

### 13:D415

Test release before decrementing the child's independent timer.

```asm
; Source    M   X   Instruction       Interpretation
13:D415   8   8   REP #$10
13:D417   8  16   LDX $3E
13:D419   8  16   LDA $0035,X       ; Read the owner's packed stage.
13:D41C   8  16   SEP #$10
13:D41E   8   8   LSR A
13:D41F   8   8   LSR A
13:D420   8   8   CMP #$03
13:D422   8   8   BNE $13:D454      ; Wait until the shifted value equals three.
13:D424   8   8   LDA $37
13:D426   8   8   BEQ $13:D42F      ; A zero local timer allows full power.
13:D428   8   8   STZ $02           ; A nonzero timer downgrades to ordinary horizontal action.
13:D42A   8   8   LDA #$02
13:D42C   8   8   STA $03           ; Enter its armed state. Even a timer of one downgrades if the owner is already in stage three.
13:D42E   8   8   RTS
```

### 13:D42F

Set the charged launch sign.

```asm
; Source    M   X   Instruction       Interpretation
13:D42F   8   8   LDA $11
13:D431   8   8   BIT #$40
13:D433   8   8   REP #$20
13:D435  16   8   BEQ $13:D43C      ; A clear horizontal bit selects -1280.
13:D437  16   8   LDA #$0500
13:D43A  16   8   BRA $13:D43F      ; A set bit supplies +1280.
```

### 13:D43C

Commit full power without moving on this dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:D43C  16   8   LDA #$FB00
13:D43F  16   8   STA $1A           ; Store the signed X component.
13:D441  16   8   STZ $1C           ; Clear Y velocity.
13:D443  16   8   SEP #$20
13:D445   8   8   LDA #$08
13:D447   8   8   JSL $04B967       ; Install selector eight.
13:D44B   8   8   LDA #$08
13:D44D   8   8   STA $26           ; Double contact damage from four to eight.
13:D44F   8   8   LDA #$02
13:D451   8   8   STA $03           ; Select powered flight.
13:D453   8   8   RTS
```

### 13:D454

Count down while the owner has not reached stage three.

```asm
; Source    M   X   Instruction       Interpretation
13:D454   8   8   LDA $37
13:D456   8   8   BEQ $13:D464      ; A zero timer tests the old pose marker instead.
13:D458   8   8   DEC $37           ; Decrement only on this waiting path.
13:D45A   8   8   BNE $13:D46E      ; Return while the timer remains nonzero.
13:D45C   8   8   LDA #$07
13:D45E   8   8   JSL $04B967       ; On expiry select animation seven.
13:D462   8   8   BRA $13:D46E      ; Do not test the marker on the same dispatch.
```

### 13:D464

Use the pose marker after charging.

```asm
; Source    M   X   Instruction       Interpretation
13:D464   8   8   LDA $0F
13:D466   8   8   BPL $13:D46E      ; A nonnegative marker leaves the selector unchanged.
13:D468   8   8   LDA #$08
13:D46A   8   8   JSL $04B967       ; A set high bit requests selector eight.
13:D46E   8   8   RTS
```

### 13:D46F

The powered first contact bypasses the ordinary vertical-priority test.

```asm
; Source    M   X   Instruction       Interpretation
13:D46F   8   8   JSL $02D78E       ; Apply motion first.
13:D473   8   8   JSL $04C0F7       ; Run the terrain service.
13:D477   8   8   LDA $2B
13:D479   8   8   AND #$7F
13:D47B   8   8   BEQ $13:D48B      ; Any nonzero low-seven-bit collision proceeds. No bit-$0C exception appears here.
13:D47D   8   8   JSR $D4EF         ; Compute the ordinary deflection.
13:D480   8   8   JSR $D52D         ; Add the same direction pair again for the stronger bounce.
13:D483   8   8   DEC $39           ; Spend the first of four impacts.
13:D485   8   8   STZ $02           ; Switch to ordinary action zero, without reducing contact damage.
13:D487   8   8   LDA #$04
13:D489   8   8   STA $03           ; Resume at its moving state, skipping ordinary launch and waiting.
13:D48B   8   8   RTS
```

### 13:D4EF

Pick the deflection row from the incoming word sign.

```asm
; Source    M   X   Instruction       Interpretation
13:D4EF   8   8   REP #$20
13:D4F1  16   8   LDA $1A           ; Read the complete incoming X speed.
13:D4F3  16   8   SEP #$20
13:D4F5   8   8   BMI $13:D4FE      ; BMI still sees bit 15 from the word load because SEP changed only M.
13:D4F7   8   8   LDX $35
13:D4F9   8   8   LDA $D1C7,X       ; For nonnegative X choose indices zero and one by the orb's pair bit.
13:D4FC   8   8   BRA $13:D507      ; Join with the direction byte in A.
```

### 13:D4FE

Build each component as its signed arithmetic half plus itself.

```asm
; Source    M   X   Instruction       Interpretation
13:D4FE   8   8   LDA $35
13:D500   8   8   CLC
13:D501   8   8   ADC #$02          ; Negative incoming X selects pair indices two and three.
13:D503   8   8   TAX
13:D504   8   8   LDA $D1C7,X       ; Read direction index from $06:D1C7.
13:D507   8   8   STA $38           ; Cache it for the optional second addition.
13:D509   8   8   ASL A
13:D50A   8   8   ASL A             ; Multiply the index by four for two signed words.
13:D50B   8   8   TAX
13:D50C   8   8   REP #$20
13:D50E  16   8   LDA $E18E,X       ; Read the signed X component.
13:D511  16   8   CLC
13:D512  16   8   BPL $13:D515      ; Keep carry clear if the component is nonnegative.
13:D514  16   8   SEC               ; Set carry for a negative component.
13:D515  16   8   ROR A             ; Rotate in the sign bit. Negative odd halves round down.
13:D516  16   8   CLC
13:D517  16   8   ADC $E18E,X       ; Add the original component, with carry first cleared.
13:D51A  16   8   STA $1A           ; The signed X result is -686 or +685 subpixels per update.
13:D51C  16   8   LDA $E190,X       ; Read native Y.
13:D51F  16   8   CLC
13:D520  16   8   BPL $13:D523      ; Skip setting carry for a positive component.
13:D522  16   8   SEC
13:D523  16   8   ROR A             ; Repeat the arithmetic half on Y.
13:D524  16   8   CLC
13:D525  16   8   ADC $E190,X
13:D528  16   8   STA $1C           ; Store +342 or -342, before any screen-space conversion.
13:D52A  16   8   SEP #$20
13:D52C   8   8   RTS
```

### 13:D52D

Add one further pair for a powered first impact.

```asm
; Source    M   X   Instruction       Interpretation
13:D52D   8   8   LDA $38           ; Reuse the previously selected direction index.
13:D52F   8   8   ASL A
13:D530   8   8   ASL A
13:D531   8   8   TAX
13:D532   8   8   REP #$20
13:D534  16   8   LDA $E18E,X       ; Fetch the same X word.
13:D537  16   8   CLC
13:D538  16   8   ADC $1A
13:D53A  16   8   STA $1A           ; Powered X becomes -1143 or +1142.
13:D53C  16   8   LDA $E190,X       ; Fetch the same Y word.
13:D53F  16   8   CLC
13:D540  16   8   ADC $1C
13:D542  16   8   STA $1C           ; Powered native Y becomes +570 or -570.
13:D544  16   8   SEP #$20
13:D546   8   8   RTS
```

### 13:D48C

Dispatch a wall follower.

```asm
; Source    M   X   Instruction       Interpretation
13:D48C   8   8   LDX $03
13:D48E   8   8   JSR ($D492,X)     ; Two words select attachment or detached travel.
13:D491   8   8   RTS
```

### 13:D496

Release a wall follower when the owner's stage reaches two.

```asm
; Source    M   X   Instruction       Interpretation
13:D496   8   8   REP #$10
13:D498   8  16   LDX $3E
13:D49A   8  16   LDA $0035,X       ; Read the owner's stage and flags.
13:D49D   8  16   LSR A
13:D49E   8  16   LSR A
13:D49F   8  16   CMP #$02
13:D4A1   8  16   BNE $13:D4B0      ; Require stage two after shifting twice.
13:D4A3   8  16   JSR $D547         ; Select vertical velocity from the pair index.
13:D4A6   8  16   LDA #$06
13:D4A8   8  16   JSL $04B967       ; Begin selector six.
13:D4AC   8  16   LDA #$02
13:D4AE   8  16   STA $03           ; Mark detached flight.
13:D4B0   8  16   SEP #$10          ; Return to byte indexes.
13:D4B2   8   8   RTS
```

### 13:D547

Set the first follower's downward velocity.

```asm
; Source    M   X   Instruction       Interpretation
13:D547   8  16   LDA $35
13:D549   8  16   REP #$20
13:D54B  16  16   BNE $13:D552      ; A nonzero pair index selects upward travel.
13:D54D  16  16   LDA #$FD00
13:D550  16  16   BRA $13:D555      ; The first orb uses native Y of -768.
```

### 13:D552

Apply the follower speed.

```asm
; Source    M   X   Instruction       Interpretation
13:D552  16  16   LDA #$0300
13:D555  16  16   STA $1C           ; Write native Y of +768 or -768. The displacement service subtracts this value.
13:D557  16  16   STZ $1A           ; Clear X velocity.
13:D559  16  16   SEP #$20
13:D55B   8  16   RTS
```

### 13:D4B3

Move before sampling the wall.

```asm
; Source    M   X   Instruction       Interpretation
13:D4B3   8   8   JSL $02D78E       ; Integrate velocity.
13:D4B7   8   8   JSR $D55C         ; Test the forward and support cells.
13:D4BA   8   8   BEQ $13:D4C4      ; Continue while the helper returns zero.
13:D4BC   8   8   LDA #$06
13:D4BE   8   8   STA $02           ; Switch to fading.
13:D4C0   8   8   LDA #$30
13:D4C2   8   8   STA $37           ; Seed 48 ticks without decrementing here.
13:D4C4   8   8   RTS
```

### 13:D55C

Check forward clearance and side support.

```asm
; Source    M   X   Instruction       Interpretation
13:D55C   8   8   LDX #$09
13:D55E   8   8   LDA $35
13:D560   8   8   BEQ $13:D564      ; Pair zero retains +9, pair one uses -9.
13:D562   8   8   LDX #$F7
13:D564   8   8   STX $2A           ; Set the vertical probe.
13:D566   8   8   STZ $29           ; Test straight ahead first.
13:D568   8   8   JSL $04BE4F       ; Read the explicit offset cell.
13:D56C   8   8   AND #$7F
13:D56E   8   8   BNE $13:D587      ; A nonzero material below bit 7 starts fading.
13:D570   8   8   LDX #$0B
13:D572   8   8   LDA $11
13:D574   8   8   BIT #$40
13:D576   8   8   BEQ $13:D57A      ; Bit 6 clear keeps +11. Otherwise use -11.
13:D578   8   8   LDX #$F5
13:D57A   8   8   STX $29           ; Change only the X probe.
13:D57C   8   8   JSL $04BE4F       ; Look for support at the same Y.
13:D580   8   8   AND #$7F
13:D582   8   8   BEQ $13:D587      ; Missing support also starts fading.
13:D584   8   8   LDA #$00          ; Return zero on continuous support.
13:D586   8   8   RTS
```

### 13:D587

Signal loss of the wall path.

```asm
; Source    M   X   Instruction       Interpretation
13:D587   8   8   LDA #$01          ; A forward obstruction or lost support returns one.
13:D589   8   8   RTS
```

### 13:D4C5

Thin out draw requests during a stationary fade.

```asm
; Source    M   X   Instruction       Interpretation
13:D4C5   8   8   LDA $37
13:D4C7   8   8   BEQ $13:D4E8      ; Zero queues retirement on the subsequent update.
13:D4C9   8   8   CMP #$20
13:D4CB   8   8   BPL $13:D4D7      ; Counts 48 through 32 take the parity test.
13:D4CD   8   8   CMP #$10
13:D4CF   8   8   BPL $13:D4DD      ; Counts 31 through 16 take the low-two-bit test.
13:D4D1   8   8   AND #$07
13:D4D3   8   8   BNE $13:D4E5      ; Below 16, only eight passes the positive multiple-of-eight test.
13:D4D5   8   8   BRA $13:D4E1      ; Join the draw submission.
```

### 13:D4D7

Early fade.

```asm
; Source    M   X   Instruction       Interpretation
13:D4D7   8   8   AND #$01
13:D4D9   8   8   BNE $13:D4E5      ; Skip odd counts.
13:D4DB   8   8   BRA $13:D4E1      ; Submit even counts, including 48 and 32.
```

### 13:D4DD

Middle fade and shared decrement.

```asm
; Source    M   X   Instruction       Interpretation
13:D4DD   8   8   AND #$03
13:D4DF   8   8   BNE $13:D4E5      ; Skip counts that are not multiples of four.
13:D4E1   8   8   JSL $02D636       ; The three paths together offer 14 draw-window calls across 48 decrements.
13:D4E5   8   8   DEC $37           ; Decrement even when the display call was skipped.
13:D4E7   8   8   RTS
```

### 13:D4E8

Finish the fade.

```asm
; Source    M   X   Instruction       Interpretation
13:D4E8   8   8   LDA #$04
13:D4EA   8   8   STA $01           ; Queue retirement one dispatch after the timer became zero.
13:D4EC   8   8   STA $02           ; Set the retiring action.
13:D4EE   8   8   RTS
```

### 00:8036

Startup evidence for the table bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Narrow registers after the copy loop.
00:8038   8   8   LDA #$06          ; Load the data-bank number.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DBR $06. This alone does not prove preservation by every caller.
```

### 80:D9B1

Select the projectile scan before body dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D9B1   8   8   LDA $1F26
80:D9B4   8   8   BEQ $80:D9BB      ; A zero pool flag selects the normal projectile pass.
80:D9B6   8   8   JSR $DC7B         ; A nonzero flag selects the alternate pass.
80:D9B9   8   8   BRA $80:D9BE      ; Join after either pass.
```

### 80:D9BB

Ordinary projectile loop precedes the body loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D9BB   8   8   JSR $DC59         ; Visit the projectile pool before the owner can allocate its next pair.
80:D9BE   8   8   LDX $1F28
80:D9C1   8   8   BEQ $80:D9C8      ; Check the intervening pool's gate.
80:D9C3   8   8   JSR $DAC2         ; Run its alternate path.
80:D9C6   8   8   BRA $80:D9CB      ; Continue to the body gate.
```

### 80:D9C8

Select the owner pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D9C8   8   8   JSR $DAA0         ; Run the intervening ordinary pool.
80:D9CB   8   8   LDA $1F27
80:D9CE   8   8   BEQ $80:D9D5      ; Zero selects the standard body loop.
80:D9D0   8   8   JSR $DCE2         ; Otherwise use its alternate path.
80:D9D3   8   8   BRA $80:D9D8      ; Bypass the standard pass.
```

### 80:D9D5

Advance body records after their projectiles.

```asm
; Source    M   X   Instruction       Interpretation
80:D9D5   8   8   JSR $DCC0         ; On this path the first ordinary orb dispatch after allocation belongs to the next pass.
```

### 02:D917

Release the enemy and its optional event occupancy byte.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10
02:D91B   8  16   LDX $0C           ; Read the body event link as a word.
02:D91D   8  16   BEQ $02:D928      ; Skip the linked clear if null.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Temporarily select WRAM bank $7E.
02:D924   8  16   STZ $0000,X       ; Clear the linked byte.
02:D927   8  16   PLB               ; Restore the incoming data bank.
02:D928   8  16   REP #$20
02:D92A  16  16   STZ $00           ; Clear status and main routine.
02:D92C  16  16   STZ $02           ; Clear action and nested state.
02:D92E  16  16   STZ $0E           ; Clear the draw and marker bytes.
02:D930  16  16   SEP #$20          ; Narrow data only. X remains 16-bit on return.
02:D932   8  16   RTL
```

### 07:AD80

Return from body cleanup with a wide index.

```asm
; Source    M   X   Instruction       Interpretation
07:AD80   8  16   RTS               ; No index-sensitive instruction intervenes before the outer return.
```

### 02:D933

Release a projectile instead of clearing a body event link.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear the exact word tested by the next reservation scan.
02:D937  16   8   STZ $02           ; Clear both action and nested state. A reused projectile will wait for its owner.
02:D939  16   8   STZ $0E           ; Clear the draw and marker bytes.
02:D93B  16   8   STZ $2C           ; Clear the word at +$2C. The position fractions are untouched.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 02:DE59

Confirm the boundary of the linked receiver path.

```asm
; Source    M   X   Instruction       Interpretation
02:DE59   8   8   STZ $27           ; A separate special branch starts its lethal cleanup here.
02:DE5B   8   8   LDA #$04
02:DE5D   8   8   STA $01           ; Select retirement.
02:DE5F   8   8   STZ $02           ; Request the effects variant.
02:DE61   8   8   BRA $02:DE88      ; The byte at $02:DE62 is this branch's displacement. The link check starts at the following instruction.
```

### 04:A53A

Distinguish player selection four from weapon column eight on the ordinary path.

```asm
; Source    M   X   Instruction       Interpretation
04:A53A   8  16   LDA $33           ; The player's +$33 is the absolute byte at $0A0B.
04:A53C   8  16   LSR A             ; Selection four becomes index two.
04:A53D   8  16   CLC
04:A53E   8  16   ADC $0004         ; With a zero ordinary-shot offset the index remains two.
04:A541   8  16   TAX
04:A542   8  16   LDA $B38B,X       ; The byte at $06:B38D is $08.
04:A545   8  16   BMI $04:A553      ; Skip invalid negative entries.
04:A547   8  16   STA $000A,Y       ; Store the resulting weapon ID in the allocated slot.
```

## Sources

- `docs/enemies/native/review/X3-WallCancer.md`
- `XSharp.Enemies.X3/Enemies/Functional/WallCancer.cs`
- `XSharp.Tests/X3WallCancerReviewTests.cs`
- `XSharp.Tests/X3EnemyVolleySlotTests.cs`
- `XSharp.Enemies.X3/X3EnemyDamage.cs`
- `XSharp.Enemies.X3/X3EnemyDamageData.g.cs`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/x3-parasitic-bomb/README.md`
- `XSharp/Engine/Entities/Weapons/X3ParasiticBombWeapon.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `docs/parity/native-code/x3/x3-hyper-charge.md`
- `XSharp.LevelSandbox/Assets/Levels/X3/03.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/06.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/07.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/09.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/12.xlevel`
- `docs/enemies/native/conversion-progress.json`
- `docs/parity/native-code/x3/x3-blast-hornet.md`
- `XSharp.Enemies.X3/Enemies/Functional/X3ProjectileSlots.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`

## Open questions

- Type-3 package records establish placement, not successful camera activation or allocation. Stage 4 also contains a different type-2 event with ID $0E, excluded from the 19. No emulator, project tests or frame comparisons were run.
- This static comparison covers the normal slot and impact paths. It does not verify the helper's choices on slopes, stage-specific terrain, exceptional status dispatches or the timing of slot reuse.
- The Parasitic Bomb README points to $02:DE62. On this ROM that byte is the branch displacement of $02:DE61. The conditional link path begins at $02:DE63. The partial coordinate write requires both status bit 6 clear and a nonzero linked draw byte. Whether normal play exposes this combination across a 256-pixel boundary is unverified.
- WallCancer.cs selects Anchor. X3ParasiticBombWeapon.TryAttach records both references and rounds the carrier origin to the target. In Carry, explicit movement is reserved for Seek or Roll. The native CPU can nevertheless re-copy linked coordinates during the body update. A forced change to one record would distinguish the mechanisms, not necessarily normal gameplay.
- WallCancer.SpawnPair returns after its first failed TryCreate, whereas each native volley site attempts the second allocation independently. A full unchanged pool rejects both attempts, so this control-flow difference alone does not imply a different projectile count. The slot test covers zero, one and two free records.
- Native waiting shots test the raw parent address for a nonzero status and main state other than four, with no explicit ID or generation check. WallCancerShot holds a typed EntityReference and checks owner liveness and exit state. No slot-reuse divergence has been established.
