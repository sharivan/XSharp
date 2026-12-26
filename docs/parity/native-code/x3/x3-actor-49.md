# X3 — Vile's fortress armor, punch and rider handoff

Type 3 selector $49 enters $07:9474 via word $80:FAC1 and veneer $80:FC74. Stage $09 uses word $3C:CE5D pointing to $3C:EFC8. Record $3C:F0B3 in column $45 matches event index 31 in the level package (subtype 0, flags 4, position 2208,640). The armor later sets a camera-relative position. A separate enemy $61/0 follows and takes over after the wreck begins. Projectile $2B/0 supplies a stationary punch volume and can hold player control at a wall. The $63 encounter in stage $0E is a distinct route.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Armor direct page | +$01 | 1 | Mode, an even index. Entrance 0, combat 2, wreck 4, shared status paths 6/8/$0A. | `07:9474`, `07:95A0`, `07:95EC` |
| Armor direct page | +$02 | 1 | Entrance family 0/2/4. Combat uses offset 0 only. | `07:94A7`, `07:94BD`, `07:950E`, `07:95BF` |
| Armor direct page | +$03 | 1 | Entrance delay, oscillation, dialogue, fill. Reused for face, approach, brake, punch and recovery. | `07:951F`, `07:9615`, `07:9640`, `07:966F`, `07:9680`, `07:96A2` |
| Armor direct page | +$05 | 2 | Integer X. Starts at camera X + 192. Copied into the punch and rider. | `07:94EA`, `07:9792`, `05:A33A` |
| Armor direct page | +$08 | 2 | Integer Y. Oscillates around camera Y + 160 before combat. | `07:94F5`, `05:98E3`, `05:98EC`, `05:98FA` |
| Armor direct page | +$0F | 1 | Animation bit 7 ends braking and punching. | `07:967A`, `07:969C` |
| Armor direct page | +$11 | 1 | Bit 6 means right. Positive weapon result clears bits 1 through 3. | `07:94E0`, `07:95E6`, `07:9628`, `07:978B` |
| Armor direct page | +$1A | 2 | Entrance displacement in pixels, then signed horizontal velocity in 1/256 pixels per update. | `07:94FF`, `05:98DE`, `07:9630`, `07:9748`, `07:9757` |
| Armor direct page | +$1C | 2 | Initial step 32. Halve its low byte every eighth oscillator call. | `07:94FA`, `05:98D2`, `07:954B` |
| Armor direct page | +$1E | 2 | Target Y used on both halves of the entrance motion. | `07:94F3`, `05:98E1`, `05:98E7` |
| Armor direct page | +$20 | 2 | Bank $06 collision descriptor $EA79. Centered with half-extents 32 by 32. | `07:9504`, `04:CC95` |
| Armor direct page | +$26 | 1 | Nominal player contact amount from enemy profile, 2 for $49. | `02:E182`, `04:CD6E` |
| Armor direct page | +$27 | 1 | HP. Fill compares low seven bits to 32 and writes with bit 7 set. Combat fallback tests the whole byte. | `07:94D2`, `07:958A`, `07:9595`, `07:95CC` |
| Armor direct page | +$28 | 1 | Weapon-response row. Initial $1C is backed up to $1F57 before temporary substitution with 1. | `02:E18C`, `07:94B6`, `07:95E2` |
| Armor direct page | +$2B | 1 | Low two terrain flags can end approach. | `07:9667` |
| Armor direct page | +$35 | 1 | Punch creation latch. Set before attempting a slot. | `07:968A`, `07:9693`, `07:9697` |
| Armor direct page | +$36 | 1 | Animation selector mirrored to the rider when changed. | `07:9519`, `07:9644`, `07:9673`, `07:9684`, `07:96B5`, `05:A370` |
| Armor direct page | +$37 | 1 | Flash countdown loaded with 60 after surviving a hit. | `07:94D6`, `07:95DE` |
| Armor direct page | +$39 | 1 | Delay 30, oscillator count, fill interval, recovery 60 or 120 and wreck countdown 96 in successive phases. | `07:9512`, `05:98CA`, `07:955A`, `07:957F`, `07:96B1`, `07:95F6` |
| Punch projectile direct page | +$02 | 1 | Probe 0, hold 2 or ordinary no-probe countdown 4. | `39:AE97`, `39:AEC1`, `39:AECB`, `39:AEF7` |
| Punch projectile direct page | +$0E | 1 | Temporary $81 during the two collision checks. | `39:AED9`, `39:AEE3` |
| Punch projectile direct page | +$11 | 1 | Inherited flags including bit 6 for the right-facing probe and reflected hit volume. | `07:978D`, `39:AEA4`, `04:CC8D` |
| Punch projectile direct page | +$20 | 2 | $F2EA assembled from separate stores. Horizontal center -40 or +40, vertical center +4. Full size 40 by 24. | `39:AE80`, `39:AE84`, `04:CC95`, `04:CCCE`, `04:CCDC` |
| Punch projectile direct page | +$26 | 1 | Nominal contact damage 4. | `39:AE88` |
| Punch projectile direct page | +$29 | 2 | Two signed probe bytes. X = +/-60, Y = 0. | `39:AEAC`, `39:AEAE`, `39:AEB0` |
| Punch projectile direct page | +$39 | 1 | Remaining collision passes. Paused while held. | `39:AE92`, `39:AEE5` |
| Rider direct page | +$01 | 1 | Initialize at 0, follow at 2, eject at 4. Reset on pilot handoff. | `05:A2DB`, `05:A31A`, `05:A35A`, `05:A440` |
| Rider direct page | +$02 | 1 | Ejection step in the six-word table. | `05:A387`, `05:A3B8`, `05:A3D3`, `05:A3E4`, `05:A409`, `05:A42C` |
| Rider direct page | +$0B | 1 | Enemy $61 subtype changes from 0 to 2 in the existing slot. | `07:976C`, `05:A2D2`, `05:A448` |
| Rider direct page | +$34 | 1 | Last mirrored selector. Initial $FF forces first refresh. | `05:A32C`, `05:A375`, `05:A379` |
| Rider direct page | +$39 | 1 | 60-count pause before the scene request. | `05:A423`, `05:A426` |
| Rider direct page | +$3C | 2 | Parent pointer in low RAM, stored via TDC and loaded as 16-bit X. | `07:9772`, `05:A338` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAC1` | `74 FC` | `80` | `80:FC74` | `80:DD24` | Enemy $49 selects the armor veneer. |
| `80:FC75` | `74 94 07` | encoded | `07:9474` | `80:FC74` | Long call to the armor controller. |
| `80:FAF1` | `EC FC` | `80` | `80:FCEC` | `80:DD24` | Enemy $61 selects the rider veneer. |
| `80:FCED` | `D2 A2 05` | encoded | `05:A2D2` | `80:FCEC` | Long call to the rider controller. |
| `07:9479` | `A7 94` | `07` | `07:94A7` | `07:9476` | Byte offset $00 in the program-bank table at $9479. Entrance. |
| `07:947B` | `B7 95` | `07` | `07:95B7` | `07:9476` | Byte offset $02 in the program-bank table at $9479. Combat. |
| `07:947D` | `D2 96` | `07` | `07:96D2` | `07:9476` | Byte offset $04 in the program-bank table at $9479. Wreck. |
| `07:947F` | `85 94` | `07` | `07:9485` | `07:9476` | Byte offset $06 in the program-bank table at $9479. Shared status countdown. |
| `07:9481` | `91 94` | `07` | `07:9491` | `07:9476` | Byte offset $08 in the program-bank table at $9479. Restore active mode. |
| `07:9483` | `97 94` | `07` | `07:9497` | `07:9476` | Byte offset $0A in the program-bank table at $9479. Shared status handler. |
| `07:94AC` | `B2 94` | `07` | `07:94B2` | `07:94A9` | Byte offset $00 in the program-bank table at $94AC. Load defaults. |
| `07:94AE` | `CC 94` | `07` | `07:94CC` | `07:94A9` | Byte offset $02 in the program-bank table at $94AC. Await scene. |
| `07:94B0` | `1F 95` | `07` | `07:951F` | `07:94A9` | Byte offset $04 in the program-bank table at $94AC. Update arrival. |
| `07:952C` | `34 95` | `07` | `07:9534` | `07:9521` | Byte offset $00 in the program-bank table at $952C. Delay. |
| `07:952E` | `40 95` | `07` | `07:9540` | `07:9521` | Byte offset $02 in the program-bank table at $952C. Oscillation. |
| `07:9530` | `74 95` | `07` | `07:9574` | `07:9521` | Byte offset $04 in the program-bank table at $952C. Dialogue wait. |
| `07:9532` | `82 95` | `07` | `07:9582` | `07:9521` | Byte offset $06 in the program-bank table at $952C. Health fill. |
| `07:9613` | `15 96` | `07` | `07:9615` | `07:95C1` | Sole live action family. |
| `07:961A` | `24 96` | `07` | `07:9624` | `07:9617` | Byte offset $00 in the program-bank table at $961A. Face target. |
| `07:961C` | `51 96` | `07` | `07:9651` | `07:9617` | Byte offset $02 in the program-bank table at $961A. Approach. |
| `07:961E` | `7A 96` | `07` | `07:967A` | `07:9617` | Byte offset $04 in the program-bank table at $961A. Brake. |
| `07:9620` | `93 96` | `07` | `07:9693` | `07:9617` | Byte offset $06 in the program-bank table at $961A. Punch. |
| `07:9622` | `BC 96` | `07` | `07:96BC` | `07:9617` | Byte offset $08 in the program-bank table at $961A. Recover. |
| `80:F92E` | `10 FA` | `80` | `80:FA10` | `80:DCBD` | Projectile $2B veneer. |
| `80:FA11` | `36 AE 39` | encoded | `39:AE36` | `80:FA10` | Subtype dispatcher for projectile $2B. |
| `39:AE3B` | `43 AE` | `39` | `39:AE43` | `39:AE38` | Subtype zero selects punch. |
| `39:AE48` | `7A AE` | `39` | `39:AE7A` | `39:AE45` | Byte offset $00 in the program-bank table at $AE48. Punch initialization. |
| `39:AE4A` | `97 AE` | `39` | `39:AE97` | `39:AE45` | Byte offset $02 in the program-bank table at $AE48. Active punch. |
| `39:AE9C` | `A2 AE` | `39` | `39:AEA2` | `39:AE99` | Byte offset $00 in the program-bank table at $AE9C. Probe leading edge. |
| `39:AE9E` | `EE AE` | `39` | `39:AEEE` | `39:AE99` | Byte offset $02 in the program-bank table at $AE9C. Hold control. |
| `39:AEA0` | `D7 AE` | `39` | `39:AED7` | `39:AE99` | Byte offset $04 in the program-bank table at $AE9C. Skip further wall probes. |
| `05:A2D7` | `DB A2` | `05` | `05:A2DB` | `05:A2D4` | Byte offset $00 in the program-bank table at $A2D7. Attached rider and ejection. |
| `05:A2D9` | `4C A4` | `05` | `05:A44C` | `05:A2D4` | Byte offset $02 in the program-bank table at $A2D7. Independent pilot route. |
| `05:A2E0` | `08 A3` | `05` | `05:A308` | `05:A2DD` | Byte offset $00 in the program-bank table at $A2E0. Initialize. |
| `05:A2E2` | `36 A3` | `05` | `05:A336` | `05:A2DD` | Byte offset $02 in the program-bank table at $A2E0. Follow parent. |
| `05:A2E4` | `87 A3` | `05` | `05:A387` | `05:A2DD` | Byte offset $04 in the program-bank table at $A2E0. Eject. |
| `05:A38C` | `98 A3` | `05` | `05:A398` | `05:A389` | Byte offset $00 in the program-bank table at $A38C. Launch. |
| `05:A38E` | `C3 A3` | `05` | `05:A3C3` | `05:A389` | Byte offset $02 in the program-bank table at $A38C. Flight. |
| `05:A390` | `DE A3` | `05` | `05:A3DE` | `05:A389` | Byte offset $04 in the program-bank table at $A38C. Landing animation. |
| `05:A392` | `F2 A3` | `05` | `05:A3F2` | `05:A389` | Byte offset $06 in the program-bank table at $A38C. Prepare pilot. |
| `05:A394` | `26 A4` | `05` | `05:A426` | `05:A389` | Byte offset $08 in the program-bank table at $A38C. Delay. |
| `05:A396` | `3B A4` | `05` | `05:A43B` | `05:A389` | Byte offset $0A in the program-bank table at $A38C. Wait and switch subtype. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD10

Enemy update dispatcher

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save previous integer X.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save previous integer Y.
80:DD1A  16   8   SEP #$20
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear the submission bit.
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Doubled slot ID indexes 16-bit destinations in bank $80.
```

