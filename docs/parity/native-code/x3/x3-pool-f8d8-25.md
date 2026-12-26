# X3 — Neon Tiger ray and claw lifecycle in projectile slot $25

Static X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The $F8D8 projectile directory has no direct stage placement family. Neon Tiger allocates a ray or a claw in the first free one of eight $40-byte records. Each child spends one call initializing. The ray checks the defeat phase before translating and the camera after translating. The claw instead samples the low integer bytes of the parent position and offers contact only during marker bit 6. Its first clear marker after contact schedules removal. Both paths free their record on a subsequent dispatch of state $04. The parent has its own type 3 ID $56. The two parent placements have parameter zero at stage $08 index 107 (7632,1408) and stage $0C index 61 (2944,1152). The five volley attempts reuse one aim and consume their turn even on allocation failure. All 32 signed velocity pairs agree with the managed quadrant calculation.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Neon Tiger at D | +$03 | 1 | Volley step zero, two or four. The active claw action uses its own offsets. | `13:E04B`, `13:E062`, `13:E08D`, `13:E09A`, `13:E1FB` |
| Neon Tiger at D | +$0F | 1 | Body marker byte. Bit 6 permits the attack and bit 7 ends the current volley interval. | `13:E070`, `13:E090`, `08:AB72` |
| Neon Tiger at D | +$39 | 1 | Saved aim until the volley ends, then reused for a delay. | `13:E05A`, `13:E07C`, `13:E0A9` |
| Neon Tiger at D | +$3A | 1 | Descending shot index four through zero. | `13:E05E`, `13:E076`, `13:E094` |
| Neon Tiger at D | +$3B | 1 | Claw variant. Ground zero, aerial one. | `13:E02C`, `13:E193`, `13:E205`, `13:E40C` |
| Neon Tiger at D | +$3C | 1 | Ray angle before shifting left to pack it. | `13:E080`, `13:E424` |
| Neon Tiger at D | +$3D | 1 | Wall flag. Its low bit chooses the origin offset. | `13:E064`, `13:E09D`, `13:E427`, `13:E432` |
| Projectile at D | +$00 | 1 | Active status. The claw adds bit 6. | `13:E463`, `08:AB09`, `80:DC83`, `02:D935` |
| Projectile at D | +$01 | 1 | Lifecycle offset. A failed ray visibility test sets four without clearing the active word yet. | `08:AAB6`, `08:AACE`, `08:AB33`, `08:AB4D`, `08:AB94` |
| Projectile at D | +$02 | 2 | Two subordinate states cleared on initialization. | `08:AAD0`, `08:AAD2`, `02:D937` |
| Projectile at D | +$04 | 3 | Fraction, low integer X and page. The claw refreshes only +$05. | `13:E484`, `08:AB6B`, `02:D795`, `02:D7A2` |
| Projectile at D | +$07 | 3 | Fraction, low integer Y and page. The claw refreshes only +$08. | `13:E489`, `08:AB70`, `02:D7AB`, `02:D7BE` |
| Projectile at D | +$0A | 1 | Projectile ID $25 in the $F8D8 directory. | `13:E468`, `80:DCB9` |
| Projectile at D | +$0B | 1 | Ray angle shifted left plus wall bit, or unshifted claw subtype. | `13:E40E`, `13:E429`, `08:AAE3`, `08:AB17` |
| Projectile at D | +$0E | 1 | Ray visibility or temporary claw contact request. | `08:AB58`, `08:AB85`, `08:AB8B`, `02:D65F` |
| Projectile at D | +$11 | 1 | Flags computed from the parent once, including the initial facing bit. | `13:E476`, `13:E47D` |
| Projectile at D | +$16 | 1 | Parent selector plus one. | `13:E470`, `13:E473` |
| Projectile at D | +$18 | 1 | Byte copied directly from the parent. | `13:E46B`, `13:E46D` |
| Projectile at D | +$1A | 4 | Signed horizontal and upward velocity words, used by the ray. | `08:AAF0`, `08:AAF7`, `02:D793`, `02:D7A9` |
| Projectile at D | +$20 | 2 | Pointer to collision data in bank $06. | `08:AAFC`, `08:AB20` |
| Projectile at D | +$22 | 4 | Prior integer X and Y saved on the normal pass only. | `80:DCAD`, `80:DCB1` |
| Projectile at D | +$26 | 1 | Contact damage two for the ray or eight for the claw. | `08:AADB`, `08:AB11` |
| Projectile at D | +$27 | 1 | Health mirrors the corresponding contact damage at setup. | `08:AADD`, `08:AB13` |
| Projectile at D | +$28 | 1 | Receiver three on allocation, then two after either initializer. | `02:D8FC`, `08:AAE1`, `08:AB0D` |
| Projectile at D | +$30 | 1 | Predecremented countdown on the alternate response path. | `08:AB29` |
| Projectile at D | +$33 | 1 | Response byte. Bit 7 bypasses the countdown and low bits select the external routine. | `08:AB25`, `02:DB3F`, `02:DB46` |
| Projectile at D | +$38 | 2 | Owner direct page captured at allocation. Only the claw reads it in normal active work. | `13:E48D`, `08:AB66` |
| Projectile at D | +$3A | 1 | Copy of the owner marker for the current claw update. | `08:AB75`, `08:AB79` |
| Projectile at D | +$3B | 1 | Sticky record of at least one active marker, independent of whether contact caused damage. | `08:AB15`, `08:AB81`, `08:AB8E` |
| Projectile at D | +$3C | 1 | Form offset for both directories. Zero ray, two claw. | `13:E413`, `13:E42C`, `08:AAC7`, `08:AB3B` |
| Low WRAM | $1F26 | 1 | Switch between normal and restricted projectile passes. | `80:DC68`, `80:DC96` |
| Low WRAM | $1F54 | 1 | Published phase. Rays check for four before moving. | `08:AB44` |
| ROM bank $06 | $E18E | 128 | 32 signed word pairs. Double each component before integration. Managed coordinates invert the upward component. | `08:AAEB`, `08:AAF2` |
| ROM bank $06 | $ECC7 | 8 | Two signed (X,Y) origin pairs, (-48,8) on the floor and (-36,-8) on the wall. Facing bit 6 reverses X. | `13:E43C`, `13:E44C`, `13:E455` |
| ROM bank $06 | $ECDB | 5 | Signed angular corrections for the volley, read from index four down to zero. | `13:E078` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F922` | `F2 F9` | `80` | `80:F9F2` | `80:DCBD` | ID 25 selects the bank $80 word at 80F922. |
| `80:F9F3` | `B6 AA 08` | encoded | `08:AAB6` | `80:F9F2` | Three-byte controller address for ID 25 selects the bank $80 word at 80F922. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Normal projectile handler with position backup. |
| `80:DC8A` | `B3 DC` | `80` | `80:DCB3` | `80:DC89` | Restricted handler without backup. |
| `80:DC93` | `36 D6 02` | encoded | `02:D636` | `80:DC92` | Restricted queue check. |
| `13:E404` | `DE D8 02` | encoded | `02:D8DE` | `13:E403` | Claw slot request. |
| `13:E41C` | `DE D8 02` | encoded | `02:D8DE` | `13:E41B` | Ray slot request. |
| `13:E40A` | `61 E4` | `13` | `13:E461` | `13:E409` | Common initializer for claws. |
| `13:E422` | `61 E4` | `13` | `13:E461` | `13:E421` | Common initializer for rays. |
| `08:AABB` | `C7 AA` | `08` | `08:AAC7` | `08:AAB8` | Lifecycle offset 00. Initialize. |
| `08:AABD` | `3B AB` | `08` | `08:AB3B` | `08:AAB8` | Lifecycle offset 02. Run selected form. |
| `08:AABF` | `97 AB` | `08` | `08:AB97` | `08:AAB8` | Lifecycle offset 04. Free the record. |
| `08:AAC1` | `25 AB` | `08` | `08:AB25` | `08:AAB8` | Lifecycle offset 06. Test the shared response timer. |
| `08:AAC3` | `31 AB` | `08` | `08:AB31` | `08:AAB8` | Lifecycle offset 08. Restore active phase. |
| `08:AAC5` | `37 AB` | `08` | `08:AB37` | `08:AAB8` | Lifecycle offset 0A. Enter the external service. |
| `08:AAD5` | `D9 AA` | `08` | `08:AAD9` | `08:AAC9` | Initialization offset 00. Ray initializer. |
| `08:AAD7` | `07 AB` | `08` | `08:AB07` | `08:AAC9` | Initialization offset 02. Claw initializer. |
| `08:AB40` | `44 AB` | `08` | `08:AB44` | `08:AB3D` | Active form offset 00. Move a ray. |
| `08:AB42` | `64 AB` | `08` | `08:AB64` | `08:AB3D` | Active form offset 02. Sample the parent for a claw. |
| `08:AB03` | `67 B9 04` | encoded | `04:B967` | `08:AB02` | Initial ray sequence selection. |
| `08:AB2E` | `3F DB 02` | encoded | `02:DB3F` | `08:AB2D` | Shared response selector. |
| `08:AB38` | `F6 DD 02` | encoded | `02:DDF6` | `08:AB37` | Shared phase-ten service. |
| `08:AB51` | `8E D7 02` | encoded | `02:D78E` | `08:AB50` | Translate ray. |
| `08:AB55` | `36 D6 02` | encoded | `02:D636` | `08:AB54` | Check ray camera bounds. |
| `08:AB5D` | `31 CB 04` | encoded | `04:CB31` | `08:AB5C` | Ray contact. |
| `08:AB61` | `4A B9 04` | encoded | `04:B94A` | `08:AB60` | Advance ray sequence. |
| `08:AB88` | `31 CB 04` | encoded | `04:CB31` | `08:AB87` | Claw contact. |
| `08:AB98` | `33 D9 02` | encoded | `02:D933` | `08:AB97` | Free projectile record. |
| `08:AAFA` | `9A EF` | `06` | `06:EF9A` | `08:AAF9` | Immediate ray collision descriptor in DBR $06. |
| `06:EF96` | `A4 EF` | `06` | `06:EFA4` | `08:AB1D` | Claw collision descriptor offset 00. Ground claw. |
| `06:EF98` | `AE EF` | `06` | `06:EFAE` | `08:AB1D` | Claw collision descriptor offset 02. Aerial claw. |
| `02:D66C` | `8F D6` | `02` | `02:D68F` | `02:D669` | Queue offset 00. Queue service. |
| `02:D66E` | `A4 D6` | `02` | `02:D6A4` | `02:D669` | Queue offset 02. Queue service. |
| `02:D670` | `B9 D6` | `02` | `02:D6B9` | `02:D669` | Queue offset 04. Queue service. |
| `02:D672` | `CE D6` | `02` | `02:D6CE` | `02:D669` | Queue offset 06. Queue service. |
| `02:D674` | `E3 D6` | `02` | `02:D6E3` | `02:D669` | Queue offset 08. Queue service. |
| `02:D676` | `7A D6` | `02` | `02:D67A` | `02:D669` | Queue offset 0A. Queue service. |
| `02:DB5A` | `36 D6 02` | encoded | `02:D636` | `02:DB59` | Optional camera and queue path. |
| `02:DB5E` | `8A D5 02` | encoded | `02:D58A` | `02:DB5D` | Additional bounds check. |
| `02:DB6C` | `76 DB` | `02` | `02:DB76` | `02:DB50` | Shared response offset 00. Response selector 1. |
| `02:DB6E` | `83 DC` | `02` | `02:DC83` | `02:DB50` | Shared response offset 02. Response selector 2. |
| `02:DB70` | `0A DD` | `02` | `02:DD0A` | `02:DB50` | Shared response offset 04. Response selector 3. |
| `02:DB72` | `20 DD` | `02` | `02:DD20` | `02:DB50` | Shared response offset 06. Response selector 4. |
| `02:DB74` | `4F DD` | `02` | `02:DD4F` | `02:DB50` | Shared response offset 08. Response selector 5. |
| `13:E050` | `56 E0` | `13` | `13:E056` | `13:E04D` | Volley step offset 00. Aim once. |
| `13:E052` | `70 E0` | `13` | `13:E070` | `13:E04D` | Volley step offset 02. Wait for the marker. |
| `13:E054` | `90 E0` | `13` | `13:E090` | `13:E04D` | Volley step offset 04. Wait for completion. |
| `13:E02F` | `01 E4` | `13` | `13:E401` | `13:E02E` | Ground claw request. |
| `13:E196` | `01 E4` | `13` | `13:E401` | `13:E195` | Charge claw request. |
| `13:E208` | `01 E4` | `13` | `13:E401` | `13:E207` | Aerial claw request. |
| `13:E083` | `19 E4` | `13` | `13:E419` | `13:E082` | Volley request. |
| `13:E057` | `08 D3 04` | encoded | `04:D308` | `13:E056` | Initial volley aim. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DC59

Walk the eight projectile records in the normal pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318        ; Set D to the first projectile record.
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; Skip a zero status byte.
80:DC65   8   8   JSR $DCA9         ; Save the current integer coordinates and run the indexed controller.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A mode change switches to the other loop at the current record boundary.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Advance by $40 up to but excluding $1518.
80:DC73  16   8   CMP #$1518
80:DC76  16   8   BCC $80:DC5E
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DC7B

Handle negative status bytes during the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96      ; Skip a free record.
80:DC87   8   8   BPL $80:DC8E      ; A positive status, including $41, bypasses the controller.
80:DC89   8   8   JSR $DCB3         ; Enter after the coordinate backup.
80:DC8C   8   8   BRA $80:DC96      ; Skip the queue-only path for a record just dispatched.
```

