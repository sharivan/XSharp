# X2 — Bubble Crab projectile $09 links, spread and summon shields

The $FA37 pool contains eight $40-byte projectile slots. Three constructors produce ID $09 with roles $00, $04 or $06. The attached shot acknowledges launch through its own secondary state, the spread consumes five vector rows even on failures, and a separate enemy slot must secure a shield projectile to survive initialization. A normal clear releases shields while a negative signal also queues spread explosions.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile at D | +$00 | 1 | Activity. The ordinary scan uses eight records starting at $1318. | `80:D162`, `80:D184`, `00:DB69` |
| Projectile at D | +$01 | 1 | Even phase offset local to each role. | `07:E5E2`, `07:E695`, `07:E6D2`, `07:E77C`, `07:E796` |
| Projectile at D | +$02 | 1 | Linked-shot substate doubles as detachment acknowledgement. Burst selection clears it again. | `07:C807`, `07:E63C`, `07:E650`, `07:E697` |
| Projectile at D | +$05 | 2 | Integer X. Linked role applies the forward displacement twice. | `07:E624`, `07:E66B`, `07:E70D`, `07:E7F1` |
| Projectile at D | +$08 | 2 | Integer Y. The shield tracks the summon each update. | `07:E629`, `07:E673`, `07:E712`, `07:E7F6` |
| Projectile at D | +$0A | 1 | ID nine across three constructors. | `07:C7DA`, `07:C999`, `04:A9E7`, `80:D1BA` |
| Projectile at D | +$0B | 1 | Unscaled role offsets zero, four and six. | `07:C7DD`, `07:C99E`, `04:A9EC`, `07:E5D0` |
| Projectile at D | +$0E | 1 | Submission state, also a gate for weapon scans. | `80:D1B8`, `08:D7A8` |
| Projectile at D | +$0F | 1 | Sequence marker with bit seven tested before detachment and burst retirement. | `07:E64A`, `07:E6C0` |
| Projectile at D | +$11 | 1 | Bit six chooses linked direction. Word BIT from +$10 reads this bit into V. | `07:E606`, `07:E619`, `07:E65E` |
| Projectile at D | +$12 | 1 | Queue offset two for linked shots and six for the other roles. | `07:E612`, `07:E706`, `07:E7C9` |
| Projectile at D | +$16 | 1 | Common sequence group $33. | `07:E634`, `07:E71D`, `07:E7E2` |
| Projectile at D | +$1A | 2 | Signed 8.8 horizontal velocity. | `07:E675`, `07:C9A6`, `07:E751` |
| Projectile at D | +$1C | 2 | Signed 8.8 upward velocity. | `07:E67A`, `00:D9AB`, `07:C9AC`, `07:E73F` |
| Projectile at D | +$1E | 1 | Unsigned upward acceleration for the linked shot. | `07:E654`, `00:D9A4` |
| Projectile at D | +$20 | 2 | Role descriptor word $DEB6, $DEC0 or $DECA. | `07:E62E`, `07:E717`, `07:E7DC` |
| Projectile at D | +$22 | 4 | Prior integer coordinates saved on the ordinary pass only. | `80:D1AE`, `80:D1B2` |
| Projectile at D | +$26 | 1 | Contact damage two. | `07:E60E`, `07:E702`, `07:E7C5` |
| Projectile at D | +$27 | 1 | Twelve HP for the linked shot, three for spread or shield. Hit checks mask off bit seven. | `07:E60A`, `07:E6FE`, `07:E7C1`, `07:E774`, `07:E80A` |
| Projectile at D | +$28 | 1 | Temporary class three during the indexed role call. | `07:E5E0`, `07:E5E7`, `07:E6D0`, `07:E6D7`, `07:E794`, `07:E79B` |
| Projectile at D | +$2B | 1 | Spread collision bits. Mask $0C negates vertical velocity and $03 negates horizontal velocity. | `07:E731`, `07:E743` |
| Projectile at D | +$30 | 1 | Projectile-local exclusion byte for the weapon scan. | `07:E7CB`, `08:D7A4` |
| Projectile at D | +$37 | 2 | Owner address. Linked and spread slots reference the body. Shields reference summoned enemies. | `07:C7E3`, `07:C9BA`, `04:A9FB`, `07:E5F2`, `07:E6E2`, `07:E7EC` |
| Projectile at D | +$39 | 1 | Saved spread attribute bits. | `07:E6FA`, `07:E725` |
| Boss record | +$3C | 2 | Reciprocal address for the linked shot only. | `07:C7D3`, `07:C805` |
| Summoned enemy | +$30 | 1 | Protection latch set by both participants and tested after movement. | `04:AA49`, `07:E7AE`, `04:AA62`, `07:E814` |
| Summoned enemy | +$33 | 2 | Body link installed at enemy creation. | `07:C941`, `04:AA07` |
| WRAM bank $7F | $CD90 | 1 | Count of successful shield reservations pending retirement. | `07:C12F`, `07:C8E0`, `04:A9F4`, `07:E82F` |
| WRAM bank $7F | $CD91 | 1 | Zero permits normal operation. One clears shields and $FF also queues spread explosions. | `07:C133`, `07:C352`, `07:C8DC`, `07:C8E8`, `07:C97C`, `07:E760`, `07:E7FA` |
| ROM data bank $06 | $C688 | 20 | Five signed horizontal and upward velocity pairs in subpixels per update. The rows are (-672,320), (-448,608), (-160,744), (160,744) and (448,608). | `07:C9A3`, `07:C9A9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA49` | `C5 FA` | `80` | `80:FAC5` | `80:D1BE` | ID $09 contributes $12 to $FA37 in bank $80. |
| `07:C799` | `A1 C7` | `07` | `07:C7A1` | `07:C796` | Shot step offset $00 selects orientation setup. |
| `07:C79B` | `BF C7` | `07` | `07:C7BF` | `07:C796` | Shot step offset $02 selects launch gate. |
| `07:C79D` | `03 C8` | `07` | `07:C803` | `07:C796` | Shot step offset $04 selects acknowledgement wait. |
| `07:C79F` | `1D C8` | `07` | `07:C81D` | `07:C796` | Shot step offset $06 selects recovery. |
| `07:C8A6` | `B4 C8` | `07` | `07:C8B4` | `07:C8A3` | Summon step offset $00 selects count gate. |
| `07:C8A8` | `D6 C8` | `07` | `07:C8D6` | `07:C8A3` | Summon step offset $02 selects clear gate. |
| `07:C8AA` | `FF C8` | `07` | `07:C8FF` | `07:C8A3` | Summon step offset $04 selects summon attempt. |
| `07:C8AC` | `63 C9` | `07` | `07:C963` | `07:C8A3` | Summon step offset $06 selects summon recovery. |
| `07:C8AE` | `70 C9` | `07` | `07:C970` | `07:C8A3` | Summon step offset $08 selects spread setup. |
| `07:C8B0` | `80 C9` | `07` | `07:C980` | `07:C8A3` | Summon step offset $0A selects spread attempt. |
| `07:C8B2` | `DD C9` | `07` | `07:C9DD` | `07:C8A3` | Summon step offset $0C selects spread recovery. |
| `80:FBD8` | `17 FD` | `80` | `80:FD17` | `80:D225` | Enemy ID $25 doubles to $4A for this directory. |
| `04:A9D4` | `DA A9` | `04` | `04:A9DA` | `04:A9D0` | Summon state offset $00 selects shield allocation. |
| `04:A9D6` | `59 AA` | `04` | `04:AA59` | `04:A9D0` | Summon state offset $02 selects movement and contact. |
| `04:A9D8` | `5E AB` | `04` | `04:AB5E` | `04:A9D0` | Summon state offset $04 selects termination. |
| `04:AA91` | `99 AA` | `04` | `04:AA99` | `04:AA5F` | Summon motion offset $00 selects ascent. |
| `04:AA93` | `DF AA` | `04` | `04:AADF` | `04:AA5F` | Summon motion offset $02 selects drift. |
| `04:AA95` | `FD AA` | `04` | `04:AAFD` | `04:AA5F` | Summon motion offset $04 selects hold. |
| `04:AA97` | `0B AB` | `04` | `04:AB0B` | `04:AA5F` | Summon motion offset $06 selects released motion. |
| `07:E5D6` | `DE E5` | `07` | `07:E5DE` | `07:E5D2` | Role $00 selects the linked shot wrapper. |
| `07:E5DA` | `CE E6` | `07` | `07:E6CE` | `07:E5D2` | Role $04 selects the spread wrapper. |
| `07:E5DC` | `92 E7` | `07` | `07:E792` | `07:E5D2` | Role $06 selects the shield wrapper. |
| `07:E5EA` | `F0 E5` | `07` | `07:E5F0` | `07:E5E4` | Linked phase offset $00 selects setup. |
| `07:E5EC` | `3C E6` | `07` | `07:E63C` | `07:E5E4` | Linked phase offset $02 selects active shot. |
| `07:E5EE` | `A8 E6` | `07` | `07:E6A8` | `07:E5E4` | Linked phase offset $04 selects stationary burst. |
| `07:E646` | `4A E6` | `07` | `07:E64A` | `07:E63E` | Active substate offset $00 selects marker wait. |
| `07:E648` | `89 E6` | `07` | `07:E689` | `07:E63E` | Active substate offset $02 selects flight. |
| `07:E6B2` | `B6 E6` | `07` | `07:E6B6` | `07:E6AA` | Burst substate offset $00 selects initialization. |
| `07:E6B4` | `C0 E6` | `07` | `07:E6C0` | `07:E6AA` | Burst substate offset $02 selects marker check. |
| `07:E6DA` | `E0 E6` | `07` | `07:E6E0` | `07:E6D4` | Spread phase offset $00 selects initialization. |
| `07:E6DC` | `25 E7` | `07` | `07:E725` | `07:E6D4` | Spread phase offset $02 selects motion and hits. |
| `07:E6DE` | `89 E7` | `07` | `07:E789` | `07:E6D4` | Spread phase offset $04 selects explosion. |
| `07:E79E` | `A4 E7` | `07` | `07:E7A4` | `07:E798` | Shield phase offset $00 selects initialization. |
| `07:E7A0` | `EA E7` | `07` | `07:E7EA` | `07:E798` | Shield phase offset $02 selects follow and test. |
| `07:E7A2` | `2A E8` | `07` | `07:E82A` | `07:E798` | Shield phase offset $04 selects count and remove. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Enter through the coordinate snapshot. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Negative activity dispatches without a new snapshot. |
| `80:D194` | `59 D8 00` | encoded | `00:D859` | `80:D193` | Submit without advancing the controller. |
| `80:FAC6` | `D0 E5 07` | encoded | `07:E5D0` | `80:FAC5` | Call the common $09 role selector. |
| `07:C7CE` | `1C DB 00` | encoded | `00:DB1C` | `07:C7CD` | Reserve a projectile and return with word indexes. |
| `07:C922` | `E5 DA 00` | encoded | `00:DAE5` | `07:C921` | Search the enemy pool with word indexes on return. |
| `07:C98F` | `1C DB 00` | encoded | `00:DB1C` | `07:C98E` | Search the projectile pool. |
| `80:FD18` | `CE A9 04` | encoded | `04:A9CE` | `80:FD17` | Enter the summoned enemy state selector. |
| `04:A9DD` | `1C DB 00` | encoded | `00:DB1C` | `04:A9DC` | Request a second reservation from the projectile pool. |
| `04:AA03` | `5C DB 00` | encoded | `00:DB5C` | `04:AA02` | Clear the enemy record instead of running an unshielded setup. |
| `07:E639` | `90 C6 08` | encoded | `08:C690` | `07:E638` | Initialize sequence $18 and fall through to the same-call marker check. |
| `07:E642` | `59 D8 00` | encoded | `00:D859` | `07:E641` | Pass through visibility after the step returns. |
| `07:E681` | `90 C6 08` | encoded | `08:C690` | `07:E680` | Select flight sequence $19. |
| `07:E68A` | `A0 D9 00` | encoded | `00:D9A0` | `07:E689` | Add acceleration before applying velocity. |
| `07:E68E` | `52 D7 08` | encoded | `08:D752` | `07:E68D` | Check player contact without a subsequent weapon scan. |
| `07:E69A` | `13 D8 00` | encoded | `00:D813` | `07:E699` | The retention check still runs. |
| `07:E6A0` | `67 DB 00` | encoded | `00:DB67` | `07:E69F` | Release on range rejection. |
| `07:E6BD` | `90 C6 08` | encoded | `08:C690` | `07:E6BC` | Initialize sequence $17. |
| `07:E722` | `90 C6 08` | encoded | `08:C690` | `07:E721` | Initialize sequence $13 and fall through to movement. |
| `07:E72A` | `AF D9 00` | encoded | `00:D9AF` | `07:E729` | Integrate the supplied vector. |
| `07:E72E` | `5E CD 08` | encoded | `08:CD5E` | `07:E72D` | Resolve terrain before inspecting the contact bits. |
| `07:E767` | `52 D7 08` | encoded | `08:D752` | `07:E766` | Check player contact first. |
| `07:E76B` | `9A D7 08` | encoded | `08:D79A` | `07:E76A` | Scan for weapons next. |
| `07:E78A` | `F0 E0 08` | encoded | `08:E0F0` | `07:E789` | Request a final effect. |
| `07:E7E7` | `90 C6 08` | encoded | `08:C690` | `07:E7E6` | Initialize sequence $14 then immediately enter the follow path. |
| `07:E81C` | `13 D8 00` | encoded | `00:D813` | `07:E81B` | Test range after contact. |
| `07:E834` | `67 DB 00` | encoded | `00:DB67` | `07:E833` | Release the shield slot. |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | Test overlap. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | On overlap transfer to the hit handler. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D15A