### 80:FC74

Enemy veneer for armor

```asm
; Source    M   X   Instruction       Interpretation
80:FC74   8   8   JSL $079474       ; Enter the armor controller with the active slot in direct page.
80:FC78   8   8   RTS
```

### 80:FCEC

Enemy veneer for rider

```asm
; Source    M   X   Instruction       Interpretation
80:FCEC   8   8   JSL $05A2D2       ; Enter the rider controller with the active slot in direct page.
80:FCF0   8   8   RTS
```

### 07:9474

Armor mode dispatch

```asm
; Source    M   X   Instruction       Interpretation
07:9474   8   8   LDX $01           ; Use the raw even mode byte. Subtype does not index this table.
07:9476   8   8   JMP ($9479,X)
```

### 07:9485

Temporary status gate

```asm
; Source    M   X   Instruction       Interpretation
07:9485   8   8   LDA $33
07:9487   8   8   BMI $07:948D      ; Negative +$33 or exhausted +$30 enters the shared routine. Other ticks still run combat.
07:9489   8   8   DEC $30
07:948B   8   8   BNE $07:94A4
07:948D   8   8   JML $02DB3F       ; Tail to $02:DB3F.
```

### 07:9491

Resume combat

```asm
; Source    M   X   Instruction       Interpretation
07:9491   8   8   LDA #$02
07:9493   8   8   STA $01           ; Set mode 2 and run it this update.
07:9495   8   8   BRA $07:94A4
```

### 07:9497

Recheck after shared status

```asm
; Source    M   X   Instruction       Interpretation
07:9497   8   8   JSL $02DDFE       ; The shared routine may change +$01.
07:949B   8   8   LDA $01
07:949D   8   8   CMP #$04
07:949F   8   8   BNE $07:94A4
07:94A1   8   8   JMP $95EA         ; A resulting mode 4 enters wreck setup.
```

### 07:94A4

Status continuation

```asm
; Source    M   X   Instruction       Interpretation
07:94A4   8   8   JMP $95B7         ; Join live processing.
```

### 07:94A7

Entrance dispatch

```asm
; Source    M   X   Instruction       Interpretation
07:94A7   8   8   LDX $02
07:94A9   8   8   JMP ($94AC,X)     ; Three 16-bit entries select initialization, wait and arrival.
```

### 07:94B2

Initialize armor and lock control