### 80:DC8E

Use the old request bit for a positive status during the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; Skip even the visibility check if the old sign bit is clear.
80:DC92   8   8   JSL $02D636       ; Call the visibility and queue service without advancing the child.
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; Resume normal iteration at the same boundary if the mode changed.
80:DC9B   8   8   REP #$21
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040
80:DCA1  16   8   CMP #$1518        ; Use the same exclusive end as the normal pass.
80:DCA4  16   8   BCC $80:DC80
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 80:DCA9

Preserve the integer position before normal dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Save X at +$22.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Save Y at +$24. The restricted entry skips both copies.
```

### 80:DCB3

Dispatch the projectile ID as a doubled byte index.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB3   8   8   SEP #$20
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Drop the previous queue bit before dispatch.
80:DCB9   8   8   LDA $0A           ; Read the local projectile ID.
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; The indexed jump retains the return address of the local caller.
```

### 80:F9F2

Bridge the local table to the long controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F9F2   8   8   JSL $08AAB6       ; Long call with D on the current slot. ID 25 selects the bank $80 word at 80F922.
80:F9F6   8   8   RTS               ; Return to the slot sweep after the long return.
```

### 13:E401

Allocate a ground or aerial claw.

```asm
; Source    M   X   Instruction       Interpretation
13:E401   8   8   REP #$10
13:E403   8  16   JSL $02D8DE       ; Request the first free projectile record.
13:E407   8  16   BNE $13:E416      ; A full pool skips both shared setup and kind writes.
13:E409   8  16   JSR $E461
13:E40C   8  16   LDA $3B           ; Use the body claw variant directly as the child parameter.
13:E40E   8  16   STA $000B,X
13:E411   8  16   LDA #$02
13:E413   8  16   STA $003C,X       ; Offset two selects the second setup and update entries.
13:E416   8  16   SEP #$10
13:E418   8   8   RTS
```

### 13:E419

Allocate a ray and select the launch offset.

```asm
; Source    M   X   Instruction       Interpretation
13:E419   8   8   REP #$10
13:E41B   8  16   JSL $02D8DE
13:E41F   8  16   BNE $13:E45E      ; A full pool returns without initializing any record.
13:E421   8  16   JSR $E461
13:E424   8  16   LDA $3C           ; Pack the body angle into bits 1 through 5.
13:E426   8  16   ASL A
13:E427   8  16   ORA $3D           ; The low bit selects an origin offset and is discarded by the child angle mask.
13:E429   8  16   STA $000B,X
13:E42C   8  16   STZ $003C,X       ; Offset zero selects the ray handlers.
13:E42F   8  16   LDY #$0000
13:E432   8  16   LDA $3D
13:E434   8  16   LSR A             ; Carry selects row zero or row one. Widening A preserves carry.
13:E435   8  16   REP #$20
13:E437  16  16   BCC $13:E43C
13:E439  16  16   LDY #$0004
13:E43C  16  16   LDA $ECC9,Y       ; Read the signed Y offset from the second word of the four-byte row.
13:E43F  16  16   CLC
13:E440  16  16   ADC $08
13:E442  16  16   STA $0008,X
13:E445  16  16   LDA $11
13:E447  16  16   BIT #$0040        ; Test bit 6 of the parent flags.
13:E44A  16  16   BEQ $13:E455
13:E44C  16  16   LDA $ECC7,Y
13:E44F  16  16   EOR #$FFFF        ; Negate the X offset for a set bit before adding it to parent X.
13:E452  16  16   INC A
13:E453  16  16   BRA $13:E458
```

### 13:E455

Add the selected signed launch offset to X.

```asm
; Source    M   X   Instruction       Interpretation
13:E455  16  16   LDA $ECC7,Y       ; Load the unnegated X offset on a clear facing bit.
13:E458  16  16   CLC
13:E459  16  16   ADC $05
13:E45B  16  16   STA $0005,X       ; Overwrite the integer X copied by the shared initializer.
```

### 13:E45E

Normalize widths on either allocation outcome.

```asm
; Source    M   X   Instruction       Interpretation
13:E45E  16  16   SEP #$30          ; Both paths return in byte mode.
13:E460   8   8   RTS
```

### 13:E461

Initialize common projectile fields using the parent direct page.

```asm
; Source    M   X   Instruction       Interpretation
13:E461   8  16   REP #$10
13:E463   8  16   INC $0000,X       ; Make the free record active with status one.
13:E466   8  16   LDA #$25
13:E468   8  16   STA $000A,X       ; Write ID $25 for both forms.
13:E46B   8  16   LDA $18
13:E46D   8  16   STA $0018,X
13:E470   8  16   LDA $16
13:E472   8  16   INC A
13:E473   8  16   STA $0016,X       ; Copy the parent selector plus one.
13:E476   8  16   LDA $11
13:E478   8  16   ORA $38
13:E47A   8  16   CLC
13:E47B   8  16   ADC #$02
13:E47D   8  16   STA $0011,X       ; Store (parent +$11 OR +$38) plus two. The claw update does not refresh it.
13:E480   8  16   REP #$20
13:E482  16  16   LDA $05
13:E484  16  16   STA $0005,X       ; Write integer X only.
13:E487  16  16   LDA $08
13:E489  16  16   STA $0008,X       ; Write integer Y only. The ray adjusts both words after this return.
13:E48C  16  16   TDC
13:E48D  16  16   STA $0038,X       ; Save the parent direct page as a 16-bit owner address.
13:E490  16  16   SEP #$20
13:E492   8  16   RTS
```

### 02:D8DE

Scan the projectile pool for the first zero word.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318
02:D8E3  16  16   LDA $0000,X       ; Both active and phase bytes must be zero.
02:D8E6  16  16   BEQ $02:D8F8      ; A match leaves the candidate address in X.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518        ; The last candidate is $14D8.
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; A nonzero return signals exhaustion.
02:D8F7   8  16   RTL
```