Ordinary projectile pool scan

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; Start at $1318.
80:D15F  16   8   TCD
80:D160  16   8   SEP #$30          ; Use byte A and indexes per record.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Skip empty records.
80:D166   8   8   JSR $D1AA         ; Enter through the coordinate snapshot.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; Switch advance paths if the gate changes.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Step one $40-byte record.
80:D174  16   8   CMP #$1518        ; Stop before $1518.
80:D177  16   8   BCC $80:D15F
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Alternate projectile scan

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Skip empty records.
80:D188   8   8   BPL $80:D18F      ; Positive activity bypasses the controller.
80:D18A   8   8   JSR $D1B4         ; Negative activity dispatches without a new snapshot.
80:D18D   8   8   BRA $80:D197
```

### 80:D18F

Alternate visibility and advance

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Skip if visibility bit seven is clear.
80:D193   8   8   JSL $00D859       ; Submit without advancing the controller.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; Rejoin the ordinary scan when the gate clears.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181      ; Continue below the same upper bound.
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Snapshot and dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Copy prior integer X.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Copy prior integer Y.
80:D1B4  16   8   SEP #$20
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear the high visibility bit.
80:D1BA   8   8   LDA $0A
80:D1BC   8   8   ASL A             ; Double the local ID.
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Jump through the program-bank word and keep the scan return on the stack.
```