```asm
; Source    M   X   Instruction       Interpretation
07:94B2   8   8   JSL $02E15C       ; Load enemy profile. The $49 row at $06:E3F6 gives +$26..28 = 2,32,$1C.
07:94B6   8   8   LDA $28
07:94B8   8   8   STA $1F57         ; Keep a global copy of the receiver for flash recovery.
07:94BB   8   8   LDA #$02
07:94BD   8   8   STA $02
07:94BF   8   8   STZ $01           ; Remain in entrance mode at step 2.
07:94C1   8   8   STZ $03
07:94C3   8   8   LDA #$01
07:94C5   8   8   TSB $1F5F         ; Assert bit 0 of $1F5F.
07:94C8   8   8   JML $04D1CA       ; Transfer to the shared player lock.
```

### 02:E15C

Profile copy within $02:E15C

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30
02:E15E  16  16   STZ $30
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF
02:E165  16  16   DEC A
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000
02:E16F  16  16   STA $0000
02:E172  16  16   TAX               ; DBR $06 and X = 5 * ($49 - 1).
02:E173  16  16   STZ $1A
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01
02:E17F   8  16   LDA $E290,X
02:E182   8  16   STA $26           ; Base contact amount.
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27           ; Initial HP.
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28           ; Receiver row selector.
```

### 07:94CC

Wait for scene completion

```asm
; Source    M   X   Instruction       Interpretation
07:94CC   8   8   LDA $0040         ; Any nonzero $0040 defers placement.
07:94CF   8   8   BEQ $07:94D2
07:94D1   8   8   RTL
```

### 07:94D2

Stage the entrance and request a rider

```asm
; Source    M   X   Instruction       Interpretation
07:94D2   8   8   STZ $27           ; Start the visible fill from zero.
07:94D4   8   8   STZ $18
07:94D6   8   8   STZ $37
07:94D8   8   8   LDA #$06
07:94DA   8   8   STA $12
07:94DC   8   8   LDA #$2D
07:94DE   8   8   STA $38
07:94E0   8   8   STA $11           ; Copy $2D into live flags and their backup.
07:94E2   8   8   REP #$21
07:94E4  16   8   LDA #$00C0
07:94E7  16   8   ADC $1E5D
07:94EA  16   8   STA $05           ; Camera X plus 192.
07:94EC  16   8   LDA #$00A0
07:94EF  16   8   CLC
07:94F0  16   8   ADC $1E60
07:94F3  16   8   STA $1E           ; Camera Y plus 160 supplies target Y.
07:94F5  16   8   STZ $08
07:94F7  16   8   LDA #$0020
07:94FA  16   8   STA $1C           ; Oscillation step 32.
07:94FC  16   8   LDA #$00F0
07:94FF  16   8   STA $1A           ; Initial displacement 240.
07:9501  16   8   LDA #$EA79
07:9504  16   8   STA $20           ; Collision descriptor in bank $06.
07:9506  16   8   TDC
07:9507  16   8   STA $1F1F         ; Store the slot direct page as encounter owner.
07:950A  16   8   SEP #$20
07:950C   8   8   LDA #$04
07:950E   8   8   STA $02
07:9510   8   8   LDA #$1E
07:9512   8   8   STA $39           ; Delay 30, then take a separate transition tick.
07:9514   8   8   JSR $975C         ; One allocation attempt for the rider.
07:9517   8   8   LDA #$00
07:9519   8   8   STA $36
07:951B   8   8   JML $04B967       ; Select animation zero.
```

### 07:951F

Entrance update and presentation

```asm
; Source    M   X   Instruction       Interpretation
07:951F   8   8   LDX $03
07:9521   8   8   JSR ($952C,X)     ; Dispatch by +$03.
07:9524   8   8   JSL $02D636       ; Submit the armor.
07:9528   8   8   JML $04B94A       ; Tail to animation service.
```

### 07:9534

Wait 30 decrements

```asm
; Source    M   X   Instruction       Interpretation
07:9534   8   8   LDA $39           ; Test before decrement.
07:9536   8   8   BEQ $07:953B
07:9538   8   8   DEC $39
07:953A   8   8   RTS
```

### 07:953B

Enter oscillation

```asm
; Source    M   X   Instruction       Interpretation
07:953B   8   8   LDA #$02          ; Counter is now zero.
07:953D   8   8   STA $03
07:953F   8   8   RTS
```

### 07:9540

Oscillate until settled

```asm
; Source    M   X   Instruction       Interpretation
07:9540   8   8   JSL $0598CA       ; The helper returns Z set on settlement.
07:9544   8   8   BEQ $07:9547
07:9546   8   8   RTS
```

### 05:98CA

Oscillator clock and odd half-cycle

```asm
; Source    M   X   Instruction       Interpretation
05:98CA   8   8   INC $39           ; Count up from zero.
05:98CC   8   8   LDA $39
05:98CE   8   8   BIT #$07
05:98D0   8   8   BNE $05:98D4
05:98D2   8   8   LSR $1C           ; Halve the low-byte step every eighth call.
05:98D4   8   8   LSR A             ; Counter parity goes to carry.
05:98D5   8   8   REP #$20
05:98D7  16   8   BCC $05:98E7
05:98D9  16   8   LDA $1A
05:98DB  16   8   SEC
05:98DC  16   8   SBC $1C
05:98DE  16   8   STA $1A           ; Reduce the distance on odd calls only.
05:98E0  16   8   CLC
05:98E1  16   8   ADC $1E
05:98E3  16   8   STA $08           ; Place below target.
05:98E5  16   8   BRA $05:98FF
```

### 05:98E7

Even half-cycle and completion

```asm
; Source    M   X   Instruction       Interpretation
05:98E7  16   8   LDA $1E
05:98E9  16   8   SEC
05:98EA  16   8   SBC $1A
05:98EC  16   8   STA $08           ; Place above target.
05:98EE  16   8   LDA $1E
05:98F0  16   8   SEC
05:98F1  16   8   SBC $08
05:98F3  16   8   CMP #$0004
05:98F6  16   8   BPL $05:98FF      ; Continue at distance >= 4. From 240 and step 32 the first settlement is call 32.
05:98F8  16   8   LDA $1E
05:98FA  16   8   STA $08           ; Snap to target, then set Z in SEP.
05:98FC  16   8   SEP #$22
05:98FE   8   8   RTL
```

### 05:98FF

Continue oscillating

```asm
; Source    M   X   Instruction       Interpretation
05:98FF  16   8   SEP #$20
05:9901   8   8   REP #$02          ; Clear Z explicitly.
05:9903   8   8   RTL
```

### 07:9547

Clear oscillator and branch on conversation history

```asm
; Source    M   X   Instruction       Interpretation
07:9547   8   8   REP #$20
07:9549  16   8   STZ $1A
07:954B  16   8   STZ $1C
07:954D  16   8   STZ $1E
07:954F  16   8   SEP #$20
07:9551   8   8   LDA $1FB2         ; Check $1FB2 bit 4.
07:9554   8   8   BIT #$10
07:9556   8   8   BEQ $07:9561
07:9558   8   8   LDA #$78
07:955A   8   8   STA $39           ; When set, wait 120 calls for the first fill increment.
07:955C   8   8   LDA #$06
07:955E   8   8   STA $03           ; Skip the text wait.
07:9560   8   8   RTS
```

### 07:9561

Request first conversation

```asm
; Source    M   X   Instruction       Interpretation
07:9561   8   8   LDA #$10
07:9563   8   8   TSB $1FB2         ; Latch bit 4.
07:9566   8   8   LDA #$04
07:9568   8   8   STA $03
07:956A   8   8   LDA #$1A
07:956C   8   8   STA $0008         ; Pass conversation $1A through scratch $0008.
07:956F   8   8   JSL $02FCB1       ; Start text service.
07:9573   8   8   RTS
```

### 07:9574

Wait for conversation

```asm
; Source    M   X   Instruction       Interpretation
07:9574   8   8   LDA $1F3F         ; Wait while bit 7 of $1F3F is set.
07:9577   8   8   BMI $07:9581
07:9579   8   8   LDA #$06
07:957B   8   8   STA $03
07:957D   8   8   LDA #$02
07:957F   8   8   STA $39           ; First increment in two fill calls.
07:9581   8   8   RTS
```

### 07:9582

Fill HP in two-call steps

```asm
; Source    M   X   Instruction       Interpretation
07:9582   8   8   DEC $39
07:9584   8   8   BNE $07:95B6
07:9586   8   8   LDA #$02
07:9588   8   8   STA $39           ; Reload before checking current health.
07:958A   8   8   LDA $27
07:958C   8   8   AND #$7F
07:958E   8   8   CMP #$20
07:9590   8   8   BEQ $07:959E      ; Unlock only on another expiry after reaching 32.
07:9592   8   8   INC A
07:9593   8   8   ORA #$80
07:9595   8   8   STA $27           ; Reassert bit 7 when writing each increment.
07:9597   8   8   LDA #$15
07:9599   8   8   JSL $01802B
07:959D   8   8   RTS
```

### 07:959E

Unlock and arm combat

```asm
; Source    M   X   Instruction       Interpretation
07:959E   8   8   LDA #$02
07:95A0   8   8   STA $01           ; Switch to active mode with both inner offsets zero.
07:95A2   8   8   STZ $02
07:95A4   8   8   STZ $03
07:95A6   8   8   LDA #$04
07:95A8   8   8   STA $3B
07:95AA   8   8   STA $39
07:95AC   8   8   JSL $04D1EF       ; Release player control.
07:95B0   8   8   LDA #$1A
07:95B2   8   8   JSL $0084BC
07:95B6   8   8   RTS
```

### 07:95B7

Live combat and hit precedence

```asm
; Source    M   X   Instruction       Interpretation
07:95B7   8   8   JSL $04D8D5       ; Shared player-health gate.
07:95BB   8   8   JSL $02DF64       ; Service flash countdown and receiver recovery.
07:95BF   8   8   LDX $02
07:95C1   8   8   JSR ($9613,X)     ; Call the sole combat family at offset zero.
07:95C4   8   8   JSL $04CB74       ; Weapon scan precedes body contact.
07:95C8   8   8   BMI $07:95EA      ; Negative result breaks armor.
07:95CA   8   8   BNE $07:95D6      ; Positive result skips the player scan.
07:95CC   8   8   LDA $27
07:95CE   8   8   BEQ $07:95EA      ; Zero raw HP also breaks armor.
07:95D0   8   8   JSL $04CB31       ; Check player contact on the surviving no-hit path.
07:95D4   8   8   BRA $07:95FC
```

### 07:95D6

Surviving weapon response

```asm
; Source    M   X   Instruction       Interpretation
07:95D6   8   8   LDA #$21
07:95D8   8   8   JSL $018000
07:95DC   8   8   LDA #$3C
07:95DE   8   8   STA $37           ; Start 60-count flash.
07:95E0   8   8   LDA #$01
07:95E2   8   8   STA $28           ; Temporary receiver 1.
07:95E4   8   8   LDA #$0E
07:95E6   8   8   TRB $11           ; Clear bits 1 through 3 of the live flags.
07:95E8   8   8   BRA $07:95FC
```

### 07:95EA

Wreck setup and shared active tail

```asm
; Source    M   X   Instruction       Interpretation
07:95EA   8   8   LDA #$04
07:95EC   8   8   STA $01           ; Signal the rider by setting mode 4.
07:95EE   8   8   STZ $3B
07:95F0   8   8   STZ $02
07:95F2   8   8   STZ $03
07:95F4   8   8   LDA #$60
07:95F6   8   8   STA $39           ; Initialize 96-count wreck.
07:95F8   8   8   JSL $04D1CA       ; Lock player control.
07:95FC   8   8   LDA $01           ; Ordinary combat and surviving hits rejoin here.
07:95FE   8   8   STA $1F54
07:9601   8   8   LDA $02
07:9603   8   8   STA $1F55
07:9606   8   8   LDA $03
07:9608   8   8   STA $1F56         ; Publish mode, step and action to $1F54..56.
07:960B   8   8   JSL $02D636       ; Submit before advancing animation.
07:960F   8   8   JML $04B94A
```

### 07:9615

Combat actions

```asm
; Source    M   X   Instruction       Interpretation
07:9615   8   8   LDX $03           ; Index by even action offsets 0 through 8.
07:9617   8   8   JMP ($961A,X)
```

### 07:9624

Choose approach direction

```asm
; Source    M   X   Instruction       Interpretation
07:9624   8   8   JSL $02E13F       ; Face the current player.
07:9628   8   8   LDA $11
07:962A   8   8   BIT #$40
07:962C   8   8   BEQ $07:9636      ; Bit 6 clear selects left.
07:962E   8   8   LDA #$28
07:9630   8   8   STA $1A           ; Right seed is +40 subpixels.
07:9632   8   8   STZ $1B
07:9634   8   8   BRA $07:963E
```

### 07:9636

Start approach

```asm
; Source    M   X   Instruction       Interpretation
07:9636   8   8   LDA #$C0
07:9638   8   8   STA $1A
07:963A   8   8   LDA #$FF
07:963C   8   8   STA $1B           ; Left seed is -64 subpixels.
07:963E   8   8   LDA #$02
07:9640   8   8   STA $03           ; Both orientations enter approach.
07:9642   8   8   LDA #$06
07:9644   8   8   STA $36           ; Publish animation 6 for the rider.
07:9646   8   8   JSL $04B967
07:964A   8   8   LDA #$31
07:964C   8   8   JSL $01802B
07:9650   8   8   RTS
```

### 07:9651

Range gate, movement and brake

```asm
; Source    M   X   Instruction       Interpretation
07:9651   8   8   LDY #$30
07:9653   8   8   JSL $02DA99       ; Y = 48. Carry clear means delta X in [-48,48).
07:9657   8   8   BCC $07:966D      ; Inside range, skip movement.
07:9659   8   8   JSL $02D78E       ; Move using the prior velocity.
07:965D   8   8   JSR $9735         ; Change velocity for the next update.
07:9660   8   8   JSR $9710         ; Request periodic effect.
07:9663   8   8   JSL $04C0F7       ; Resolve terrain before examining side flags.
07:9667   8   8   LDA $2B
07:9669   8   8   BIT #$03
07:966B   8   8   BEQ $07:9679      ; Keep approaching if neither low bit is set.
07:966D   8   8   LDA #$04
07:966F   8   8   STA $03
07:9671   8   8   LDA #$07
07:9673   8   8   STA $36           ; Brake uses selector 7. No explicit velocity clear here.
07:9675   8   8   JSL $04B967
07:9679   8   8   RTS
```

### 02:DA99

Shared horizontal range calculation

```asm
; Source    M   X   Instruction       Interpretation
02:DA99   8   8   PHP
02:DA9A   8   8   REP #$20
02:DA9C  16   8   TYA
02:DA9D  16   8   AND #$00FF        ; Zero-extend radius Y.
02:DAA0  16   8   STA $0000
02:DAA3  16   8   ASL A
02:DAA4  16   8   STA $0002         ; Double the radius.
02:DAA7  16   8   LDA $09DD
02:DAAA  16   8   SEC
02:DAAB  16   8   SBC $05           ; Player integer X minus actor integer X.
02:DAAD  16   8   CLC
02:DAAE  16   8   ADC $0000
02:DAB1  16   8   CMP $0002
02:DAB4  16   8   BCS $02:DAD8      ; Unsigned comparison of delta plus radius with full width.
02:DAB6  16   8   BRA $02:DAD5
```

### 02:DAD5

Restore caller widths

```asm
; Source    M   X   Instruction       Interpretation
02:DAD5  16   8   PLP               ; Restore saved P before setting carry.
```

### 02:DAD6

Return range result

```asm
; Source    M   X   Instruction       Interpretation
02:DAD6   8   8   CLC               ; Return carry clear.
02:DAD7   8   8   RTL
```

### 02:DAD8

Restore caller widths

```asm
; Source    M   X   Instruction       Interpretation
02:DAD8  16   8   PLP               ; Restore saved P before setting carry.
```

### 02:DAD9

Return range result

```asm
; Source    M   X   Instruction       Interpretation
02:DAD9   8   8   SEC               ; Return carry set.
02:DADA   8   8   RTL
```

### 07:967A

Brake to punch

```asm
; Source    M   X   Instruction       Interpretation
07:967A   8   8   LDA $0F
07:967C   8   8   BPL $07:9692      ; Wait for animation bit 7.
07:967E   8   8   LDA #$06          ; A close repeat attack enters here directly.
07:9680   8   8   STA $03
07:9682   8   8   LDA #$02
07:9684   8   8   STA $36           ; Publish selector 2.
07:9686   8   8   JSL $04B967
07:968A   8   8   STZ $35           ; Arm exactly one attempt.
07:968C   8   8   LDA #$34
07:968E   8   8   JSL $01802B
07:9692   8   8   RTS
```

### 07:9693

Create punch once, then await completion

```asm
; Source    M   X   Instruction       Interpretation
07:9693   8   8   LDA $35
07:9695   8   8   BNE $07:969C
07:9697   8   8   INC $35           ; Latch before allocation. Failure cannot retry during this action.
07:9699   8   8   JSR $9778         ; Create projectile $2B/0.
07:969C   8   8   LDA $0F
07:969E   8   8   BPL $07:96BB      ; Remain until animation bit 7.
07:96A0   8   8   LDA #$08
07:96A2   8   8   STA $03
07:96A4   8   8   LDA $09DA
07:96A7   8   8   CMP #$74
07:96A9   8   8   BEQ $07:96AF      ; Use longer delay for player byte $09DA equal to $74.
07:96AB   8   8   LDA #$3C          ; Default is 60.
07:96AD   8   8   BRA $07:96B1
```

### 07:96AF

Begin recovery

```asm
; Source    M   X   Instruction       Interpretation
07:96AF   8   8   LDA #$78          ; Exceptional delay is 120.
07:96B1   8   8   STA $39           ; Save countdown and return to selector zero.
07:96B3   8   8   LDA #$00
07:96B5   8   8   STA $36
07:96B7   8   8   JSL $04B967
07:96BB   8   8   RTS
```

### 07:96BC

Recovery expiration

```asm
; Source    M   X   Instruction       Interpretation
07:96BC   8   8   DEC $39
07:96BE   8   8   BNE $07:96BB
07:96C0   8   8   LDY #$30
07:96C2   8   8   JSL $02DA99       ; Repeat the same horizontal range test.
07:96C6   8   8   BCS $07:96CF      ; Outside the window, restart approach next call.
07:96C8   8   8   JSL $02E13F       ; Inside the window, face again and repeat punch.
07:96CC   8   8   JMP $967E
```

### 07:96CF

Leave recovery

```asm
; Source    M   X   Instruction       Interpretation
07:96CF   8   8   STZ $03           ; Return to action zero.
07:96D1   8   8   RTS
```

### 07:96D2

Wreck countdown and flicker

```asm
; Source    M   X   Instruction       Interpretation
07:96D2   8   8   DEC $39
07:96D4   8   8   LDA $39
07:96D6   8   8   BEQ $07:970C      ; Zero retires immediately.
07:96D8   8   8   BIT #$07
07:96DA   8   8   BNE $07:96F9      ; Trigger the effect at nonzero multiples of eight.
07:96DC   8   8   REP #$20
07:96DE  16   8   LDA #$FFF9
07:96E1  16   8   STA $0000
07:96E4  16   8   STZ $0002
07:96E7  16   8   LDA #$001F
07:96EA  16   8   STA $0004
07:96ED  16   8   STA $0006
07:96F0  16   8   SEP #$20
07:96F2   8   8   STZ $0008
07:96F5   8   8   JSL $04D6FB       ; Pass words -7,0,31,31 and byte zero. Eleven requests at 88 through 8.
07:96F9   8   8   LDA $39
07:96FB   8   8   CMP #$14
07:96FD   8   8   BPL $07:9704      ; Remaining values 20 or higher submit on even counts.
07:96FF   8   8   AND #$03
07:9701   8   8   BEQ $07:9708      ; Below 20 submit at 16,12,8,4.
07:9703   8   8   RTL
```

### 07:9704

Wreck submission

```asm
; Source    M   X   Instruction       Interpretation
07:9704   8   8   AND #$01
07:9706   8   8   BNE $07:9703
07:9708   8   8   JML $02D636       ; 42 possible submissions over the nonzero countdown.
```

### 07:970C

Retire wreck

```asm
; Source    M   X   Instruction       Interpretation
07:970C   8   8   JML $02D928       ; Enemy release service.
```

### 07:9710

Periodic approach effect

```asm
; Source    M   X   Instruction       Interpretation
07:9710   8   8   LDA $09CC
07:9713   8   8   AND #$03
07:9715   8   8   BNE $07:9734      ; Only when the low two clock bits are zero.
07:9717   8   8   REP #$20
07:9719  16   8   LDA #$0010
07:971C  16   8   STA $0000
07:971F  16   8   LDA #$0020
07:9722  16   8   STA $0002
07:9725  16   8   STZ $0004
07:9728  16   8   LDA #$00C0
07:972B  16   8   STA $0006
07:972E  16   8   SEP #$20
07:9730   8   8   JSL $02DF8A       ; Scratch words 16,32,0,192.
07:9734   8   8   RTS
```

### 07:9735

Right acceleration

```asm
; Source    M   X   Instruction       Interpretation
07:9735   8   8   LDA $11
07:9737   8   8   BIT #$40
07:9739   8   8   REP #$20
07:973B  16   8   BEQ $07:974C
07:973D  16   8   LDA $1A
07:973F  16   8   CMP #$0600
07:9742  16   8   BCS $07:9759      ; Test before adding 64. Seed 40 can reach 1576.
07:9744  16   8   CLC
07:9745  16   8   ADC #$0040
07:9748  16   8   STA $1A
07:974A  16   8   BRA $07:9759
```

### 07:974C

Left acceleration

```asm
; Source    M   X   Instruction       Interpretation
07:974C  16   8   LDA $1A
07:974E  16   8   CMP #$FA00
07:9751  16   8   BCC $07:9759      ; Unsigned comparison stops below $FA00. Equality still subtracts 64 for a possible -1600.
07:9753  16   8   SEC
07:9754  16   8   SBC #$0040
07:9757  16   8   STA $1A
07:9759  16   8   SEP #$20          ; Restore 8-bit A.
07:975B   8   8   RTS
```

### 07:975C

Attach rider

```asm
; Source    M   X   Instruction       Interpretation
07:975C   8   8   REP #$10
07:975E   8  16   JSL $02D8A7       ; Search 15 enemy slots at $0D18 with stride $40. Z means X is a free slot.
07:9762   8  16   BNE $07:9775      ; Failure exits without a retry.
07:9764   8  16   INC $0000,X
07:9767   8  16   LDA #$61
07:9769   8  16   STA $000A,X       ; Create enemy $61, subtype zero.
07:976C   8  16   STZ $000B,X
07:976F   8  16   REP #$20
07:9771  16  16   TDC
07:9772  16  16   STA $003C,X       ; Write the full parent direct page at child +$3C.
07:9775  16  16   SEP #$30
07:9777   8   8   RTS
```

### 07:9778

Emit punch

```asm
; Source    M   X   Instruction       Interpretation
07:9778   8   8   REP #$10
07:977A   8  16   JSL $02D8DE       ; Search eight projectile slots at $1318 with stride $40.
07:977E   8  16   BNE $07:979C      ; Failure consumes the attempted attack.
07:9780   8  16   INC $0000,X
07:9783   8  16   LDA #$2B
07:9785   8  16   STA $000A,X       ; Projectile ID $2B, subtype zero.
07:9788   8  16   STZ $000B,X
07:978B   8  16   LDA $11
07:978D   8  16   STA $0011,X       ; Copy facing and flags.
07:9790   8  16   REP #$20
07:9792  16  16   LDA $05
07:9794  16  16   STA $0005,X
07:9797  16  16   LDA $08
07:9799  16  16   STA $0008,X       ; Integer coordinates are copied once. No backlink is written here.
07:979C  16  16   SEP #$30
07:979E   8   8   RTS
```

### 80:DCA9

Projectile update dispatcher

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24
80:DCB3  16   8   SEP #$20
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Doubled projectile ID selects a bank $80 veneer.
```