### 02:D8F8

Prime the receiver and report allocation success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Set the default receiver to three. Both child initializers replace it with two.
02:D8FF   8  16   SEP #$22          ; Force Z set despite the preceding nonzero value in A.
02:D901   8  16   RTL
```

### 08:AAB6

Dispatch using the current even lifecycle offset.

```asm
; Source    M   X   Instruction       Interpretation
08:AAB6   8   8   LDX $01           ; Read the offset directly. There is no doubling here.
08:AAB8   8   8   JMP ($AABB,X)     ; Six bank $08 addresses precede the first routine.
```

### 08:AAC7

Initialize one form and set the active phase without falling through.

```asm
; Source    M   X   Instruction       Interpretation
08:AAC7   8   8   LDX $3C           ; Kind is zero for a ray and two for a claw.
08:AAC9   8   8   JSR ($AAD5,X)     ; The selected initializer returns here with RTS.
08:AACC   8   8   LDA #$02
08:AACE   8   8   STA $01           ; Set phase two and clear both subordinate state bytes.
08:AAD0   8   8   STZ $02
08:AAD2   8   8   STZ $03
08:AAD4   8   8   RTL               ; Return to the bridge before movement and contact.
```

### 08:AAD9

Install ray damage, health and a doubled velocity pair.

```asm
; Source    M   X   Instruction       Interpretation
08:AAD9   8   8   LDA #$02
08:AADB   8   8   STA $26           ; Write two to damage and health.
08:AADD   8   8   STA $27
08:AADF   8   8   LDA #$02
08:AAE1   8   8   STA $28           ; Select receiver two.
08:AAE3   8   8   LDA $0B
08:AAE5   8   8   AND #$3E          ; Clear the origin flag and upper bits. The subsequent shift makes a four-byte index.
08:AAE7   8   8   ASL A
08:AAE8   8   8   TAX
08:AAE9   8   8   REP #$20
08:AAEB  16   8   LDA $06E18E,X     ; Read signed horizontal speed from the 32-row table.
08:AAEF  16   8   ASL A
08:AAF0  16   8   STA $1A           ; Store twice the table component in 1/256 pixel units.
08:AAF2  16   8   LDA $06E190,X     ; The second word is positive upward.
08:AAF6  16   8   ASL A
08:AAF7  16   8   STA $1C
08:AAF9  16   8   LDA #$EF9A
08:AAFC  16   8   STA $20           ; Use the fixed ray collision descriptor.
08:AAFE  16   8   SEP #$20
08:AB00   8   8   LDA #$01
08:AB02   8   8   JSL $04B967       ; Select sequence one once during setup.
08:AB06   8   8   RTS
```

### 08:AB07

Install a marker-driven claw without velocity initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:AB07   8   8   LDA #$40
08:AB09   8   8   TSB $00           ; Set bit 6 while preserving the active status.
08:AB0B   8   8   LDA #$02
08:AB0D   8   8   STA $28           ; Use receiver two.
08:AB0F   8   8   LDA #$08
08:AB11   8   8   STA $26           ; Both damage and health are eight.
08:AB13   8   8   STA $27
08:AB15   8   8   STZ $3B           ; Forget any marker history from the previous occupant.
08:AB17   8   8   LDA $0B
08:AB19   8   8   ASL A             ; Double the ground or aerial subtype into a word index.
08:AB1A   8   8   TAX
08:AB1B   8   8   REP #$20
08:AB1D  16   8   LDA $EF96,X       ; Read the descriptor pointer at DBR $06.
08:AB20  16   8   STA $20
08:AB22  16   8   SEP #$20
08:AB24   8   8   RTS
```