### 80:FAC5

Projectile bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FAC5   8   8   JSL $07E5D0       ; Call the common $09 role selector.
80:FAC9   8   8   RTS               ; Resume the slot scan.
```

### 00:DB1C

First free projectile search

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30          ; Set both widths to sixteen.
00:DB1E  16  16   LDX #$1318        ; Start at $1318.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; Both header bytes must be zero.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance $40 on an occupied slot.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; The limit admits eight records.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Return nonzero with word indexes on failure.
00:DB35   8  16   RTL
```

### 00:DAFF

Successful allocation

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Return Z set, byte A and the free word address in X.
00:DB01   8  16   RTL
```

### 00:DB67

Projectile release

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear activity and primary state.
00:DB6B  16   8   STZ $02           ; Clear the secondary state and its neighbor.
00:DB6D  16   8   STZ $0E           ; Clear visibility and marker.
00:DB6F  16   8   STZ $2C           ; Also clear the word at +$2C.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 07:C794

Body linked-shot action

```asm
; Source    M   X   Instruction       Interpretation
07:C794   8   8   LDX $3B           ; Use the current attack step directly.
07:C796   8   8   JMP ($C799,X)     ; Select an even-offset action in bank $07.
```

### 07:C7A1

Body launch marker

```asm
; Source    M   X   Instruction       Interpretation
07:C7A1   8   8   LDA #$02
07:C7A3   8   8   STA $3B           ; Advance the local step.
07:C7A5   8   8   LDA #$40
07:C7A7   8   8   TRB $11
07:C7A9   8   8   REP #$20
07:C7AB  16   8   LDA $05
07:C7AD  16   8   SEC
07:C7AE  16   8   SBC $09DD         ; Compare integer body X with the player.
07:C7B1  16   8   SEP #$20
07:C7B3   8   8   BPL $07:C7B9
07:C7B5   8   8   LDA #$40
07:C7B7   8   8   TSB $11           ; Set the orientation bit when the difference is negative.
07:C7B9   8   8   LDA #$0A
07:C7BB   8   8   JSL $08C690       ; Initialize the charge sequence.
07:C7BF   8   8   LDA $0F
07:C7C1   8   8   BPL $07:C7FC      ; Wait for the negative marker.
07:C7C3   8   8   LDA #$04
07:C7C5   8   8   STA $3B           ; Prepare to wait for the child.
07:C7C7   8   8   LDA #$0B
07:C7C9   8   8   JSL $08C690
07:C7CD   8   8   JSL $00DB1C       ; Reserve a projectile and return with word indexes.
```

### 07:C7D1

Successful two-way link

```asm
; Source    M   X   Instruction       Interpretation
07:C7D1   8  16   BNE $07:C7F0      ; A full pool branches to recovery.
07:C7D3   8  16   STX $3C           ; Keep the projectile address in the boss record.
07:C7D5   8  16   INC $0000,X
07:C7D8   8  16   LDA #$09
07:C7DA   8  16   STA $000A,X       ; Set projectile ID nine.
07:C7DD   8  16   STZ $000B,X       ; Role zero is the attached shot.
07:C7E0   8  16   REP #$20
07:C7E2  16  16   TDC
07:C7E3  16  16   STA $0037,X       ; Write the boss direct-page address into the child.
07:C7E6  16  16   SEP #$20
07:C7E8   8  16   LDA #$3F
07:C7EA   8  16   JSL $00851E
07:C7EE   8  16   BRA $07:C7FC      ; Join the width restore after the request.
```

### 07:C7F0

Failed linked-shot attempt

```asm
; Source    M   X   Instruction       Interpretation
07:C7F0   8   8   SEP #$10          ; Restore byte indexes.
07:C7F2   8   8   LDA #$0C
07:C7F4   8   8   JSL $08C690       ; Select recovery directly.
07:C7F8   8   8   LDA #$06
07:C7FA   8   8   STA $3B           ; Skip the child wait by entering step six.
07:C7FC   8   8   SEP #$10          ; Common index restore for both paths.
07:C7FE   8   8   JSL $08C673       ; Advance the body sequence.
07:C802   8   8   RTS
```

### 07:C803

Wait for detachment

```asm
; Source    M   X   Instruction       Interpretation
07:C803   8   8   REP #$10
07:C805   8  16   LDX $3C           ; Recover the child slot address.
07:C807   8  16   LDA $0002,X       ; Read the secondary byte without checking identity here.
07:C80A   8  16   SEP #$10
07:C80C   8   8   BEQ $07:C818      ; Zero leaves the body waiting.
07:C80E   8   8   LDA #$06
07:C810   8   8   STA $3B           ; Nonzero moves to recovery.
07:C812   8   8   LDA #$0C
07:C814   8   8   JSL $08C690
07:C818   8   8   JSL $08C673       ; Advance the body sequence in either case.
07:C81C   8   8   RTS
```

### 07:C12D

Body reset

```asm
; Source    M   X   Instruction       Interpretation
07:C12D   8   8   LDA #$00
07:C12F   8   8   STA $7FCD90       ; Clear the active shield count.
07:C133   8   8   STA $7FCD91       ; Clear the shared retirement request.
```

### 07:C350

Body defeat

```asm
; Source    M   X   Instruction       Interpretation
07:C350   8   8   LDA #$FF
07:C352   8   8   STA $7FCD91       ; Write $FF so both the sign test and the nonzero test succeed.
07:C356   8   8   STZ $33
07:C358   8   8   LDA #$04
07:C35A   8   8   STA $01           ; Select the next body phase.
07:C35C   8   8   STZ $02
07:C35E   8   8   STZ $03
```

### 07:C8A1

Body summon and spread action

```asm
; Source    M   X   Instruction       Interpretation
07:C8A1   8   8   LDX $3B
07:C8A3   8   8   JMP ($C8A6,X)     ; Read an action word using the raw step.
```

### 07:C8B4

Shield count limit

```asm
; Source    M   X   Instruction       Interpretation
07:C8B4   8   8   LDA $7FCD90       ; Read the current count.
07:C8B8   8   8   CMP #$03
07:C8BA   8   8   BMI $07:C8C1      ; A negative comparison result enters the HP check.
07:C8BC   8   8   LDA #$02
07:C8BE   8   8   STA $03           ; Otherwise change the body action and return.
07:C8C0   8   8   RTS
```

### 07:C8C1

Choose summon or spread

```asm
; Source    M   X   Instruction       Interpretation
07:C8C1   8   8   LDA $27
07:C8C3   8   8   AND #$7F          ; Keep the low seven HP bits.
07:C8C5   8   8   CMP #$08
07:C8C7   8   8   BPL $07:C8CC      ; At least eight continues to summon setup.
07:C8C9   8   8   BRL $07:C970      ; Lower health branches to $07:C970.
```

### 07:C8CC

Wait for existing shields to retire

```asm
; Source    M   X   Instruction       Interpretation
07:C8CC   8   8   LDA #$02
07:C8CE   8   8   STA $3B           ; Select step two.
07:C8D0   8   8   LDA #$0F
07:C8D2   8   8   JSL $08C690
07:C8D6   8   8   LDA $0F
07:C8D8   8   8   BPL $07:C8FA      ; Wait for a negative marker.
07:C8DA   8   8   LDA #$01
07:C8DC   8   8   STA $7FCD91       ; Publish the positive clear request.
07:C8E0   8   8   LDA $7FCD90
07:C8E4   8   8   BNE $07:C8FA      ; Keep waiting while any shield remains.
07:C8E6   8   8   LDA #$00
07:C8E8   8   8   STA $7FCD91       ; Withdraw the request when the count reaches zero.
07:C8EC   8   8   LDA #$04
07:C8EE   8   8   STA $3B
07:C8F0   8   8   JSL $08CB42
07:C8F4   8   8   AND #$03
07:C8F6   8   8   STA $3D           ; Store a two-bit pattern.
07:C8F8   8   8   STZ $34           ; Reset the summon attempt index.
07:C8FA   8   8   JSL $08C673
07:C8FE   8   8   RTS
```

### 07:C8FF

Gate enemy reservation

```asm
; Source    M   X   Instruction       Interpretation
07:C8FF   8   8   LDA $09CC
07:C902   8   8   AND #$0F          ; Require a zero low nibble in the global tick byte.
07:C904   8   8   BNE $07:C95E      ; Nonqualifying calls still advance the body sequence.
07:C906   8   8   LDA #$02
07:C908   8   8   STA $0000
07:C90B   8   8   STA $0006
07:C90E   8   8   REP #$20
07:C910  16   8   LDA #$FFFC
07:C913  16   8   STA $0002
07:C916  16   8   LDA #$FFF0
07:C919  16   8   STA $0004
07:C91C  16   8   SEP #$20
07:C91E   8   8   JSR $CA94         ; Run the local preparation helper.
07:C921   8   8   JSL $00DAE5       ; Search the enemy pool with word indexes on return.
```

### 07:C925

Reserve up to three crabs

```asm
; Source    M   X   Instruction       Interpretation
07:C925   8  16   BNE $07:C946      ; Failure skips the writes but consumes the attempt.
07:C927   8  16   INC $0000,X
07:C92A   8  16   LDA #$25
07:C92C   8  16   STA $000A,X       ; Set enemy ID $25 in the separate pool.
07:C92F   8  16   LDA #$00
07:C931   8  16   STA $000B,X
07:C934   8  16   LDA $3D
07:C936   8  16   STA $0036,X       ; Pass the selected pattern.
07:C939   8  16   LDA $34
07:C93B   8  16   STA $0037,X       ; Pass the current attempt index.
07:C93E   8  16   REP #$20
07:C940  16  16   TDC
07:C941  16  16   STA $0033,X       ; Link the enemy to the body.
07:C944  16  16   SEP #$20
07:C946   8  16   SEP #$10
07:C948   8   8   INC $34           ; Increment regardless of allocation outcome.
07:C94A   8   8   LDA $34
07:C94C   8   8   CMP #$03
07:C94E   8   8   BNE $07:C95E      ; Wait for the third attempt.
07:C950   8   8   LDA #$3C
07:C952   8   8   STA $34           ; Load the recovery counter with sixty.
07:C954   8   8   LDA #$12
07:C956   8   8   JSL $08C690
07:C95A   8   8   LDA #$06
07:C95C   8   8   STA $3B           ; Enter recovery step six.
07:C95E   8   8   JSL $08C673
07:C962   8   8   RTS
```

### 07:C970

Five spread vector attempts

```asm
; Source    M   X   Instruction       Interpretation
07:C970   8   8   LDA #$0A
07:C972   8   8   STA $3B           ; Select step ten.
07:C974   8   8   LDA #$0F
07:C976   8   8   JSL $08C690
07:C97A   8   8   LDA #$01
07:C97C   8   8   STA $7FCD91       ; Request a normal shield clear.
07:C980   8   8   LDA $0F
07:C982   8   8   BPL $07:C9D8      ; Wait for the negative marker before reserving slots.
07:C984   8   8   REP #$10
07:C986   8  16   LDY #$0000
07:C989   8  16   LDA #$05
07:C98B   8  16   STA $0000         ; Initialize the scratch attempt count to five.
07:C98E   8  16   JSL $00DB1C       ; Search the projectile pool.
07:C992   8  16   BNE $07:C9BF      ; A failed reservation still advances the vector index.
07:C994   8  16   INC $0000,X
07:C997   8  16   LDA #$09
07:C999   8  16   STA $000A,X       ; Use projectile ID nine.
07:C99C   8  16   LDA #$04
07:C99E   8  16   STA $000B,X       ; Role four selects the spread logic.
07:C9A1   8  16   REP #$20
07:C9A3  16  16   LDA $C688,Y       ; Read horizontal velocity from the current vector row.
07:C9A6  16  16   STA $001A,X
07:C9A9  16  16   LDA $C68A,Y       ; Read upward velocity from the same row.
07:C9AC  16  16   STA $001C,X
07:C9AF  16  16   LDA $05
07:C9B1  16  16   STA $0005,X       ; Copy integer X.
07:C9B4  16  16   LDA $08
07:C9B6  16  16   STA $0008,X       ; Copy integer Y.
07:C9B9  16  16   TDC
07:C9BA  16  16   STA $0037,X       ; Link to the attack body.
07:C9BD  16  16   SEP #$20
07:C9BF   8  16   INY               ; Advance four bytes on both outcomes.
07:C9C0   8  16   INY
07:C9C1   8  16   INY
07:C9C2   8  16   INY
07:C9C3   8  16   DEC $0000
07:C9C6   8  16   BNE $07:C98E      ; Make exactly five attempts.
07:C9C8   8  16   SEP #$10
07:C9CA   8   8   LDA #$3C
07:C9CC   8   8   STA $34           ; Set recovery to sixty.
07:C9CE   8   8   LDA #$12
07:C9D0   8   8   JSL $08C690
07:C9D4   8   8   LDA #$0C
07:C9D6   8   8   STA $3B           ; Select step twelve.
07:C9D8   8   8   JSL $08C673
07:C9DC   8   8   RTS
```

### 80:D211

Enemy pool selector

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Save prior coordinates for the enemy pass.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
80:D221   8   8   LDA $0A           ; Fetch the enemy ID.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Jump through the separate $FB8E directory.
```