### 80:FA10

Punch family veneer

```asm
; Source    M   X   Instruction       Interpretation
80:FA10   8   8   JSL $39AE36       ; Long call to projectile family $2B.
80:FA14   8   8   RTS
```

### 39:AE36

Projectile family

```asm
; Source    M   X   Instruction       Interpretation
39:AE36   8   8   LDX $0B           ; The armor explicitly initializes subtype zero.
39:AE38   8   8   JMP ($AE3B,X)
```

### 39:AE43

Punch mode

```asm
; Source    M   X   Instruction       Interpretation
39:AE43   8   8   LDX $01           ; Select initialization or active update.
39:AE45   8   8   JMP ($AE48,X)
```

### 39:AE7A

Initialize contact volume

```asm
; Source    M   X   Instruction       Interpretation
39:AE7A   8   8   LDA #$02
39:AE7C   8   8   STA $01
39:AE7E   8   8   LDA #$EA
39:AE80   8   8   STA $20
39:AE82   8   8   LDA #$F2
39:AE84   8   8   STA $21           ; Build +$20 from two byte stores. $06:F2EA gives signed offsets (-40,4) and half-extents (20,12).
39:AE86   8   8   LDA #$04
39:AE88   8   8   STA $26           ; Nominal contact amount 4.
39:AE8A   8   8   STA $27
39:AE8C   8   8   LDA #$02
39:AE8E   8   8   STA $28           ; Receiver 2.
39:AE90   8   8   LDA #$0A
39:AE92   8   8   STA $39           ; Ten decrements during active collision passes.
39:AE94   8   8   STZ $3A
39:AE96   8   8   RTL
```