### 08:AB25

Route the response phase by the sign bit and countdown.

```asm
; Source    M   X   Instruction       Interpretation
08:AB25   8   8   LDA $33
08:AB27   8   8   BMI $08:AB2D      ; A negative response byte goes straight to the shared handler.
08:AB29   8   8   DEC $30           ; Otherwise decrement first. A starting zero wraps to $FF.
08:AB2B   8   8   BNE $08:AB3B      ; Continue form work on a nonzero result without rewriting phase six.
08:AB2D   8   8   JML $02DB3F       ; A new zero also transfers to the shared handler.
```

### 08:AB31

Resume normal work immediately.

```asm
; Source    M   X   Instruction       Interpretation
08:AB31   8   8   LDA #$02
08:AB33   8   8   STA $01           ; Restore phase two.
08:AB35   8   8   BRA $08:AB3B      ; Run the current form in this same call.
```

### 08:AB37

Transfer phase ten to the separate service.

```asm
; Source    M   X   Instruction       Interpretation
08:AB37   8   8   JML $02DDF6       ; This tail transfer has no local continuation.
```

### 08:AB3B

Dispatch active work according to the original kind.

```asm
; Source    M   X   Instruction       Interpretation
08:AB3B   8   8   LDX $3C
08:AB3D   8   8   JMP ($AB40,X)     ; Use the same two raw offsets as the initialization directory.
```