### 80:FD17

Summon bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FD17   8   8   JSL $04A9CE       ; Enter the summoned enemy state selector.
80:FD1B   8   8   RTS
```

### 04:A9CE

Summon state

```asm
; Source    M   X   Instruction       Interpretation
04:A9CE   8   8   LDX $01
04:A9D0   8   8   JSR ($A9D4,X)     ; Use the raw even state byte.
04:A9D3   8   8   RTL
```

### 04:A9DA

Summon requires a projectile slot

```asm
; Source    M   X   Instruction       Interpretation
04:A9DA   8   8   REP #$10
04:A9DC   8  16   JSL $00DB1C       ; Request a second reservation from the projectile pool.
04:A9E0   8  16   BNE $04:AA02      ; Branch to enemy removal on exhaustion.
04:A9E2   8  16   INC $0000,X
04:A9E5   8  16   LDA #$09
04:A9E7   8  16   STA $000A,X       ; Assign projectile ID nine.
04:A9EA   8  16   LDA #$06
04:A9EC   8  16   STA $000B,X       ; Set role six for a shield.
04:A9EF   8  16   LDA $7FCD90
04:A9F3   8  16   INC A
04:A9F4   8  16   STA $7FCD90       ; Increase the shield count only after success.
04:A9F8   8  16   REP #$20
04:A9FA  16  16   TDC
04:A9FB  16  16   STA $0037,X       ; Write the summoned enemy address to the projectile.
04:A9FE  16  16   SEP #$20
04:AA00   8  16   BRA $04:AA07      ; Continue enemy setup with X still wide.
```

### 04:AA02

No shield available

```asm
; Source    M   X   Instruction       Interpretation
04:AA02   8  16   JSL $00DB5C       ; Clear the enemy record instead of running an unshielded setup.
04:AA06   8  16   RTS
```

### 04:AA07

Summon setup and release response

```asm
; Source    M   X   Instruction       Interpretation
04:AA07   8  16   LDX $33           ; Load the original boss address.
04:AA09   8  16   LDA #$02
04:AA0B   8  16   STA $01           ; Enter the movement phase.
04:AA0D   8  16   STZ $02
04:AA0F   8  16   STZ $03
04:AA11   8  16   LDA $0018,X
04:AA14   8  16   STA $18
04:AA16   8  16   LDA $0011,X
04:AA19   8  16   AND #$F1
04:AA1B   8  16   ORA #$0C
04:AA1D   8  16   STA $11
04:AA1F   8  16   AND #$0E
04:AA21   8  16   STA $35
04:AA23   8  16   LDA #$03
04:AA25   8  16   STA $27
04:AA27   8  16   LDA #$02
04:AA29   8  16   STA $26
04:AA2B   8  16   LDA #$08
04:AA2D   8  16   STA $12
04:AA2F   8  16   REP #$20
04:AA31  16  16   STZ $1A
04:AA33  16  16   LDA #$0180
04:AA36  16  16   STA $1C           ; Initial upward speed is 384 subpixels.
04:AA38  16  16   LDA $0005,X
04:AA3B  16  16   STA $05
04:AA3D  16  16   LDA $0008,X
04:AA40  16  16   STA $08
04:AA42  16  16   LDA #$C9F0
04:AA45  16  16   STA $20
04:AA47  16  16   SEP #$30
04:AA49   8   8   INC $30           ; Increment the protection latch in the summoned enemy.
04:AA4B   8   8   LDA #$08
04:AA4D   8   8   STA $28
04:AA4F   8   8   LDA #$33
04:AA51   8   8   STA $16
04:AA53   8   8   LDA #$13
04:AA55   8   8   JSL $08C690
04:AA59   8   8   LDA $35
04:AA5B   8   8   TSB $11
04:AA5D   8   8   LDX $02
04:AA5F   8   8   JSR ($AA91,X)     ; Dispatch current motion before testing the latch.
04:AA62   8   8   LDA $30
04:AA64   8   8   BNE $04:AA6A      ; While nonzero preserve the current motion choice.
04:AA66   8   8   LDA #$06
04:AA68   8   8   STA $02           ; After release select motion six for the next call.
04:AA6A   8   8   JSL $08D752
04:AA6E   8   8   JSL $08D79A       ; Scan weapons after player contact.
04:AA72   8   8   BEQ $04:AA82
04:AA74   8   8   LDA #$0E
04:AA76   8   8   TRB $11
04:AA78   8   8   LDA $27
04:AA7A   8   8   AND #$7F
04:AA7C   8   8   BNE $04:AA82
04:AA7E   8   8   LDA #$04
04:AA80   8   8   STA $01
04:AA82   8   8   JSL $00D813
04:AA86   8   8   BCC $04:AA8C      ; In-range records bypass removal.
04:AA88   8   8   JSL $00DB5C       ; Clear the enemy slot on range rejection.
04:AA8C   8   8   JSL $00D859
04:AA90   8   8   RTS
```

### 07:E5D0

Projectile role selector

```asm
; Source    M   X   Instruction       Interpretation
07:E5D0   8   8   LDX $0B           ; The role byte is already a byte offset.
07:E5D2   8   8   JSR ($E5D6,X)     ; Read a bank $07 word. Offset two contains $0000 and has no traced creator.
07:E5D5   8   8   RTL               ; Return to the bank $80 bridge.
```

### 07:E5DE

Linked wrapper

```asm
; Source    M   X   Instruction       Interpretation
07:E5DE   8   8   LDA #$03
07:E5E0   8   8   STA $28           ; Set the temporary class byte to three.
07:E5E2   8   8   LDX $01
07:E5E4   8   8   JSR ($E5EA,X)     ; Call the current phase.
07:E5E7   8   8   STZ $28           ; Clear the class on return.
07:E5E9   8   8   RTS
```

### 07:E5F0

Set the first forward offset

```asm
; Source    M   X   Instruction       Interpretation
07:E5F0   8   8   REP #$10
07:E5F2   8  16   LDX $37           ; Load the body link as a word.
07:E5F4   8  16   LDA #$02
07:E5F6   8  16   STA $01           ; Select the active phase.
07:E5F8   8  16   STZ $02           ; Clear the substate.
07:E5FA   8  16   LDA $0018,X
07:E5FD   8  16   STA $18
07:E5FF   8  16   LDA $0011,X
07:E602   8  16   AND #$F1
07:E604   8  16   ORA #$0A
07:E606   8  16   STA $11           ; Preserve orientation while replacing bits one through three.
07:E608   8  16   LDA #$0C
07:E60A   8  16   STA $27           ; Start with twelve HP.
07:E60C   8  16   LDA #$02
07:E60E   8  16   STA $26           ; Contact damage is two.
07:E610   8  16   LDA #$02
07:E612   8  16   STA $12
07:E614   8  16   REP #$20
07:E616  16  16   LDA #$FFF2
07:E619  16  16   BIT $10           ; Word BIT reads V from bit six of +$11.
07:E61B  16  16   BVC $07:E620      ; Default to minus fourteen when clear.
07:E61D  16  16   LDA #$000E
07:E620  16  16   CLC
07:E621  16  16   ADC $0005,X
07:E624  16  16   STA $05           ; Store body X plus the signed offset.
07:E626  16  16   LDA $0008,X
07:E629  16  16   STA $08           ; Copy body Y.
07:E62B  16  16   LDA #$DEB6
07:E62E  16  16   STA $20           ; Select descriptor $DEB6.
07:E630  16  16   SEP #$20
07:E632   8  16   LDA #$33
07:E634   8  16   STA $16
07:E636   8  16   LDA #$18
07:E638   8  16   JSL $08C690       ; Initialize sequence $18 and fall through to the same-call marker check.
```

### 07:E63C

Linked active dispatch

```asm
; Source    M   X   Instruction       Interpretation
07:E63C   8   8   LDX $02           ; Read substate. Setup can reach this instruction with X wide.
07:E63E   8   8   JSR ($E646,X)     ; Call the current charge or flight step.
07:E641   8   8   JSL $00D859       ; Pass through visibility after the step returns.
07:E645   8   8   RTS
```

### 07:E64A

Detach without integrating on this call

```asm
; Source    M   X   Instruction       Interpretation
07:E64A   8   8   LDA $0F
07:E64C   8   8   BPL $07:E684      ; A nonnegative marker only advances the sequence.
07:E64E   8   8   LDA #$02
07:E650   8   8   STA $02           ; Acknowledge detachment to the body.
07:E652   8   8   LDA #$10
07:E654   8   8   STA $1E           ; Set the upward velocity increment to sixteen.
07:E656   8   8   REP #$30
07:E658  16  16   LDX #$FD00
07:E65B  16  16   LDA #$FFF2
07:E65E  16  16   BIT $10
07:E660  16  16   BVC $07:E668      ; Select leftward defaults unless orientation is set.
07:E662  16  16   LDX #$0300
07:E665  16  16   LDA #$000E
07:E668  16  16   CLC
07:E669  16  16   ADC $05
07:E66B  16  16   STA $05           ; Add the second signed fourteen-pixel step.
07:E66D  16  16   LDA #$FFFA
07:E670  16  16   CLC
07:E671  16  16   ADC $08
07:E673  16  16   STA $08           ; Move six pixels upward.
07:E675  16  16   STX $1A           ; Assign horizontal velocity plus or minus 768.
07:E677  16  16   LDX #$FF00
07:E67A  16  16   STX $1C           ; Start upward velocity at minus 256.
07:E67C  16  16   SEP #$30
07:E67E   8   8   LDA #$19
07:E680   8   8   JSL $08C690       ; Select flight sequence $19.
07:E684   8   8   JSL $08C673       ; Advance the sequence once.
07:E688   8   8   RTS
```

### 07:E689

Integrate then test player contact

```asm
; Source    M   X   Instruction       Interpretation
07:E689   8   8   JSL $00D9A0       ; Add acceleration before applying velocity.
07:E68D   8   8   JSL $08D752       ; Check player contact without a subsequent weapon scan.
07:E691   8   8   BEQ $07:E699      ; A zero result leaves flight selected.
07:E693   8   8   LDA #$04
07:E695   8   8   STA $01           ; Schedule phase four after contact.
07:E697   8   8   STZ $02
07:E699   8   8   JSL $00D813       ; The retention check still runs.
07:E69D   8   8   BCC $07:E6A3
07:E69F   8   8   JSL $00DB67       ; Release on range rejection.
07:E6A3   8   8   JSL $08C673       ; The sequence call is reached even after that release.
07:E6A7   8   8   RTS
```

### 00:D9A0

Linked acceleration

```asm
; Source    M   X   Instruction       Interpretation
00:D9A0   8   8   PHP
00:D9A1   8   8   REP #$20
00:D9A3  16   8   CLC
00:D9A4  16   8   LDA $1E
00:D9A6  16   8   AND #$00FF        ; Use the unsigned low byte of +$1E.
00:D9A9  16   8   ADC $1C
00:D9AB  16   8   STA $1C           ; First flight velocity becomes -240 from -256.
00:D9AD  16   8   BRA $00:D9B0      ; Join the position integrator.
```

### 07:E6A8

Burst dispatcher

```asm
; Source    M   X   Instruction       Interpretation
07:E6A8   8   8   LDX $02
07:E6AA   8   8   JSR ($E6B2,X)     ; Select setup or continued marker testing.
07:E6AD   8   8   JSL $00D859       ; Submit after the selected step.
07:E6B1   8   8   RTS
```

### 07:E6B6

Stationary burst

```asm
; Source    M   X   Instruction       Interpretation
07:E6B6   8   8   LDA #$02
07:E6B8   8   8   STA $02           ; Set the continuing substate.
07:E6BA   8   8   LDA #$17
07:E6BC   8   8   JSL $08C690       ; Initialize sequence $17.
07:E6C0   8   8   LDA $0F
07:E6C2   8   8   BPL $07:E6C9      ; While the marker is nonnegative advance the sequence.
07:E6C4   8   8   JSL $00DB67       ; A terminal marker releases the projectile.
07:E6C8   8   8   RTS
```

### 07:E6C9

Continue burst

```asm
; Source    M   X   Instruction       Interpretation
07:E6C9   8   8   JSL $08C673       ; Advance without a motion call.
07:E6CD   8   8   RTS
```

### 07:E6CE

Spread wrapper

```asm
; Source    M   X   Instruction       Interpretation
07:E6CE   8   8   LDA #$03
07:E6D0   8   8   STA $28           ; Set class three.
07:E6D2   8   8   LDX $01
07:E6D4   8   8   JSR ($E6DA,X)     ; Call the spread phase.
07:E6D7   8   8   STZ $28           ; Restore class zero.
07:E6D9   8   8   RTS
```

### 07:E6E0

Spread setup

```asm
; Source    M   X   Instruction       Interpretation
07:E6E0   8   8   REP #$10
07:E6E2   8  16   LDX $37           ; Read the body link.
07:E6E4   8  16   LDA #$02
07:E6E6   8  16   STA $01           ; Select the moving phase.
07:E6E8   8  16   STZ $02
07:E6EA   8  16   LDA $0018,X
07:E6ED   8  16   STA $18
07:E6EF   8  16   LDA $0011,X
07:E6F2   8  16   AND #$F1
07:E6F4   8  16   ORA #$0C
07:E6F6   8  16   STA $11
07:E6F8   8  16   AND #$0E
07:E6FA   8  16   STA $39           ; Save the attribute mask separately.
07:E6FC   8  16   LDA #$03
07:E6FE   8  16   STA $27           ; Assign three HP.
07:E700   8  16   LDA #$02
07:E702   8  16   STA $26           ; Assign contact damage two.
07:E704   8  16   LDA #$06
07:E706   8  16   STA $12
07:E708   8  16   REP #$20
07:E70A  16  16   LDA $0005,X
07:E70D  16  16   STA $05           ; Copy the current body X.
07:E70F  16  16   LDA $0008,X
07:E712  16  16   STA $08           ; Copy the current body Y.
07:E714  16  16   LDA #$DEC0
07:E717  16  16   STA $20           ; Select descriptor $DEC0.
07:E719  16  16   SEP #$20
07:E71B   8  16   LDA #$33
07:E71D   8  16   STA $16
07:E71F   8  16   LDA #$13
07:E721   8  16   JSL $08C690       ; Initialize sequence $13 and fall through to movement.
```

### 07:E725

Spread reflection and retention

```asm
; Source    M   X   Instruction       Interpretation
07:E725   8   8   LDA $39
07:E727   8   8   TSB $11           ; Reassert the saved attribute bits.
07:E729   8   8   JSL $00D9AF       ; Integrate the supplied vector.
07:E72D   8   8   JSL $08CD5E       ; Resolve terrain before inspecting the contact bits.
07:E731   8   8   LDA $2B
07:E733   8   8   AND #$0C
07:E735   8   8   BEQ $07:E743      ; Skip the vertical negation when bits two and three are clear.
07:E737   8   8   REP #$20
07:E739  16   8   LDA $1C
07:E73B  16   8   EOR #$FFFF
07:E73E  16   8   INC A
07:E73F  16   8   STA $1C           ; Negate the vertical word.
07:E741  16   8   SEP #$20
07:E743   8   8   LDA $2B
07:E745   8   8   AND #$03
07:E747   8   8   BEQ $07:E755      ; Independently test the lower two bits.
07:E749   8   8   REP #$20
07:E74B  16   8   LDA $1A
07:E74D  16   8   EOR #$FFFF
07:E750  16   8   INC A
07:E751  16   8   STA $1A           ; Negate the horizontal word.
07:E753  16   8   SEP #$20
07:E755   8   8   JSL $00D813       ; Test range before the shared request.
07:E759   8   8   BCC $07:E760
07:E75B   8   8   JSL $00DB67       ; Immediate removal bypasses the explosion phase.
07:E75F   8   8   RTS
```

### 07:E760

Spread hit and defeat ordering

```asm
; Source    M   X   Instruction       Interpretation
07:E760   8   8   LDA $7FCD91
07:E764   8   8   BMI $07:E77A      ; Only a negative request skips both contact helpers.
07:E766   8   8   JSL $08D752       ; Check player contact first.
07:E76A   8   8   JSL $08D79A       ; Scan for weapons next.
07:E76E   8   8   BEQ $07:E780      ; No reported hit goes straight to sequence advancement.
07:E770   8   8   LDA #$0E
07:E772   8   8   TRB $11           ; Clear the attribute mask after a hit.
07:E774   8   8   LDA $27
07:E776   8   8   AND #$7F
07:E778   8   8   BNE $07:E780      ; Nonzero low seven HP bits keep the spread alive.
07:E77A   8   8   LDA #$04
07:E77C   8   8   STA $01           ; Request phase four for the next dispatch.
07:E77E   8   8   STZ $02
07:E780   8   8   JSL $08C673       ; Advance on this visit even with an explosion pending.
07:E784   8   8   JSL $00D859       ; Attempt submission.
07:E788   8   8   RTS
```

### 07:E789

Deferred explosion

```asm
; Source    M   X   Instruction       Interpretation
07:E789   8   8   JSL $08E0F0       ; Request a final effect.
07:E78D   8   8   JSL $00DB67       ; Release the projectile afterward.
07:E791   8   8   RTS
```

### 07:E792

Shield wrapper

```asm
; Source    M   X   Instruction       Interpretation
07:E792   8   8   LDA #$03
07:E794   8   8   STA $28           ; Set class three.
07:E796   8   8   LDX $01
07:E798   8   8   JSR ($E79E,X)     ; Call the shield phase.
07:E79B   8   8   STZ $28           ; Clear class after the phase returns.
07:E79D   8   8   RTS
```

### 07:E7A4

Protect the summoned enemy

```asm
; Source    M   X   Instruction       Interpretation
07:E7A4   8   8   REP #$10
07:E7A6   8  16   LDA #$02
07:E7A8   8  16   STA $01           ; Select the follow state.
07:E7AA   8  16   STZ $02
07:E7AC   8  16   LDX $37           ; Load the summoned enemy address.
07:E7AE   8  16   INC $0030,X       ; Increment the owner latch separately from the owner setup increment.
07:E7B1   8  16   LDA $0018,X
07:E7B4   8  16   STA $18
07:E7B6   8  16   LDA $0011,X
07:E7B9   8  16   AND #$F1
07:E7BB   8  16   ORA #$0A
07:E7BD   8  16   STA $11
07:E7BF   8  16   LDA #$03
07:E7C1   8  16   STA $27           ; Start with three HP.
07:E7C3   8  16   LDA #$02
07:E7C5   8  16   STA $26           ; Assign contact damage two.
07:E7C7   8  16   LDA #$06
07:E7C9   8  16   STA $12
07:E7CB   8  16   STZ $30           ; Clear the projectile-local latch independently.
07:E7CD   8  16   REP #$20
07:E7CF  16  16   LDA $0005,X
07:E7D2  16  16   STA $05           ; Copy owner X.
07:E7D4  16  16   LDA $0008,X
07:E7D7  16  16   STA $08           ; Copy owner Y.
07:E7D9  16  16   LDA #$DECA
07:E7DC  16  16   STA $20           ; Select descriptor $DECA.
07:E7DE  16  16   SEP #$20
07:E7E0   8  16   LDA #$33
07:E7E2   8  16   STA $16
07:E7E4   8  16   LDA #$14
07:E7E6   8  16   JSL $08C690       ; Initialize sequence $14 then immediately enter the follow path.
```

### 07:E7EA

Follow and explicit release

```asm
; Source    M   X   Instruction       Interpretation
07:E7EA   8   8   REP #$30          ; Force word A and indexes on either entry.
07:E7EC  16  16   LDX $37           ; Load the owner pointer with no preceding activity check here.
07:E7EE  16  16   LDA $0005,X
07:E7F1  16  16   STA $05           ; Copy only integer X.
07:E7F3  16  16   LDA $0008,X
07:E7F6  16  16   STA $08           ; Copy only integer Y.
07:E7F8  16  16   SEP #$30
07:E7FA   8   8   LDA $7FCD91
07:E7FE   8   8   BNE $07:E810      ; Any nonzero signal releases protection and skips contact.
07:E800   8   8   JSL $08D752       ; Test the player.
07:E804   8   8   JSL $08D79A       ; Test weapons.
07:E808   8   8   BEQ $07:E81B      ; No hit takes the range check.
07:E80A   8   8   LDA $27
07:E80C   8   8   AND #$7F
07:E80E   8   8   BNE $07:E81B      ; Surviving HP also takes the range check.
07:E810   8   8   REP #$10
07:E812   8  16   LDX $37
07:E814   8  16   STZ $0030,X       ; Explicitly clear the owner latch.
07:E817   8  16   SEP #$10
07:E819   8   8   BRA $07:E82A      ; Continue directly to the count decrement.
```

### 07:E81B

Shield retention

```asm
; Source    M   X   Instruction       Interpretation
07:E81B   8   8   JSL $00D813       ; Test range after contact.
07:E81F   8   8   BCS $07:E82A      ; Range rejection bypasses the owner clear at $07:E814.
07:E821   8   8   JSL $08C673       ; Advance the retained shield.
07:E825   8   8   JSL $00D859       ; Submit its position.
07:E829   8   8   RTS
```

### 07:E82A

Shield accounting

```asm
; Source    M   X   Instruction       Interpretation
07:E82A   8   8   LDA $7FCD90
07:E82E   8   8   DEC A             ; Decrement without a zero guard.
07:E82F   8   8   STA $7FCD90       ; Store the remaining shield count.
07:E833   8   8   JSL $00DB67       ; Release the shield slot.
07:E837   8   8   RTS
```

### 08:D79A

Weapon scan admission

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50          ; Select word indexes and clear overflow.
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27           ; Remove the high HP flag.
08:D7A2   8  16   BEQ $08:D7D0      ; Zero HP skips the scan.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; A nonzero local protection latch suppresses weapon checks.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; Zero visibility also skips the scan.
08:D7AC   8  16   LDX #$10D8        ; Begin at $10D8.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4      ; Skip inactive candidates.
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Ignore protected candidates.
08:D7BB   8  16   JSL $08D865       ; Test overlap.
08:D7BF   8  16   BCC $08:D7C4
08:D7C1   8  16   JMP $DA9B         ; On overlap transfer to the hit handler.
```