### 39:AE97

Active punch step

```asm
; Source    M   X   Instruction       Interpretation
39:AE97   8   8   LDX $02           ; Three step offsets for probing, holding and ordinary expiry.
39:AE99   8   8   JMP ($AE9C,X)
```

### 39:AEA2

Check terrain ahead

```asm
; Source    M   X   Instruction       Interpretation
39:AEA2   8   8   LDY #$C4
39:AEA4   8   8   LDA $11
39:AEA6   8   8   BIT #$40
39:AEA8   8   8   BEQ $39:AEAC
39:AEAA   8   8   LDY #$3C
39:AEAC   8   8   STY $29           ; Set horizontal probe offset to -60 or +60 according to bit 6. Vertical offset is zero.
39:AEAE   8   8   STZ $2A
39:AEB0   8   8   JSL $04BE4F
39:AEB4   8   8   BIT #$03
39:AEB6   8   8   BEQ $39:AED7      ; No low terrain bits means no shake and no transition.
39:AEB8   8   8   LDA $0A03
39:AEBB   8   8   BIT #$03
39:AEBD   8   8   BEQ $39:AEC9      ; If $0A03 low bits are zero, proceed directly to ordinary countdown.
39:AEBF   8   8   LDA #$02
39:AEC1   8   8   STA $02           ; Otherwise enter hold on the next tick.
39:AEC3   8   8   JSL $04D1CA       ; Lock the player now.
39:AEC7   8   8   BRA $39:AECD
```