### 08:AB44

Test for boss defeat before ray movement.

```asm
; Source    M   X   Instruction       Interpretation
08:AB44   8   8   LDA $1F54
08:AB47   8   8   CMP #$04          ; Only published phase four triggers this early exit.
08:AB49   8   8   BNE $08:AB50
08:AB4B   8   8   LDA #$04
08:AB4D   8   8   STA $01           ; Set removal phase. A failed camera test also reaches this store.
08:AB4F   8   8   RTL               ; The slot remains occupied until the next phase dispatch.
```

### 08:AB50

Move a ray, check the new position and offer contact.

```asm
; Source    M   X   Instruction       Interpretation
08:AB50   8   8   JSL $02D78E       ; Use signed X and positive-up Y without acceleration.
08:AB54   8   8   JSL $02D636       ; Test visibility at the new integer position.
08:AB58   8   8   LDA $0E
08:AB5A   8   8   BEQ $08:AB4B      ; Zero jumps back to removal preparation without checking contact.
08:AB5C   8   8   JSL $04CB31       ; Offer contact when in range.
08:AB60   8   8   JML $04B94A       ; Advance the sequence only along this accepted path.
```

### 08:AB64

Track the owner and use a temporary contact request for a claw.

```asm
; Source    M   X   Instruction       Interpretation
08:AB64   8   8   REP #$10
08:AB66   8  16   LDX $38           ; Widen only the index and fetch the stored owner address.
08:AB68   8  16   LDA $0005,X
08:AB6B   8  16   STA $05           ; A remains eight bits. Copy only the low integer X byte.
08:AB6D   8  16   LDA $0008,X
08:AB70   8  16   STA $08           ; Keep the original Y page and fraction as well.
08:AB72   8  16   LDA $000F,X
08:AB75   8  16   STA $3A           ; Sample the parent marker without an owner status test here.
08:AB77   8  16   SEP #$10
08:AB79   8   8   LDA $3A
08:AB7B   8   8   BIT #$40          ; Bit 6 enables contact on every marked update.
08:AB7D   8   8   BEQ $08:AB8E
08:AB7F   8   8   LDA #$01
08:AB81   8   8   STA $3B           ; Latch that the active interval has begun.
08:AB83   8   8   LDA #$81
08:AB85   8   8   STA $0E           ; Set a temporary in-range flag without testing the camera.
08:AB87   8   8   JSL $04CB31
08:AB8B   8   8   STZ $0E           ; Clear the request immediately after contact.
08:AB8D   8   8   RTL
```