### 08:D7C4

Weapon scan advance and miss

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; Advance by $40.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318        ; Stop at $1318 before the hostile pool.
08:D7CE  16  16   BCC $08:D7AF
08:D7D0  16  16   SEP #$30          ; Restore byte widths.
08:D7D2   8   8   LDA #$00          ; Return zero when no hit was dispatched.
08:D7D4   8   8   RTL
```

## Sources

- `docs/bosses/review/bubble-crab/Projectiles.md`
- `docs/bosses/encounters/X2-BubbleCrab.md`
- `docs/parity/native-code/x2/x2-bubble-crab.md`
- `XSharp.Bosses.X2/Controllers/BubbleCrabProjectile.cs`
- `XSharp.Bosses.X2/BubbleCrabShot.cs`
- `XSharp.Tests/X2BubbleCrabProjectileTests.cs`

## Open questions

- This projectile table has no direct placement family. The three constructors are traced from code. No execution of the zero word at role offset two is assumed. The absolute vector and descriptor addresses assume DBR $06 and the program-bank tables use the displayed LoROM mirrors.
- At $07:E81F a shield failing retention jumps straight to the count decrement, bypassing the explicit owner latch clear at $07:E814. BubbleCrabProjectile.Advance calls Release on that route, clearing Protected. The owner may also retire on the same coordinates. No visible discrepancy is established.
- The native latch receives increments from both $04:AA49 and $07:E7AE. It is tested for zero and cleared explicitly on release. The managed flag models protection as a Boolean. The native count decrements without checking for zero, while BubbleCrabShot.ActiveSummons counts active managed shield actors.
- The sequence initializer restores the incoming index width. Active listings use byte indexes for later dispatches. During setup fallthrough the linked substate load at $07:E63C instead reads a word and assumes +$03 is clear. The shared reset clears it. The spread first update can also enter with word indexes. Its instructions before the common helpers have no width-sensitive index immediate.
- No emulator or test execution. The review establishes dispatch order and conditional writes. Frame scheduling, slot reuse, contact internals, exact terrain resolution, the released crab aim and interrupted animation duration remain outside this slice.