### 39:AEC9

Impact, collision order and lifetime

```asm
; Source    M   X   Instruction       Interpretation
39:AEC9   8   8   LDA #$04
39:AECB   8   8   STA $02           ; Step 4 bypasses future probes.
39:AECD   8   8   LDA #$08
39:AECF   8   8   LDX #$02
39:AED1   8   8   LDY #$01
39:AED3   8   8   JSL $04D577       ; Both wall branches request shake for eight ticks. Service entry replaces X with 3 and Y with 1.
39:AED7   8   8   LDA #$81
39:AED9   8   8   STA $0E           ; Expose temporary flags $81.
39:AEDB   8   8   JSL $04CB31       ; Player contact first.
39:AEDF   8   8   JSL $04CB74       ; Weapon check second.
39:AEE3   8   8   STZ $0E           ; Clear the temporary flags.
39:AEE5   8   8   DEC $39
39:AEE7   8   8   BEQ $39:AEEA      ; Retire at zero even on a transition tick.
39:AEE9   8   8   RTL
```

### 39:AEEA

Retire punch

```asm
; Source    M   X   Instruction       Interpretation
39:AEEA   8   8   JML $02D933       ; Projectile release service.
```

### 39:AEEE

Hold player control

```asm
; Source    M   X   Instruction       Interpretation
39:AEEE   8   8   LDA $09E0         ; Test the low byte of player Y only.
39:AEF1   8   8   CMP #$90
39:AEF3   8   8   BCC $39:AEFF      ; Below $90 the timer and collision passes are bypassed.
39:AEF5   8   8   LDA #$04
39:AEF7   8   8   STA $02
39:AEF9   8   8   JSL $04D1EF       ; Release and immediately retire on the threshold branch.
39:AEFD   8   8   BRA $39:AEEA
```

### 39:AEFF

Remain in hold

```asm
; Source    M   X   Instruction       Interpretation
39:AEFF   8   8   RTL               ; No local timeout.
```

### 04:D577

Shake entry used by punch

```asm
; Source    M   X   Instruction       Interpretation
04:D577   8   8   PHP
04:D578   8   8   SEP #$30
04:D57A   8   8   LDX #$03          ; Replace caller X = 2 with 3.
04:D57C   8   8   LDY #$01          ; Force Y = 1.
04:D57E   8   8   BRA $04:D583
```

### 04:D583

Publish shake parameters

```asm
; Source    M   X   Instruction       Interpretation
04:D583   8   8   STA $1E89         ; Duration from A.
04:D586   8   8   STX $1E92         ; Store the effective X parameter.
04:D589   8   8   STY $1E8E
04:D58C   8   8   STY $1E90
04:D58F   8   8   STZ $1E94
04:D592   8   8   LDA #$01
04:D594   8   8   TSB $1E88         ; Set shake bit zero.
04:D597   8   8   PLP
```

### 04:D598

Shake return