### 08:AB8E

Treat a clear marker differently before and after contact.

```asm
; Source    M   X   Instruction       Interpretation
08:AB8E   8   8   LDA $3B
08:AB90   8   8   BEQ $08:AB96      ; Before any marker, wait indefinitely in this local path.
08:AB92   8   8   LDA #$04
08:AB94   8   8   STA $01           ; After at least one marked update, schedule removal on the first clear sample.
08:AB96   8   8   RTL
```

### 08:AB97

Release on the next phase-four dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:AB97   8   8   JML $02D933       ; Both forms enter the same pool reset routine.
```

### 02:D933

Reset four words in the departing record.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear both bytes checked by the allocator.
02:D937  16   8   STZ $02
02:D939  16   8   STZ $0E           ; Clear the request and marker.
02:D93B  16   8   STZ $2C           ; Clear the word at +$2C. The saved owner, kind and position remain in memory.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 02:D78E

Integrate a 24-bit position from two signed 16-bit components.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP
02:D78F   8   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add VX starting with the fractional byte.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B           ; Sign-extend the X velocity while preserving carry.
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract the upward component from fractional Y and the next byte.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D           ; Choose zero or negative one for sign extension without altering borrow.
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000
02:D7BE   8   8   STA $09           ; Store the final Y page.
02:D7C0   8   8   PLP
```

### 02:D7C1

Return with caller widths restored.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; The ray resumes at its camera check.
```

### 02:D636

Accept X from -32 to 287 and Y from -32 to 255, relative to the camera.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140        ; Use unsigned comparison after adding 32. X equal to 288 fails.
02:D645  16   8   BCS $02:D656
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120        ; Y equal to 256 also fails.
02:D654  16   8   BCC $02:D65B
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Clear the request on either failure before returning to the ray.
02:D65A   8   8   RTL
```

### 02:D65B