```asm
; Source    M   X   Instruction       Interpretation
04:D598   8   8   RTL               ; Resume the punch caller.
```

### 04:CC6C

Resolve slot shape X in the overlap service

```asm
; Source    M   X   Instruction       Interpretation
04:CC6C   8  16   REP #$20
04:CC6E  16  16   PHX
04:CC6F  16  16   LDA $0005,X
04:CC72  16  16   STA $0004
04:CC75  16  16   LDA $0008,X
04:CC78  16  16   STA $0006
04:CC7B  16  16   LDA $05
04:CC7D  16  16   STA $000C         ; Save current slot integer X.
04:CC80  16  16   LDA $08
04:CC82  16  16   STA $000E
04:CC85  16  16   SEP #$20
04:CC87   8  16   LDA $0011,X
04:CC8A   8  16   STA $0008
04:CC8D   8  16   LDA $11
04:CC8F   8  16   STA $0009         ; Save slot flags at byte $0009.
04:CC92   8  16   LDY $0020,X
04:CC95   8  16   LDX $20           ; X receives the slot descriptor word.
04:CC97   8  16   PHD
04:CC98   8  16   PEA $0000
04:CC9B   8  16   PLD               ; Add the two half-widths.
04:CC9C   8  16   LDA $0002,X
04:CC9F   8  16   CLC
04:CCA0   8  16   ADC $0002,Y
04:CCA3   8  16   STA $00
04:CCA5   8  16   STZ $01
04:CCA7   8  16   LDA $0003,X
04:CCAA   8  16   CLC
04:CCAB   8  16   ADC $0003,Y
04:CCAE   8  16   STA $02
04:CCB0   8  16   STZ $03
04:CCB2   8  16   REP #$21          ; Use 16-bit A and clear carry.
04:CCB4  16  16   LDA $0000,Y
04:CCB7  16  16   AND #$00FF
04:CCBA  16  16   BIT #$0080
04:CCBD  16  16   BEQ $04:CCC2
04:CCBF  16  16   ORA #$FF00
04:CCC2  16  16   BIT $07
04:CCC4  16  16   BVC $04:CCCA
04:CCC6  16  16   EOR #$FFFF
04:CCC9  16  16   INC A
04:CCCA  16  16   STA $0A
04:CCCC  16  16   STZ $10
04:CCCE  16  16   LDA $0000,X       ; Sign-extend the first byte of the current descriptor.
04:CCD1  16  16   AND #$00FF
04:CCD4  16  16   BIT #$0080
04:CCD7  16  16   BEQ $04:CCDC
04:CCD9  16  16   ORA #$FF00
04:CCDC  16  16   BIT $08           ; BIT over $08..09 puts the current flags bit 6 in V.
04:CCDE  16  16   BVC $04:CCE4
04:CCE0  16  16   EOR #$FFFF        ; Negate the displacement if facing right.
04:CCE3  16  16   INC A
04:CCE4  16  16   ADC $0C           ; Add to slot X. Punch center is 40 pixels from the slot, the terrain probe is 60.
```

### 04:CD6A

Player contact amount in the shared path

```asm
; Source    M   X   Instruction       Interpretation
04:CD6A   8  16   SEP #$20
04:CD6C   8  16   REP #$10
04:CD6E   8  16   LDA $26           ; Read local nominal contact damage.
04:CD70   8  16   BEQ $04:CD65
04:CD72   8  16   BMI $04:CD65
04:CD74   8  16   INC $0A08
04:CD77   8  16   INC $0A62
04:CD7A   8  16   LDA $26
04:CD7C   8  16   STA $0000         ; Pass the positive amount to the remaining damage logic.
04:CD7F   8  16   STZ $0001
```

### 05:A2D2

Enemy $61 subtype dispatch

```asm
; Source    M   X   Instruction       Interpretation
05:A2D2   8   8   LDX $0B           ; Selector starts at 0 and changes to 2 after landing and scene completion.
05:A2D4   8   8   JMP ($A2D7,X)
```

### 05:A2DB

Rider mode

```asm
; Source    M   X   Instruction       Interpretation
05:A2DB   8   8   LDX $01           ; Select initial setup, follow, or ejection sequence.
05:A2DD   8   8   JMP ($A2E0,X)
```

### 05:A308

Initialize rider, follow armor and detect wreck

```asm
; Source    M   X   Instruction       Interpretation
05:A308   8   8   LDA #$06
05:A30A   8   8   STA $12
05:A30C   8   8   LDA #$04
05:A30E   8   8   STA $26
05:A310   8   8   LDA #$75
05:A312   8   8   STA $16
05:A314   8   8   LDA #$80
05:A316   8   8   STA $18
05:A318   8   8   LDA #$02
05:A31A   8   8   STA $01           ; Set follow mode and continue into its code on the initial call.
05:A31C   8   8   LDA #$01
05:A31E   8   8   STA $28
05:A320   8   8   LDA #$29
05:A322   8   8   STA $11
05:A324   8   8   STA $38
05:A326   8   8   JSL $02E13F
05:A32A   8   8   LDA #$FF
05:A32C   8   8   STA $34           ; Force initial selector change detection.
05:A32E   8   8   LDA #$BB
05:A330   8   8   STA $20
05:A332   8   8   LDA #$ED
05:A334   8   8   STA $21           ; Construct descriptor $EDBB.
05:A336   8   8   REP #$30
05:A338  16  16   LDX $3C           ; Use the 16-bit parent pointer from the allocation.
05:A33A  16  16   LDA $0005,X
05:A33D  16  16   STA $05
05:A33F  16  16   LDA $0008,X
05:A342  16  16   STA $08           ; Copy integer coordinates.
05:A344  16  16   SEP #$20
05:A346   8  16   LDA $0011,X
05:A349   8  16   AND #$F9
05:A34B   8  16   BIT #$0E
05:A34D   8  16   BEQ $05:A351
05:A34F   8  16   ORA $38
05:A351   8  16   STA $11           ; Copy parent flags with bits 1 and 2 removed, OR in the saved flags if bit 3 remains set.
05:A353   8  16   LDA $0001,X
05:A356   8  16   CMP #$04
05:A358   8  16   BNE $05:A370      ; Parent mode 4 triggers ejection.
05:A35A   8  16   STA $01           ; Adopt mode 4 locally.
05:A35C   8  16   STZ $02
05:A35E   8  16   INC $1F45         ; Increment $1F45 and $1F4F.
05:A361   8  16   INC $1F4F
05:A364   8  16   JSL $04D4BF       ; Shared cleanup uses 16-bit operations and returns to 8-bit widths.
```

### 05:A368

Start departure from the wreck

```asm
; Source    M   X   Instruction       Interpretation
05:A368   8   8   LDA #$11
05:A36A   8   8   JSL $04B967       ; Request rider animation $11.
05:A36E   8   8   BRA $05:A37F
```

### 05:A370

Synchronize attached rider

```asm
; Source    M   X   Instruction       Interpretation
05:A370   8  16   LDA $0036,X       ; Read the parent's animation selector using the retained 16-bit index.
05:A373   8  16   SEP #$10
05:A375   8   8   CMP $34
05:A377   8   8   BEQ $05:A37F      ; Avoid resetting the animation every update.
05:A379   8   8   STA $34           ; Cache the new selector.
05:A37B   8   8   JSL $04B967
05:A37F   8   8   JSL $02D636       ; Both paths submit the rider.
05:A383   8   8   JML $04B94A
```

### 05:A387

Ejection step

```asm
; Source    M   X   Instruction       Interpretation
05:A387   8   8   LDX $02           ; Dispatch by even byte offsets from 0 through $0A.
05:A389   8   8   JMP ($A38C,X)
```

### 05:A398

Reacquire player before launch

```asm
; Source    M   X   Instruction       Interpretation
05:A398   8   8   JSL $02E13F       ; Face the current player again.
05:A39C   8   8   LDA $11
05:A39E   8   8   BIT #$40
05:A3A0   8   8   BEQ $05:A3A6      ; Facing right selects a negative launch X speed.
05:A3A2   8   8   LDA #$FF
05:A3A4   8   8   BRA $05:A3A8
```

### 05:A3A6

Set launch parameters

```asm
; Source    M   X   Instruction       Interpretation
05:A3A6   8   8   LDA #$01
05:A3A8   8   8   STA $1B           ; Signed horizontal high byte, moving away from player.
05:A3AA   8   8   STZ $1A
05:A3AC   8   8   STZ $1C
05:A3AE   8   8   LDA #$06
05:A3B0   8   8   STA $1D           ; Vertical speed +6 in upward-positive convention.
05:A3B2   8   8   LDA #$40
05:A3B4   8   8   STA $1E           ; Gravity low byte $40.
05:A3B6   8   8   LDA #$02
05:A3B8   8   8   STA $02           ; Enter flight.
05:A3BA   8   8   LDA #$11
05:A3BC   8   8   JSL $04B967
05:A3C0   8   8   JMP $A3EA
```

### 05:A3C3

Airborne rider

```asm
; Source    M   X   Instruction       Interpretation
05:A3C3   8   8   JSL $02D6F8       ; Integrate the ejection arc.
05:A3C7   8   8   JSL $04C0F7       ; Resolve terrain.
05:A3CB   8   8   LDA $2B
05:A3CD   8   8   BIT #$04
05:A3CF   8   8   BEQ $05:A3DB      ; Wait for floor bit 2.
05:A3D1   8   8   LDA #$04
05:A3D3   8   8   STA $02
05:A3D5   8   8   LDA #$12
05:A3D7   8   8   JSL $04B967       ; Select landing animation $12.
05:A3DB   8   8   JMP $A3EA
```

### 05:A3DE

Landing completion

```asm
; Source    M   X   Instruction       Interpretation
05:A3DE   8   8   LDA $0F
05:A3E0   8   8   BPL $05:A3EA      ; Advance while animation bit 7 is clear.
05:A3E2   8   8   LDA #$06
05:A3E4   8   8   STA $02
05:A3E6   8   8   JML $02D636       ; Submit without another advance on transition.
```

### 05:A3EA

Flight presentation

```asm
; Source    M   X   Instruction       Interpretation
05:A3EA   8   8   JSL $02D636
05:A3EE   8   8   JML $04B94A       ; Advance after submission.
```

### 05:A3F2

Prepare independent pilot

```asm
; Source    M   X   Instruction       Interpretation
05:A3F2   8   8   REP #$20
05:A3F4  16   8   LDA #$F228
05:A3F7  16   8   STA $31           ; Install the $F228 word.
05:A3F9  16   8   SEP #$20
05:A3FB   8   8   STZ $18
05:A3FD   8   8   LDA #$76
05:A3FF   8   8   STA $16           ; Switch identifier at +$16 to $76.
05:A401   8   8   LDA $11
05:A403   8   8   AND #$F8
05:A405   8   8   STA $11           ; Clear the three low flag bits.
05:A407   8   8   LDA #$08
05:A409   8   8   STA $02           ; Move to timed wait.
05:A40B   8   8   LDA #$00
05:A40D   8   8   JSL $04B967
05:A411   8   8   JSL $02D636
05:A415   8   8   JSL $04B94A
05:A419   8   8   JSL $04BCA2
05:A41D   8   8   LDA #$30
05:A41F   8   8   STA $18
05:A421   8   8   LDA #$3C
05:A423   8   8   STA $39           ; Set 60-count delay.
05:A425   8   8   RTL
```

### 05:A426

Wait and request scene change

```asm
; Source    M   X   Instruction       Interpretation
05:A426   8   8   DEC $39
05:A428   8   8   BNE $05:A437
05:A42A   8   8   LDA #$0A
05:A42C   8   8   STA $02           ; Advance to the final wait.
05:A42E   8   8   LDA #$07
05:A430   8   8   STA $1F18         ; Write 7 to $1F18.
05:A433   8   8   JSL $00B1DC       ; Call shared scene service.
05:A437   8   8   JML $02D636
```

### 05:A43B

Switch the same slot to pilot mode

```asm
; Source    M   X   Instruction       Interpretation
05:A43B   8   8   LDA $0040
05:A43E   8   8   BNE $05:A437      ; Wait while $0040 is nonzero.
05:A440   8   8   STZ $01           ; Clear mode, step and action.
05:A442   8   8   STZ $02
05:A444   8   8   STZ $03
05:A446   8   8   LDA #$02
05:A448   8   8   STA $0B           ; Subtype 2 dispatches to $05:A44C on the next update.
05:A44A   8   8   BRA $05:A437
```

## Sources

- `docs/bosses/encounters/X3-VileFortress.md`
- `docs/levels/native-stage-variants.md`
- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/09.xlevel`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Bosses.X3/Controllers/VileFortressControl.cs`
- `XSharp.Bosses.X3/Controllers/VileMkIIControl.cs`
- `XSharp.Bosses.X3/VileMkII.cs`
- `XSharp.Bosses.X3/VileMkIIShot.cs`
- `XSharp/Engine/Entities/Entity.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharpShared/Math/Fixed/Geometry/Box.cs`
- `XSharp.Tests/VileMkIITests.cs`

## Open questions

- Static review of the supplied X3 revision. The stage tuple matches the stage and subtype guard in Module.cs. There is no default actor $61 placement. Its child link depends on successful allocation. Scheduler order, losing that slot, scene state and actual gameplay reachability remain untested. Review ends at the switch to $61/2.
- VileFortressControl.AdvanceFortress starts the oscillator after the 30 decrements and always enters Dialogue. Native takes a separate zero-test update and has a $1FB2 bit 4 bypass. From zero HP the two fill paths require 66 or 184 fill calls, including the final expiry without an increment. The managed punch recovery is fixed at 60. Native also allows 120 for $09DA = $74.
- KangarooUsesHalfOpenRangeAndAsymmetricVelocity covers the same half-open window and unequal initial speeds. The managed approach clamps room X to 48 or 208 and clears vx when braking. Native consults terrain and has no local velocity reset in the brake transition. Terrain effects and exact positions require traces.
- The 38 entries in VileMkIIControl.Damage(true,...) match the row at $06:E4A5 + word($06:E4DD) = $06:E8C7. The armor profile gives nominal contact 2. VileMkII.cs uses 4 for ordinary fortress contact before checking weapons. Native scans weapons first and suppresses this player check after an accepted hit. Final HP loss depends on shared damage processing.
- VileMkIIShot.GetHitbox uses local centers +/-60, the native terrain probe distance. Native $06:F2EA instead centers the hit volume at +/-40. The managed shot sets default direction left and supplies its own direction-dependent box. Entity.Hitbox mirrors again for right facing, predicting a center at X - 60 in both directions on the normal live path. Verify world coordinates for both facings.
- VileMkIIShot.OnThink gives weapons precedence and counts down unconditionally while active. Native checks player first and has a wall-dependent control lock that bypasses the timer while the low Y byte is below $90. No runtime evidence establishes which walls and player states reach that branch.
- BreakArmor uses vehicle facing within one managed controller and AdvanceFortress lands at Y = 168. The native rider reacquires player direction on launch and checks a floor flag while the wreck updates separately. Exact ejection timing and the pilot encounter after the handoff were not replayed.