Set the in-range flag before selecting a queue.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; This is the flag read by the ray upon return.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669      ; Offset selection falls back to ten for a negative byte.
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; The queue service returns to the original long caller.
```

### 02:DB3F

Index the shared response table and preserve the original flags.

```asm
; Source    M   X   Instruction       Interpretation
02:DB3F   8   8   LDA $33
02:DB41   8   8   AND #$07          ; The low three bits are a one-based selector.
02:DB43   8   8   DEC A
02:DB44   8   8   ASL A
02:DB45   8   8   TAX
02:DB46   8   8   LDA $33
02:DB48   8   8   AND #$18          ; Bits 3 and 4 become an additional even offset in scratch RAM.
02:DB4A   8   8   LSR A
02:DB4B   8   8   LSR A
02:DB4C   8   8   STA $0000
02:DB4F   8   8   PHP
02:DB50   8   8   JSR ($DB6C,X)     ; Call one of the shared response routines.
02:DB53   8   8   BCS $02:DB58      ; Carry selects the path that runs the camera and queue check.
02:DB55   8   8   PLP
```

### 02:DB56

Skip queuing on a clear carry.

```asm
; Source    M   X   Instruction       Interpretation
02:DB56   8   8   BRA $02:DB5D      ; Both paths continue with a second bounds check.
```

### 02:DB58

Restore saved flags on the carry-set path.

```asm
; Source    M   X   Instruction       Interpretation
02:DB58   8   8   PLP               ; Balance the earlier PHP before the long call.
```

### 02:DB59

Conditionally queue, then check for removal.

```asm
; Source    M   X   Instruction       Interpretation
02:DB59   8   8   JSL $02D636
02:DB5D   8   8   JSL $02D58A       ; This check also runs on the branch that skipped queuing.
02:DB61   8   8   BCC $02:DB6B      ; Carry clear leaves the current phase untouched by this tail.
02:DB63   8   8   LDA #$04
02:DB65   8   8   STA $01           ; Carry set schedules release.
02:DB67   8   8   LDA #$40
02:DB69   8   8   TRB $33           ; Clear response bit 6 on this removal path.
02:DB6B   8   8   RTL
```

### 02:DDF6

Clear the shared flag on the phase-ten entry.

```asm
; Source    M   X   Instruction       Interpretation
02:DDF6   8   8   LDA #$00
02:DDF8   8   8   STA $7FCFE0       ; Store zero in $7FCFE0.
02:DDFC   8   8   BRA $02:DE04      ; Jump over the sibling entry and join at $02DE04.
```

### 02:D58A

Return carry set beyond the larger response bounds.

```asm
; Source    M   X   Instruction       Interpretation
02:D58A   8   8   REP #$20
02:D58C  16   8   SEC
02:D58D  16   8   LDA $05
02:D58F  16   8   SBC $1E5D
02:D592  16   8   CLC
02:D593  16   8   ADC #$0040
02:D596  16   8   CMP #$0180        ; Biased X must be below 384, accepting -64 through 319.
02:D599  16   8   BCS $02:D5A8      ; An X rejection preserves carry through return.
02:D59B  16   8   SEC
02:D59C  16   8   LDA $08
02:D59E  16   8   SBC $1E60
02:D5A1  16   8   CLC
02:D5A2  16   8   ADC #$0040
02:D5A5  16   8   CMP #$0160        ; Biased Y must be below 352, accepting -64 through 287.
02:D5A8  16   8   SEP #$20
02:D5AA   8   8   RTL
```

### 13:E020

Request the first ground claw on the parent contact condition.

```asm
; Source    M   X   Instruction       Interpretation
13:E020   8   8   LDA $2B
13:E022   8   8   BIT #$04          ; Require bit 2 of the parent contact flags.
13:E024   8   8   BEQ $13:E03B
13:E026   8   8   LDA #$73
13:E028   8   8   JSL $01802B
13:E02C   8   8   STZ $3B           ; Subtype zero selects the ground collision descriptor.
13:E02E   8   8   JSR $E401
13:E031   8   8   LDA #$04
13:E033   8   8   STA $03           ; Advance the parent step even if allocation failed.
13:E035   8   8   LDA #$0F
13:E037   8   8   JSL $04B967
13:E03B   8   8   RTS
```

### 13:E189

Request the charge ground claw.

```asm
; Source    M   X   Instruction       Interpretation
13:E189   8   8   LDA #$08
13:E18B   8   8   STA $03           ; Commit step eight before attempting allocation.
13:E18D   8   8   LDA #$73
13:E18F   8   8   JSL $01802B
13:E193   8   8   STZ $3B           ; This second ground caller also requests subtype zero.
13:E195   8   8   JSR $E401
13:E198   8   8   LDA #$0F          ; No retry branch follows the call.
13:E19A   8   8   JSL $04B967
13:E19E   8   8   RTS
```

### 13:E1F9

Request the airborne claw.

```asm
; Source    M   X   Instruction       Interpretation
13:E1F9   8   8   LDA #$10
13:E1FB   8   8   STA $03           ; Set the parent step to $10 before attempting allocation.
13:E1FD   8   8   LDA #$73
13:E1FF   8   8   JSL $01802B
13:E203   8   8   LDA #$01
13:E205   8   8   STA $3B           ; Subtype one selects the aerial collision descriptor.
13:E207   8   8   JSR $E401
13:E20A   8   8   LDA #$10          ; The caller continues on either result.
13:E20C   8   8   JSL $04B967
13:E210   8   8   RTS
```

### 13:E04B

Dispatch the ray volley on the parent subordinate state.

```asm
; Source    M   X   Instruction       Interpretation
13:E04B   8   8   LDX $03
13:E04D   8   8   JMP ($E050,X)     ; Three words use offsets zero, two and four.
```

### 13:E056

Cache the aim and start a five-attempt volley.

```asm
; Source    M   X   Instruction       Interpretation
13:E056   8   8   JSL $04D308       ; Obtain the base direction once per volley.
13:E05A   8   8   STA $39
13:E05C   8   8   LDA #$04
13:E05E   8   8   STA $3A           ; The index starts at four and reaches zero before exiting.
13:E060   8   8   LDA #$02
13:E062   8   8   STA $03           ; Arm the marker wait.
13:E064   8   8   LDA $3D           ; The wall bit also selects the body sequence.
13:E066   8   8   AND #$01
13:E068   8   8   CLC
13:E069   8   8   ADC #$0D
13:E06B   8   8   JSL $04B967
13:E06F   8   8   RTS
```

### 13:E070

Emit once on bit 6 and advance to the completion wait.

```asm
; Source    M   X   Instruction       Interpretation
13:E070   8   8   LDA $0F
13:E072   8   8   BIT #$40
13:E074   8   8   BEQ $13:E08F      ; No marker leaves the same index armed.
13:E076   8   8   LDX $3A
13:E078   8   8   LDA $ECDB,X       ; In descending index order the signed offsets are +1, -1, 0, +3 and -3.
13:E07B   8   8   CLC
13:E07C   8   8   ADC $39
13:E07E   8   8   AND #$1F          ; Wrap the sum to a 32-direction circle.
13:E080   8   8   STA $3C
13:E082   8   8   JSR $E419         ; Request a ray with that angle.
13:E085   8   8   LDA #$72
13:E087   8   8   JSL $01802B
13:E08B   8   8   LDA #$04
13:E08D   8   8   STA $03           ; The parent advances even on a full pool.
13:E08F   8   8   RTS
```

### 13:E090

Consume a volley attempt on the terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
13:E090   8   8   LDA $0F
13:E092   8   8   BPL $13:E08F      ; While bit 7 is clear, return without another request.
13:E094   8   8   DEC $3A           ; Decrement only after completion.
13:E096   8   8   BMI $13:E09D      ; The fifth completion wraps zero to $FF.
13:E098   8   8   LDA #$02
13:E09A   8   8   STA $03           ; A remaining index returns to marker wait without re-aiming.
13:E09C   8   8   RTS
```

### 13:E09D

Return to wall selection after the last ray if attached.

```asm
; Source    M   X   Instruction       Interpretation
13:E09D   8   8   LDA $3D
13:E09F   8   8   BEQ $13:E0B2      ; The floor branch bypasses the wall-specific setup.
13:E0A1   8   8   LDA #$06
13:E0A3   8   8   STA $02           ; Restore action six with its subordinate step cleared.
13:E0A5   8   8   STZ $03
13:E0A7   8   8   LDA #$1E
13:E0A9   8   8   STA $39           ; Reuse the aim byte as a 30-update timer.
13:E0AB   8   8   LDA #$08
13:E0AD   8   8   JSL $04B967
13:E0B1   8   8   RTS
```

### 13:E0B2

Return to the floor action on a zero wall flag.

```asm
; Source    M   X   Instruction       Interpretation
13:E0B2   8   8   STZ $02           ; The floor branch starts here after the last volley attempt.
13:E0B4   8   8   STZ $03
13:E0B6   8   8   LDA #$3C
13:E0B8   8   8   STA $39
13:E0BA   8   8   RTS
```

## Sources

- `docs/bosses/review/neon-tiger/Projectiles.md`
- `docs/parity/native-code/x3/x3-neon-tiger.md`
- `MegaEDXCore/Research/mmx3-neon-tiger.json`
- `XSharp.Bosses.X3/Controllers/NeonTigerControl.cs`
- `XSharp.Bosses.X3/Controllers/NeonTigerProjectile.cs`
- `XSharp.Bosses.X3/NeonTigerShot.cs`
- `XSharp.Tests/X3NeonTigerProjectileTests.cs`
- `EnemyExtractor/RomImage.cs`

## Open questions

- Static verification only. No live test of pool contention, body and child scheduling, complete encounter timing or contact arbitration was performed.
- NeonTigerShot removes an orphan through an owner check. The reviewed native claw dereferences the saved slot without checking the owner ID or active byte. A clear marker before first contact leaves it waiting. Whether an interrupted attack can strand a claw needs a trace.
- Velocity data uses explicit long reads. The other data tables assume DBR $06. The known attack paths initialize valid kind and subtype offsets. No bounds check is visible in the child dispatch.
- The ordinary paths cover setup, active work and removal. Alternate response states are mapped at the entry and transfer to shared routines. The outside events that set them for this projectile remain unverified.
