# X3 — Hell Crusher arm links, drill extension and slot pressure

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC, stage 07 type 3 ID $30. The ordinary path dispatches projectile $2F at $00:D9BB, the intervening 48-byte stage-object pool at $00:D9C8 and enemy $30 at $00:D9D5. This corrects the enemy pool attribution in X3-HellCrusher.md while retaining projectile-before-body ordering. The horizontal drill also allocates $35 effects as individual links. An exhausted effect pool ends extension early and enters the same 60-tick hold as reaching 88 pixels from the body. A stationary owner, a launch 17 pixels to its left and zero initial fraction yield five link requests on moves 1, 7, 13, 19 and 26, then the distance stop on move 29. This is a static calculation. The first failed link can start the hold on move 1. Dispatch widths are M8/X8 from the slot loops or local SEP. REP widens X for owner addresses and A for coordinates. Absolute tables use the X3 data-bank $06 convention, with low WRAM mirrors for slot accesses and explicit $7F long addresses for signals.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $1F18 | 1 | Resource gate ten, replaced with nine after the original is saved. | `3C:A026`, `3C:A056`, `3C:A05C` |
| Enemy $30 | +$01 | 1 | Mode offsets zero for setup, two for active, four for defeat. | `3C:A002`, `3C:A095`, `3C:A13D` |
| Enemy $30 | +$02 | 1 | Setup offsets eight and ten produce the arm and tracks. Active offsets zero, two and four choose body, arm and tracks. | `3C:A014`, `3C:A688`, `3C:A141`, `3C:A1E3` |
| Enemy $30 | +$03 | 1 | Body action six waits for clear. Arm step zero follows and two attacks. | `3C:A1FF`, `3C:A7B1`, `3C:A2D3`, `3C:A414`, `3C:A44A` |
| Enemy $30 | +$3E | 2 | Direct-page address of the body. Initialized to self, copied into each successful child. | `3C:A082`, `3C:A68E`, `3C:A156`, `3C:A3EF` |
| Arm $30 | +$35 | 1 | Arm attack substeps zero, two and four. | `3C:A145`, `3C:A44D`, `3C:A471`, `3C:A48A`, `3C:A4AD` |
| Arm $30 | +$0F | 1 | Zero waits, a positive byte permits launch, bit seven selects the wait substep. | `3C:A45D`, `3C:A45F`, `3C:A461`, `3C:A493` |
| ROM bank $06 | $C4BC + Y | 4 | Signed integer X,Y word offsets at Y zero for the arm (-2,0) and four for tracks (0,32). | `3C:A15C`, `3C:A165`, `3C:A52E` |
| ROM bank $06 | $C4C4 + Y | 4 | Signed integer muzzle words at byte offsets zero (-15,+11 from arm) and four (-19,-50 from launcher). | `3C:A90A`, `3C:A910`, `3C:A919` |
| WRAM | $7F:CD91 | 1 | Horizontal cycle signals one on request, two on drill return, five on acknowledgment by attached tracks and zero on completed arm reset. Three also starts a raised cycle. | `3C:A7A5`, `3C:A41E`, `39:B48C`, `3C:A54B`, `3C:A4A7`, `3C:A2CD` |
| WRAM | $7F:CDC0 | 2 | Horizontal slot address, cleared on normal return. The adjacent word is the vertical slot. | `3C:A087`, `3C:A928`, `39:B49A`, `39:B49E`, `3C:A92F` |
| Drill $2F | +$3E | 2 | Body DP address inherited through the arm. Used for the stop distance and owner lifetime checks. | `3C:A921`, `39:B3FB`, `39:B586` |
| Drill $2F | +$0B | 1 | Axis initializer offset. Twice the input selector, zero for horizontal. | `3C:A906`, `39:B381` |
| Drill $2F | +$03 | 1 | Horizontal step offsets zero for extension, two for hold and four for return. | `39:B38E`, `39:B42E`, `39:B449`, `39:B475`, `39:B496` |
| Drill $2F | +$05 | 2 | Integer X. Initial assignment does not copy the fraction at +$04. | `3C:A913`, `39:B3B1`, `39:B455`, `39:B47E` |
| Drill $2F | +$1A | 2 | Signed X speed in subpixels per update. -640 outward and +256 returning. | `39:B3B8`, `39:B46F` |
| Drill $2F | +$34 | 2 | Launch integer X, independent of the later body position. | `39:B3B3`, `39:B452`, `39:B480`, `39:B603` |
| Drill $2F | +$36 | 1 | Hold time reloaded to 60 by either extension stop. | `39:B445`, `39:B466` |
| Drill $2F | +$37 | 1 | Next threshold index, incremented only on successful link allocation and decremented after release. | `39:B3C3`, `39:B44C`, `39:B463`, `39:B4B6`, `39:B4C2` |
| ROM bank $06 | $F381 + 2*i | 2 | Distance thresholds in integer pixels. The illustrated trace reads 1, 16, 32, 48, 64 and 80 at indexes zero through five. No larger range is needed for that trace. | `39:B457`, `39:B4AF`, `39:B606` |
| Link $35 | +$02 | 1 | Horizontal command index is $10 plus the current drill threshold index. | `39:B5F2`, `02:FF4F`, `02:FF51` |
| Link $35 | +$03 | 1 | Script selector $0B for the horizontal link. | `39:B5EA`, `02:FF3C` |
| Link $35 | +$05 | 2 | Integer X placed at launch X minus the selected threshold plus five. | `39:B63C`, `39:B60D` |
| Link $35 | +$1A | 2 | Drill DP address stored on creation. The reviewed active handler observes the command array. | `39:B644`, `39:B645`, `02:FF55` |
| Link $35 | +$1E | 1 | Local copy of +$12 used when the shared command is zero. | `02:FF44`, `02:FF69`, `02:FF6B` |
| WRAM | $7F:CDA0 + X | 1 | Command byte with X equal to the link selector. Zero restores the cached setting, one clears the record, others force $0C. | `39:B61A`, `39:B4BE`, `02:FF55`, `02:FF59`, `02:FF62`, `3C:A61D` |
| Tracks $30 | +$2C | 1 | Platform input $80 before the support call. Bit zero determines whether the rider is moved. | `3C:A4DB`, `3C:A4E9`, `3C:A4EB` |
| Tracks $30 | +$20 | 2 | Descriptor offsets $C48C and $C4A0 for the two ends, then $C496 for support. | `3C:A4F8`, `3C:A509`, `3C:A51A` |
| Enemy $30 | +$3B | 1 | Defeat stage sampled by all three dependents. Tracks also check owner mode, whereas the arm and projectile test this byte and the current owner step directly. | `3C:A3F6`, `3C:A4C0`, `39:B402` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:D9BC` | `59 DC` | `00` | `00:DC59` | `00:D9BB` | Projectile scan. |
| `00:D9C9` | `A0 DA` | `00` | `00:DAA0` | `00:D9C8` | Stage-object scan. |
| `00:D9D6` | `C0 DC` | `00` | `00:DCC0` | `00:D9D5` | Enemy scan used by ID $30. |
| `00:DC66` | `A9 DC` | `00` | `00:DCA9` | `00:DC65` | Projectile dispatcher. |
| `00:DCCD` | `10 DD` | `00` | `00:DD10` | `00:DCCC` | Enemy dispatcher. |
| `00:F936` | `24 FA` | `00` | `00:FA24` | `00:DCBD` | Projectile $2F word at $F8D8 + 2*$2F. |
| `00:FA25` | `53 B3 39` | encoded | `39:B353` | `00:FA24` | Projectile $2F controller. |
| `00:FA8F` | `F7 FB` | `00` | `00:FBF7` | `00:DD24` | Enemy $30 word at $FA2F + 2*$30. |
| `00:FBF8` | `00 A0 3C` | encoded | `3C:A000` | `00:FBF7` | Hell Crusher ID $30. |
| `3C:A008` | `14 A0` | `3C` | `3C:A014` | `3C:A004` | Initialization. |
| `3C:A00A` | `DB A1` | `3C` | `3C:A1DB` | `3C:A004` | Active mode. |
| `3C:A00C` | `BD A5` | `3C` | `3C:A5BD` | `3C:A004` | Defeat mode. |
| `3C:A01A` | `26 A0` | `3C` | `3C:A026` | `3C:A016` | Initial room gate. |
| `3C:A01C` | `64 A0` | `3C` | `3C:A064` | `3C:A016` | Await loading. |
| `3C:A022` | `29 A1` | `3C` | `3C:A129` | `3C:A016` | Initialize the arm at offset eight. |
| `3C:A024` | `6D A1` | `3C` | `3C:A16D` | `3C:A016` | Initialize tracks at offset ten. |
| `3C:A0AC` | `74 A6` | `3C` | `3C:A674` | `3C:A0AB` | Arm allocation. |
| `3C:A0B1` | `74 A6` | `3C` | `3C:A674` | `3C:A0B0` | Tracks allocation. |
| `3C:A677` | `A7 D8 02` | encoded | `02:D8A7` | `3C:A676` | Search ordinary enemy slots. |
| `3C:A1E9` | `EF A1` | `3C` | `3C:A1EF` | `3C:A1E5` | Body. |
| `3C:A1EB` | `ED A3` | `3C` | `3C:A3ED` | `3C:A1E5` | Arm. |
| `3C:A1ED` | `B0 A4` | `3C` | `3C:A4B0` | `3C:A1E5` | Tracks. |
| `3C:A240` | `4C A2` | `3C` | `3C:A24C` | `3C:A201` | Wait before choosing. |
| `3C:A246` | `CD A2` | `3C` | `3C:A2CD` | `3C:A201` | Horizontal command wait. |
| `3C:A251` | `80 A7` | `3C` | `3C:A780` | `3C:A250` | Attack choice. |
| `3C:A407` | `28 D9 02` | encoded | `02:D928` | `3C:A406` | Clear an ordinary record. |
| `3C:A41A` | `1E A4` | `3C` | `3C:A41E` | `3C:A416` | Follow or begin the attack. |
| `3C:A41C` | `4D A4` | `3C` | `3C:A44D` | `3C:A416` | Active drill substeps. |
| `3C:A457` | `5D A4` | `3C` | `3C:A45D` | `3C:A44F` | Marker-controlled launch. |
| `3C:A459` | `7A A4` | `3C` | `3C:A47A` | `3C:A44F` | Wait for signal two. |
| `3C:A45B` | `93 A4` | `3C` | `3C:A493` | `3C:A44F` | Wait for a marker and signal five. |
| `3C:A466` | `E1 A8` | `3C` | `3C:A8E1` | `3C:A465` | Horizontal launch with Y zero. |
| `3C:A8E4` | `DE D8 02` | encoded | `02:D8DE` | `3C:A8E3` | Eight-slot projectile allocator. |
| `39:B359` | `81 B3` | `39` | `39:B381` | `39:B355` | Initialize. |
| `39:B35B` | `F1 B3` | `39` | `39:B3F1` | `39:B355` | Active update. |
| `39:B35D` | `7F B5` | `39` | `39:B57F` | `39:B355` | Retire. |
| `39:B3A5` | `A9 B3` | `39` | `39:B3A9` | `39:B383` | Horizontal initialization. |
| `39:B42A` | `2E B4` | `39` | `39:B42E` | `39:B41C` | Horizontal motion. |
| `39:B434` | `3A B4` | `39` | `39:B43A` | `39:B430` | Extend the drill. |
| `39:B436` | `66 B4` | `39` | `39:B466` | `39:B430` | Hold still. |
| `39:B438` | `78 B4` | `39` | `39:B478` | `39:B430` | Retract. |
| `39:B43F` | `84 B5` | `39` | `39:B584` | `39:B43E` | Return zero when the distance stop is reached. |
| `39:B45F` | `D8 B5` | `39` | `39:B5D8` | `39:B45E` | Segment allocation can shorten the stroke. |
| `39:B580` | `33 D9 02` | encoded | `02:D933` | `39:B57F` | Projectile slot clear. |
| `39:B5DB` | `59 D8 02` | encoded | `02:D859` | `39:B5DA` | Search the separate effect pool. |
| `39:B5E1` | `23 B6` | `39` | `39:B623` | `39:B5E0` | Initialize an effect from the drill DP. |
| `00:DA21` | `07 DB` | `00` | `00:DB07` | `00:DA20` | Effect loop. |
| `00:F591` | `AE F6` | `00` | `00:F6AE` | `00:DB1B` | ID $35 word at $F527 + $6A. |
| `00:F6AF` | `2A FF 02` | encoded | `02:FF2A` | `00:F6AE` | Effect $35 controller. |
| `02:FF30` | `36 FF` | `02` | `02:FF36` | `02:FF2C` | Initialize. |
| `02:FF32` | `47 FF` | `02` | `02:FF47` | `02:FF2C` | Read the shared command. |
| `02:FF34` | `6E FF` | `02` | `02:FF6E` | `02:FF2C` | Clear the effect. |
| `02:FF6F` | `28 D9 02` | encoded | `02:D928` | `02:FF6E` | Release an effect on command one. |
| `3C:A522` | `2E A5` | `3C` | `3C:A52E` | `3C:A4E3` | Track step zero can acknowledge the drill signal. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D9B1

Select the projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B1   8   8   LDA $1F26
00:D9B4   8   8   BEQ $00:D9BB      ; Zero $1F26 selects the ordinary loop.
00:D9B6   8   8   JSR $DC7B         ; Otherwise use the alternate scan.
00:D9B9   8   8   BRA $00:D9BE      ; Join the next pool.
```

### 00:D9BB

Process projectiles before stage objects.

```asm
; Source    M   X   Instruction       Interpretation
00:D9BB   8   8   JSR $DC59         ; Call the $1318 loop.
00:D9BE   8   8   LDX $1F28
00:D9C1   8   8   BEQ $00:D9C8      ; Zero $1F28 selects the ordinary stage-object loop.
00:D9C3   8   8   JSR $DAC2         ; Use the alternative when set.
00:D9C6   8   8   BRA $00:D9CB      ; Rejoin before the enemy test.
```

### 00:D9C8

Test the distinct enemy flag after the stage-object pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D9C8   8   8   JSR $DAA0         ; Call the $1518 loop.
00:D9CB   8   8   LDA $1F27
00:D9CE   8   8   BEQ $00:D9D5      ; Zero $1F27 selects the ordinary enemy loop.
00:D9D0   8   8   JSR $DCE2         ; Otherwise run the alternate enemy pass.
00:D9D3   8   8   BRA $00:D9D8      ; Skip the ordinary call.
```

### 00:D9D5

Process the body and parts.

```asm
; Source    M   X   Instruction       Interpretation
00:D9D5   8   8   JSR $DCC0         ; Call the $0D18 loop after projectile dispatch.
```

### 00:DC59

Scan eight projectile records.

```asm
; Source    M   X   Instruction       Interpretation
00:DC59   8   8   REP #$20
00:DC5B  16   8   LDA #$1318
00:DC5E  16   8   TCD               ; Set DP to the current slot.
00:DC5F  16   8   SEP #$30          ; Force byte widths.
00:DC61   8   8   LDA $00
00:DC63   8   8   BEQ $00:DC68      ; Skip empty slots.
00:DC65   8   8   JSR $DCA9         ; Save position and dispatch.
00:DC68   8   8   LDA $1F26
00:DC6B   8   8   BNE $00:DC96      ; A changed flag diverts the remaining scan.
00:DC6D   8   8   REP #$21
00:DC6F  16   8   TDC
00:DC70  16   8   ADC #$0040        ; Advance $40 bytes with carry cleared by REP.
00:DC73  16   8   CMP #$1518
00:DC76  16   8   BCC $00:DC5E      ; Stop before $1518.
00:DC78  16   8   SEP #$30
00:DC7A   8   8   RTS
```

### 00:DAA0

Identify the intervening 16-record pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DAA0   8   8   REP #$20
00:DAA2  16   8   LDA #$1518        ; Start at $1518.
00:DAA5  16   8   TCD
00:DAA6  16   8   SEP #$30
00:DAA8   8   8   LDA $00
00:DAAA   8   8   BEQ $00:DAAF      ; Skip empty slots.
00:DAAC   8   8   JSR $DAF0         ; Dispatch through $00:DAF0.
00:DAAF   8   8   LDA $1F28
00:DAB2   8   8   BNE $00:DADD      ; A changed flag diverts the scan.
00:DAB4   8   8   REP #$21
00:DAB6  16   8   TDC
00:DAB7  16   8   ADC #$0030        ; Step $30 bytes.
00:DABA  16   8   CMP #$1818
00:DABD  16   8   BCC $00:DAA5      ; Stop below $1818.
00:DABF  16   8   SEP #$30
00:DAC1   8   8   RTS
```

### 00:DCC0

Scan fifteen ordinary enemy slots.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20
00:DCC2  16   8   LDA #$0D18
00:DCC5  16   8   TCD               ; Install DP at the current record.
00:DCC6  16   8   SEP #$30
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF      ; Skip empty slots.
00:DCCC   8   8   JSR $DD10         ; Use the enemy dispatcher.
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD      ; Follow the alternate path if $1F27 changes.
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040        ; Step $40 bytes.
00:DCDA  16   8   CMP #$10D8
00:DCDD  16   8   BCC $00:DCC5      ; Stop below $10D8.
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DCA9

Dispatch projectile ID $2F.

```asm
; Source    M   X   Instruction       Interpretation
00:DCA9   8   8   REP #$20
00:DCAB  16   8   LDA $05
00:DCAD  16   8   STA $22           ; Save integer X.
00:DCAF  16   8   LDA $08
00:DCB1  16   8   STA $24           ; Save integer Y.
00:DCB3  16   8   SEP #$20
00:DCB5   8   8   LDA #$80
00:DCB7   8   8   TRB $0E           ; Clear bit 7 of +$0E.
00:DCB9   8   8   LDA $0A
00:DCBB   8   8   ASL A             ; Double the byte ID.
00:DCBC   8   8   TAX
00:DCBD   8   8   JMP ($F8D8,X)     ; Offset $5E selects $00:F936.
```

### 00:FA24

Bridge to the drill handler.

```asm
; Source    M   X   Instruction       Interpretation
00:FA24   8   8   JSL $39B353       ; Call the bank $39 controller with projectile DP.
00:FA28   8   8   RTS
```

### 00:DD10

Dispatch ID $30 through the enemy table.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Save integer X.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Save integer Y.
00:DD1A  16   8   SEP #$20
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear bit 7 of +$0E.
00:DD20   8   8   LDA $0A
00:DD22   8   8   ASL A             ; Double the byte ID.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Offset $60 selects $00:FA8F.
```

### 00:FBF7

Bridge to the shared body and part controller.

```asm
; Source    M   X   Instruction       Interpretation
00:FBF7   8   8   JSL $3CA000       ; Call bank $3C with enemy DP.
00:FBFB   8   8   RTS
```

### 3C:A000

Select the mode of each $30 record.

```asm
; Source    M   X   Instruction       Interpretation
3C:A000   8   8   SEP #$30          ; Force byte widths.
3C:A002   8   8   LDX $01
3C:A004   8   8   JSR ($A008,X)     ; Bank $3C words use even offsets zero through $0A.
3C:A007   8   8   RTL
```

### 3C:A014

Select initialization by role or entry step.

```asm
; Source    M   X   Instruction       Interpretation
3C:A014   8   8   LDX $02           ; Read +$02.
3C:A016   8   8   JSR ($A01A,X)     ; Six words cover offsets zero through ten.
3C:A019   8   8   RTS
```

### 3C:A026

Require set ten before requesting the encounter set.

```asm
; Source    M   X   Instruction       Interpretation
3C:A026   8   8   LDA $1F18
3C:A029   8   8   CMP #$0A
3C:A02B   8   8   BNE $3C:A063      ; Return unless $1F18 equals ten.
3C:A02D   8   8   LDA #$02
3C:A02F   8   8   STA $02           ; Select setup step two.
3C:A031   8   8   JSL $04D1CA       ; Request player wait.
3C:A035   8   8   LDA #$00
3C:A037   8   8   STA $7FCD91       ; Reset the shared drill signal.
3C:A03B   8   8   REP #$20
3C:A03D  16   8   LDA $1E6E
3C:A040  16   8   STA $7FCD92       ; Save one scroll limit.
3C:A044  16   8   LDA $1E70
3C:A047  16   8   STA $7FCD94       ; Save its pair.
3C:A04B  16   8   LDA $1E5D
3C:A04E  16   8   STA $1E70         ; Use current camera X as a bound.
3C:A051  16   8   SEP #$20
3C:A053   8   8   LDA $1F18
3C:A056   8   8   STA $7FCD90       ; Save the current set.
3C:A05A   8   8   LDA #$09
3C:A05C   8   8   STA $1F18         ; Select set nine.
3C:A05F   8   8   JSL $00B1DC       ; Submit the load.
3C:A063   8   8   RTS
```

### 3C:A064

Wait for loading and request two independent children.

```asm
; Source    M   X   Instruction       Interpretation
3C:A064   8   8   LDA $0040
3C:A067   8   8   BNE $3C:A0B3      ; Return while the load flag is set.
3C:A069   8   8   REP #$21
3C:A06B  16   8   LDA #$0180
3C:A06E  16   8   ADC $1E5D
3C:A071  16   8   STA $05           ; Store integer camera X plus 384.
3C:A073  16   8   LDA #$0090
3C:A076  16   8   CLC
3C:A077  16   8   ADC $1E60
3C:A07A  16   8   STA $08           ; Store integer camera Y plus 144.
3C:A07C  16   8   LDA #$C482
3C:A07F  16   8   STA $20           ; Set the body descriptor.
3C:A081  16   8   TDC
3C:A082  16   8   STA $3E           ; Preserve the body direct-page address.
3C:A084  16   8   LDA #$0000
3C:A087  16   8   STA $7FCDC0       ; Clear the horizontal projectile pointer.
3C:A08B  16   8   STA $7FCDC2       ; Clear the vertical pointer.
3C:A08F  16   8   SEP #$20
3C:A091   8   8   JSL $02E15C       ; Initialize the record.
3C:A095   8   8   STZ $01           ; Keep initialization mode.
3C:A097   8   8   LDA #$04
3C:A099   8   8   STA $02           ; Advance to step four.
3C:A09B   8   8   LDA #$05
3C:A09D   8   8   STA $35           ; Seed the impact index at five.
3C:A09F   8   8   LDA #$08
3C:A0A1   8   8   STA $12           ; Set local attributes.
3C:A0A3   8   8   STZ $37           ; Clear the response timer.
3C:A0A5   8   8   LDA #$0A
3C:A0A7   8   8   STA $39           ; Set ten ticks.
3C:A0A9   8   8   LDY #$08
3C:A0AB   8   8   JSR $A674         ; Request the arm with Y equal to eight.
3C:A0AE   8   8   LDY #$0A
3C:A0B0   8   8   JSR $A674         ; Request tracks with Y equal to ten even if the arm failed.
3C:A0B3   8   8   RTS
```

### 3C:A674

Create an independent enemy linked to this body.

```asm
; Source    M   X   Instruction       Interpretation
3C:A674   8   8   REP #$10
3C:A676   8  16   JSL $02D8A7       ; Allocate with 16-bit X.
3C:A67A   8  16   BNE $3C:A691      ; On failure skip every child write.
3C:A67C   8  16   INC $0000,X       ; Activate the slot.
3C:A67F   8  16   LDA #$30
3C:A681   8  16   STA $000A,X       ; Copy object ID $30.
3C:A684   8  16   STZ $0001,X       ; Start in mode zero.
3C:A687   8  16   TYA
3C:A688   8  16   STA $0002,X       ; Store Y as initialization role.
3C:A68B   8  16   REP #$20
3C:A68D  16  16   TDC               ; Recover the current DP in wide A.
3C:A68E  16  16   STA $003E,X       ; Store the body address at child +$3E.
3C:A691  16  16   SEP #$30          ; Restore byte widths.
3C:A693   8   8   RTS
```

### 02:D8A7

Search the fifteen $40-byte enemy slots.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7   8  16   REP #$30          ; Widen both register groups.
02:D8A9  16  16   LDX #$0D18
02:D8AC  16  16   LDA $0000,X
02:D8AF  16  16   BEQ $02:D8C1      ; A zero status and mode word is free.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Step by $40.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8
02:D8BA  16  16   BCC $02:D8AC      ; Stop at $10D8 exclusive.
02:D8BC  16  16   SEP #$20
02:D8BE   8  16   LDA #$01          ; Return A equal to one with Z clear.
02:D8C0   8  16   RTL
```

### 02:D8C1

Return an available enemy or effect index.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; SEP sets M and Z, retaining 16-bit X.
02:D8C3   8  16   RTL
```

### 3C:A129

Initialize the arm and its body-relative offset.

```asm
; Source    M   X   Instruction       Interpretation
3C:A129   8   8   JSL $02E15C       ; Call common initialization.
3C:A12D   8   8   LDA #$01
3C:A12F   8   8   STA $30           ; Initialize +$30.
3C:A131   8   8   LDA #$39
3C:A133   8   8   STA $11           ; Set attributes.
3C:A135   8   8   STA $38           ; Preserve the mask.
3C:A137   8   8   LDA #$02
3C:A139   8   8   STA $12           ; Set local +$12.
3C:A13B   8   8   LDA #$02
3C:A13D   8   8   STA $01           ; Activate mode two.
3C:A13F   8   8   LDA #$02
3C:A141   8   8   STA $02           ; Change +$02 to active role two.
3C:A143   8   8   STZ $03           ; Reset step.
3C:A145   8   8   STZ $35           ; Reset substep.
3C:A147   8   8   LDA #$01
3C:A149   8   8   STA $34           ; Seed the cached body state.
3C:A14B   8   8   LDA #$09
3C:A14D   8   8   JSL $04B967       ; Select script nine.
3C:A151   8   8   REP #$30
3C:A153  16  16   LDY #$0000
3C:A156  16  16   LDX $3E           ; Resolve the body base.
3C:A158  16  16   LDA $0005,X
3C:A15B  16  16   CLC
3C:A15C  16  16   ADC $C4BC,Y       ; The signed word at $06:C4BC is -2.
3C:A15F  16  16   STA $05           ; Store integer X.
3C:A161  16  16   LDA $0008,X
3C:A164  16  16   CLC
3C:A165  16  16   ADC $C4BE,Y       ; The adjacent Y word is zero.
3C:A168  16  16   STA $08           ; Store body integer Y.
3C:A16A  16  16   SEP #$30          ; Return to byte widths.
3C:A16C   8   8   RTS
```

### 3C:A1DB

Select the active role.

```asm
; Source    M   X   Instruction       Interpretation
3C:A1DB   8   8   JSL $02D636       ; Refresh visibility.
3C:A1DF   8   8   LDA $38
3C:A1E1   8   8   TSB $11           ; Merge the saved flags.
3C:A1E3   8   8   LDX $02
3C:A1E5   8   8   JSR ($A1E9,X)     ; Even offsets zero, two and four select body, arm and tracks.
3C:A1E8   8   8   RTS
```

### 3C:A1EF

Run the body action before collision services.

```asm
; Source    M   X   Instruction       Interpretation
3C:A1EF   8   8   STZ $1E70         ; Clear the low bound byte.
3C:A1F2   8   8   LDA #$10
3C:A1F4   8   8   STA $1E71         ; Set the upper byte for $1000.
3C:A1F7   8   8   JSL $02DF64       ; Update the hit counter.
3C:A1FB   8   8   JSL $04D8D5       ; Run the shared pre-action helper.
3C:A1FF   8   8   LDX $03
3C:A201   8   8   JSR ($A240,X)     ; Use +$03 as an offset into six words.
3C:A204   8   8   JSL $04CB74       ; Scan weapons.
3C:A208   8   8   BMI $3C:A217      ; Negative result takes defeat.
3C:A20A   8   8   BNE $3C:A22E      ; Positive result takes the hit branch.
3C:A20C   8   8   JSL $04CB31       ; Check player on zero.
3C:A210   8   8   JSR $A884         ; Check impact wait.
3C:A213   8   8   JSR $A9DB         ; Propagate body flags to live drills.
3C:A216   8   8   RTS
```

### 3C:A24C

Select an attack at timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
3C:A24C   8   8   DEC $39
3C:A24E   8   8   BNE $3C:A253      ; Return until the countdown reaches zero.
3C:A250   8   8   JSR $A780         ; Evaluate position.
3C:A253   8   8   RTS
```

### 3C:A780

Test player side before the two range checks.

```asm
; Source    M   X   Instruction       Interpretation
3C:A780   8   8   REP #$20
3C:A782  16   8   LDA $05
3C:A784  16   8   CMP $09DD         ; Compare integer body and player X.
3C:A787  16   8   SEP #$20
3C:A789   8   8   BMI $3C:A7E3      ; A negative subtraction selects retreat.
3C:A78B   8   8   LDY #$36
3C:A78D   8   8   JSL $02DAB8       ; Test vertical displacement against 54.
3C:A791   8   8   BCS $3C:A7CA      ; Carry set selects vertical attack.
3C:A793   8   8   LDY #$60
3C:A795   8   8   JSL $02DA99       ; Test horizontal displacement against 96.
3C:A799   8   8   BCC $3C:A79D      ; Carry clear chooses the side arm.
3C:A79B   8   8   BRA $3C:A7B4      ; Otherwise take the rush path.
```

### 3C:A79D

Request the horizontal arm.

```asm
; Source    M   X   Instruction       Interpretation
3C:A79D   8   8   REP #$20
3C:A79F  16   8   STZ $1A           ; Stop horizontal motion.
3C:A7A1  16   8   SEP #$20
3C:A7A3   8   8   LDA #$01
3C:A7A5   8   8   STA $7FCD91       ; Publish signal one.
3C:A7A9   8   8   LDA #$00
3C:A7AB   8   8   JSL $04B967       ; Select body script zero.
3C:A7AF   8   8   LDA #$06
3C:A7B1   8   8   STA $03           ; Enter action six.
3C:A7B3   8   8   RTS
```

### 3C:A2CD

Hold action six until the shared byte is zero.

```asm
; Source    M   X   Instruction       Interpretation
3C:A2CD   8   8   LDA $7FCD91
3C:A2D1   8   8   BNE $3C:A2D9      ; Return on any nonzero signal.
3C:A2D3   8   8   STZ $03           ; Select action zero.
3C:A2D5   8   8   LDA #$01
3C:A2D7   8   8   STA $39           ; Wait one tick before choosing again.
3C:A2D9   8   8   RTS
```

### 3C:A3ED

Check the owner before dispatching the arm.

```asm
; Source    M   X   Instruction       Interpretation
3C:A3ED   8   8   REP #$10
3C:A3EF   8  16   LDX $3E           ; Load the owner link with wide X.
3C:A3F1   8  16   LDA $0000,X
3C:A3F4   8  16   BEQ $3C:A404      ; Zero owner status retires the arm.
3C:A3F6   8  16   LDA $003B,X
3C:A3F9   8  16   CMP #$02
3C:A3FB   8  16   BNE $3C:A40B      ; Continue if owner +$3B differs from two.
3C:A3FD   8  16   LDA $0003,X
3C:A400   8  16   CMP #$04
3C:A402   8  16   BNE $3C:A40B      ; Continue if owner +$03 differs from four.
3C:A404   8  16   SEP #$10
3C:A406   8   8   JSL $02D928       ; Clear the arm when both defeat tests match or status was zero.
3C:A40A   8   8   RTS
```

### 3C:A40B

Run the arm with inherited flags.

```asm
; Source    M   X   Instruction       Interpretation
3C:A40B   8  16   LDA $0011,X
3C:A40E   8  16   ORA #$30
3C:A410   8  16   STA $11           ; Merge owner flags with $30.
3C:A412   8  16   SEP #$10          ; Narrow X.
3C:A414   8   8   LDX $03
3C:A416   8   8   JSR ($A41A,X)     ; Offset zero follows the body, two handles the drill.
3C:A419   8   8   RTS
```

### 3C:A41E

Either follow the body or start an arm cycle.

```asm
; Source    M   X   Instruction       Interpretation
3C:A41E   8   8   LDA $7FCD91
3C:A422   8   8   CMP #$01
3C:A424   8   8   BEQ $3C:A43C      ; Signal one starts a horizontal cycle.
3C:A426   8   8   CMP #$03
3C:A428   8   8   BEQ $3C:A43C      ; Signal three starts one during lift.
3C:A42A   8   8   LDY #$00
3C:A42C   8   8   JSR $A805         ; Follow integer body X with offset -2.
3C:A42F   8   8   LDY #$00
3C:A431   8   8   JSR $A81A         ; Follow body Y.
3C:A434   8   8   JSR $A82F         ; Update the cached owner-dependent script.
3C:A437   8   8   JSL $04B94A       ; Clock the arm.
3C:A43B   8   8   RTS
```

### 3C:A43C

Enter the attacking arm step.

```asm
; Source    M   X   Instruction       Interpretation
3C:A43C   8   8   LDA #$06
3C:A43E   8   8   JSL $04B967       ; Select script six.
3C:A442   8   8   LDA #$30
3C:A444   8   8   JSL $01802B       ; Submit a command.
3C:A448   8   8   LDA #$02
3C:A44A   8   8   STA $03           ; Set step two.
3C:A44C   8   8   RTS
```

### 3C:A44D

Dispatch arm substeps before animation.

```asm
; Source    M   X   Instruction       Interpretation
3C:A44D   8   8   LDX $35
3C:A44F   8   8   JSR ($A457,X)     ; Use offsets zero, two and four.
3C:A452   8   8   JSL $04B94A       ; Advance the selected script after the handler.
3C:A456   8   8   RTS
```

### 3C:A45D

Use marker sign and zero independently.

```asm
; Source    M   X   Instruction       Interpretation
3C:A45D   8   8   LDA $0F
3C:A45F   8   8   BEQ $3C:A479      ; Zero waits.
3C:A461   8   8   BMI $3C:A46F      ; Bit seven selects the next substep.
3C:A463   8   8   LDY #$00          ; Y zero selects a horizontal launch.
3C:A465   8   8   JSR $A8E1         ; Try to allocate. No result branch follows.
3C:A468   8   8   LDA #$34
3C:A46A   8   8   JSL $01802B       ; The next command is unconditional.
3C:A46E   8   8   RTS
```

### 3C:A46F

Switch to arm wait on the negative marker.

```asm
; Source    M   X   Instruction       Interpretation
3C:A46F   8   8   LDA #$02
3C:A471   8   8   STA $35           ; Select substep two.
3C:A473   8   8   LDA #$07
3C:A475   8   8   JSL $04B967       ; Select script seven.
3C:A479   8   8   RTS
```

### 3C:A47A

Begin retracting on signal two.

```asm
; Source    M   X   Instruction       Interpretation
3C:A47A   8   8   LDA $7FCD91
3C:A47E   8   8   CMP #$02
3C:A480   8   8   BNE $3C:A492      ; Other signals leave this substep unchanged.
3C:A482   8   8   LDA #$32
3C:A484   8   8   JSL $01802B       ; Submit the transition command.
3C:A488   8   8   LDA #$04
3C:A48A   8   8   STA $35           ; Change substep to four.
3C:A48C   8   8   LDA #$08
3C:A48E   8   8   JSL $04B967       ; Select script eight.
3C:A492   8   8   RTS
```

### 3C:A493

Clear the command only after the second acknowledgment.

```asm
; Source    M   X   Instruction       Interpretation
3C:A493   8   8   LDA $0F
3C:A495   8   8   BEQ $3C:A4AF      ; A zero marker returns immediately.
3C:A497   8   8   LDA #$05
3C:A499   8   8   JSL $04B967       ; Select script five.
3C:A49D   8   8   LDA $7FCD91
3C:A4A1   8   8   CMP #$05
3C:A4A3   8   8   BNE $3C:A4AF      ; Signal five is required to reset the arm.
3C:A4A5   8   8   LDA #$00
3C:A4A7   8   8   STA $7FCD91       ; Clear the byte observed by the body.
3C:A4AB   8   8   STZ $03           ; Reset step.
3C:A4AD   8   8   STZ $35           ; Reset substep.
3C:A4AF   8   8   RTS
```

### 3C:A4B0

Distinguish paused tracks from retired tracks.

```asm
; Source    M   X   Instruction       Interpretation
3C:A4B0   8   8   REP #$10
3C:A4B2   8  16   LDX $3E           ; Use the body link as a word index.
3C:A4B4   8  16   LDA $0000,X
3C:A4B7   8  16   BEQ $3C:A4CE      ; Retire if the body is inactive.
3C:A4B9   8  16   LDA $0001,X
3C:A4BC   8  16   CMP #$04
3C:A4BE   8  16   BNE $3C:A4D7      ; A mode other than four runs the platform.
3C:A4C0   8  16   LDA $003B,X
3C:A4C3   8  16   CMP #$02
3C:A4C5   8  16   BNE $3C:A4D4      ; During defeat, pause unless body +$3B equals two.
3C:A4C7   8  16   LDA $0003,X
3C:A4CA   8  16   CMP #$04
3C:A4CC   8  16   BNE $3C:A4D4      ; Pause unless +$03 also equals four.
3C:A4CE   8  16   SEP #$10
3C:A4D0   8   8   JSL $02D928       ; Matching both conditions clears the track slot.
3C:A4D4   8   8   SEP #$10          ; All stopped paths restore byte indexes.
3C:A4D6   8   8   RTS
```

### 3C:A4D7

Dispatch attached or detached tracks between contact passes.

```asm
; Source    M   X   Instruction       Interpretation
3C:A4D7   8  16   SEP #$10          ; Restore the byte index.
3C:A4D9   8   8   LDA #$80
3C:A4DB   8   8   STA $2C           ; Set the platform flag before motion.
3C:A4DD   8   8   JSL $04BFAE       ; Resolve support at the old position.
3C:A4E1   8   8   LDX $03
3C:A4E3   8   8   JSR ($A522,X)     ; Six bank $3C words select the track step.
3C:A4E6   8   8   JSR $A86D         ; Update the displacement accumulator.
3C:A4E9   8   8   LDA $2C
3C:A4EB   8   8   BIT #$01
3C:A4ED   8   8   BEQ $3C:A4F3      ; Skip carry for a nonrider.
3C:A4EF   8   8   JSL $04C07F       ; Carry a rider by integer displacement.
3C:A4F3   8   8   REP #$20
3C:A4F5  16   8   LDA #$C48C
3C:A4F8  16   8   STA $20           ; Install the first end descriptor.
3C:A4FA  16   8   SEP #$20
3C:A4FC   8   8   JSL $04CB31       ; Test player.
3C:A500   8   8   JSL $04CB74       ; Scan weapons.
3C:A504   8   8   REP #$20
3C:A506  16   8   LDA #$C4A0
3C:A509  16   8   STA $20           ; Install the other end.
3C:A50B  16   8   SEP #$20
3C:A50D   8   8   JSL $04CB31       ; Test player again.
3C:A511   8   8   JSL $04CB74       ; Run a separate weapon scan.
3C:A515   8   8   REP #$20
3C:A517  16   8   LDA #$C496
3C:A51A  16   8   STA $20           ; Restore the central descriptor.
3C:A51C  16   8   SEP #$20
3C:A51E   8   8   JSR $A8AA         ; Run the final track helper.
3C:A521   8   8   RTS
```

### 3C:A52E

Let attached tracks sample the signal.

```asm
; Source    M   X   Instruction       Interpretation
3C:A52E   8   8   LDY #$04
3C:A530   8   8   JSR $A805         ; Follow the body using offset four.
3C:A533   8   8   LDA $7FCD91
3C:A537   8   8   CMP #$03
3C:A539   8   8   BNE $3C:A545      ; Values other than three take the acknowledgment test.
3C:A53B   8   8   LDA #$02
3C:A53D   8   8   STA $03           ; Signal three starts the detached-track sequence.
3C:A53F   8   8   LDA #$60
3C:A541   8   8   STA $39           ; Set the 96-tick windup.
3C:A543   8   8   BRA $3C:A54F      ; Skip the attached acknowledgment.
```

### 3C:A545

Promote signal two to five from attached tracks.

```asm
; Source    M   X   Instruction       Interpretation
3C:A545   8   8   CMP #$02
3C:A547   8   8   BNE $3C:A54F      ; Leave other values alone.
3C:A549   8   8   LDA #$05
3C:A54B   8   8   STA $7FCD91       ; Publish five. An arm waiting for two and an attached track can observe different values in one enemy scan.
3C:A54F   8   8   RTS
```

### 3C:A8E1

Allocate the projectile and compute a four-byte offset record.

```asm
; Source    M   X   Instruction       Interpretation
3C:A8E1   8   8   REP #$10
3C:A8E3   8  16   JSL $02D8DE       ; Request a free projectile.
3C:A8E7   8  16   BNE $3C:A937      ; Failure bypasses all writes, including the shared pointer.
3C:A8E9   8  16   INC $0000,X       ; Mark active.
3C:A8EC   8  16   LDA #$2F
3C:A8EE   8  16   STA $000A,X       ; Store ID $2F.
3C:A8F1   8  16   LDA $18
3C:A8F3   8  16   STA $0018,X       ; Copy caller +$18.
3C:A8F6   8  16   LDA $16
3C:A8F8   8  16   STA $0016,X       ; Copy +$16.
3C:A8FB   8  16   LDA $38
3C:A8FD   8  16   AND #$0E
3C:A8FF   8  16   ORA $11
3C:A901   8  16   STA $0011,X       ; Combine attributes.
3C:A904   8  16   TYA
3C:A905   8  16   ASL A
3C:A906   8  16   STA $000B,X       ; Store twice Y as the two-byte dispatch offset.
3C:A909   8  16   ASL A
3C:A90A   8  16   TAY               ; Use four times Y for two signed coordinate words.
3C:A90B   8  16   REP #$20
3C:A90D  16  16   LDA $05
3C:A90F  16  16   CLC
3C:A910  16  16   ADC $C4C4,Y       ; Horizontal X adds -15 to the arm, already two left of the body.
3C:A913  16  16   STA $0005,X       ; Write only integer X.
3C:A916  16  16   LDA $08
3C:A918  16  16   CLC
3C:A919  16  16   ADC $C4C6,Y       ; Horizontal Y adds 11.
3C:A91C  16  16   STA $0008,X       ; Write only integer Y.
3C:A91F  16  16   LDA $3E
3C:A921  16  16   STA $003E,X       ; Copy the body link from the arm.
3C:A924  16  16   TYA
3C:A925  16  16   BNE $3C:A92E      ; Nonzero coordinate offset selects the vertical pointer.
3C:A927  16  16   TXA
3C:A928  16  16   STA $7FCDC0       ; Store the horizontal slot address.
3C:A92C  16  16   BRA $3C:A933      ; Join the success exit.
```

### 3C:A92E

Record the vertical slot on the other branch.

```asm
; Source    M   X   Instruction       Interpretation
3C:A92E  16  16   TXA
3C:A92F  16  16   STA $7FCDC2       ; Write the word at $7F:CDC2.
```

### 3C:A933

Return zero on successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
3C:A933  16  16   SEP #$30          ; Restore both widths.
3C:A935   8   8   LDA #$00          ; Set Z by returning zero.
```

### 3C:A937

Converge on the factory return.

```asm
; Source    M   X   Instruction       Interpretation
3C:A937   8  16   SEP #$10          ; Force byte indexes. Failed allocation reaches this point directly with M8/X16, success with M8/X8.
3C:A939   8   8   RTS
```

### 02:D8DE

Scan projectile slots by word.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318        ; Start at $1318.
02:D8E3  16  16   LDA $0000,X
02:D8E6  16  16   BEQ $02:D8F8      ; Use the first slot with its initial word zero.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Step $40 bytes.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Stop before $1518.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Return nonzero on exhaustion.
02:D8F7   8  16   RTL
```

### 02:D8F8

Return with a free projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Initialize the receiver to three.
02:D8FF   8  16   SEP #$22          ; Set Z explicitly and retain the word index.
02:D901   8  16   RTL
```

### 39:B353

Dispatch the drill mode.

```asm
; Source    M   X   Instruction       Interpretation
39:B353   8   8   LDX $01
39:B355   8   8   JSR ($B359,X)     ; Use even offsets in the six-word bank $39 table.
39:B358   8   8   RTL
```

### 39:B381

Install the selected drill controller.

```asm
; Source    M   X   Instruction       Interpretation
39:B381   8   8   LDX $0B
39:B383   8   8   JSR ($B3A5,X)     ; Index the two-word table by +$0B.
39:B386   8   8   JSL $02D636       ; Refresh visibility.
39:B38A   8   8   LDA #$02
39:B38C   8   8   STA $01           ; Select active mode.
39:B38E   8   8   STZ $03           ; Reset the motion step.
39:B390   8   8   LDA $11
39:B392   8   8   STA $10           ; Save initial flags.
39:B394   8   8   LDA #$03
39:B396   8   8   STA $26           ; Damage three.
39:B398   8   8   LDA #$01
39:B39A   8   8   STA $27           ; Health one.
39:B39C   8   8   LDA #$40
39:B39E   8   8   TSB $00           ; Set status bit six.
39:B3A0   8   8   LDA #$0D
39:B3A2   8   8   STA $28           ; Use receiver $0D.
39:B3A4   8   8   RTS
```

### 39:B3A9

Capture the integer launch point.

```asm
; Source    M   X   Instruction       Interpretation
39:B3A9   8   8   LDA #$00
39:B3AB   8   8   STA $12           ; Set +$12 to zero.
39:B3AD   8   8   STZ $02           ; Select axis zero.
39:B3AF   8   8   REP #$20
39:B3B1  16   8   LDA $05
39:B3B3  16   8   STA $34           ; Save launch X as a word.
39:B3B5  16   8   LDA #$FD80
39:B3B8  16   8   STA $1A           ; Set stored X velocity to -640 subpixels.
39:B3BA  16   8   STZ $1C           ; Clear vertical velocity.
39:B3BC  16   8   LDA #$F357
39:B3BF  16   8   STA $20           ; Select descriptor $F357.
39:B3C1  16   8   SEP #$20
39:B3C3   8   8   STZ $37           ; Reset the next link index.
39:B3C5   8   8   LDA #$0C
39:B3C7   8   8   JSL $04B967       ; Select script twelve.
39:B3CB   8   8   RTS
```

### 39:B3F1

Check the body link after refreshing visibility.

```asm
; Source    M   X   Instruction       Interpretation
39:B3F1   8   8   LDA $10
39:B3F3   8   8   TSB $11           ; Merge saved flags.
39:B3F5   8   8   JSL $02D636       ; Visibility precedes movement.
39:B3F9   8   8   REP #$10
39:B3FB   8  16   LDX $3E           ; Resolve body DP.
39:B3FD   8  16   LDA $0000,X
39:B400   8  16   BEQ $39:B410      ; An empty body retires the drill.
39:B402   8  16   LDA $003B,X
39:B405   8  16   CMP #$02
39:B407   8  16   BNE $39:B418      ; Owner +$3B other than two permits motion.
39:B409   8  16   LDA $0003,X
39:B40C   8  16   CMP #$04
39:B40E   8  16   BNE $39:B427      ; With +$3B equal to two, a different +$03 suppresses motion and contacts.
39:B410   8  16   LDA #$04
39:B412   8  16   STA $01           ; Queue cleanup on owner step four or empty status.
39:B414   8  16   STA $02           ; Mirror four into the axis byte.
39:B416   8  16   BRA $39:B427      ; Skip contact passes.
```

### 39:B418

Run the chosen axis and both collision calls.

```asm
; Source    M   X   Instruction       Interpretation
39:B418   8  16   SEP #$10          ; Narrow the index.
39:B41A   8   8   LDX $02
39:B41C   8   8   JSR ($B42A,X)     ; Use +$02 as an even axis offset.
39:B41F   8   8   JSL $04CB74       ; Scan weapons after movement.
39:B423   8   8   JSL $04CB31       ; Test player next, even on a normal return acknowledgment.
```

### 39:B427

Restore the caller index width.

```asm
; Source    M   X   Instruction       Interpretation
39:B427   8   8   SEP #$10          ; Both suppressed and active paths leave with byte indexes. The active path arrives with X8, suppression with X16.
39:B429   8   8   RTS
```

### 39:B42E

Dispatch extension, hold or return.

```asm
; Source    M   X   Instruction       Interpretation
39:B42E   8   8   LDX $03
39:B430   8   8   JSR ($B434,X)     ; Select by offsets zero, two and four.
39:B433   8   8   RTS
```

### 39:B43A

Test distance before requesting another link.

```asm
; Source    M   X   Instruction       Interpretation
39:B43A   8   8   JSL $02D7F3       ; Integrate X.
39:B43E   8   8   JSR $B584         ; Compare integer separation with 88.
39:B441   8   8   BNE $39:B44C      ; A nonzero result means still below the stop distance.
39:B443   8   8   LDA #$3C
39:B445   8   8   STA $36           ; Load 60 on reaching distance or on a failed link allocation.
39:B447   8   8   LDA #$02
39:B449   8   8   STA $03           ; Select the hold step.
39:B44B   8   8   RTS
```

### 39:B584

Compare unsigned 16-bit body X minus drill X.

```asm
; Source    M   X   Instruction       Interpretation
39:B584   8   8   REP #$30
39:B586  16  16   LDX $3E           ; Resolve owner.
39:B588  16  16   LDA $0005,X       ; Read integer body X.
39:B58B  16  16   SEP #$10
39:B58D  16   8   SEC
39:B58E  16   8   SBC $05           ; Subtract integer drill X.
39:B590  16   8   CMP #$0058        ; Compare against $0058.
39:B593  16   8   SEP #$20
39:B595   8   8   BCS $39:B59A      ; BCS selects the stop result. A negative mathematical difference wraps as an unsigned word.
39:B597   8   8   LDA #$01          ; Return one below the threshold.
39:B599   8   8   RTS
```

### 39:B59A

Indicate the stop threshold.

```asm
; Source    M   X   Instruction       Interpretation
39:B59A   8   8   LDA #$00          ; Zero falls into the hold setup.
39:B59C   8   8   RTS
```

### 39:B44C

Try one new segment at the next threshold.

```asm
; Source    M   X   Instruction       Interpretation
39:B44C   8   8   LDA $37
39:B44E   8   8   ASL A             ; Double the link index for a word offset.
39:B44F   8   8   TAX
39:B450   8   8   REP #$20
39:B452  16   8   LDA $34
39:B454  16   8   SEC
39:B455  16   8   SBC $05           ; Compute launch X minus current X, distinct from the stop distance.
39:B457  16   8   CMP $F381,X       ; Compare to $06:F381 + 2*i.
39:B45A  16   8   SEP #$20
39:B45C   8   8   BMI $39:B465      ; Negative comparison result skips creation.
39:B45E   8   8   JSR $B5D8         ; Request an independent effect slot.
39:B461   8   8   BNE $39:B443      ; A failed effect request branches to the same hold setup at $39:B443.
39:B463   8   8   INC $37           ; Increment the index only after success.
39:B465   8   8   RTS
```

### 39:B466

Count down the stationary hold.

```asm
; Source    M   X   Instruction       Interpretation
39:B466   8   8   DEC $36           ; Decrement once per hold call.
39:B468   8   8   BNE $39:B477      ; Stay still until zero.
39:B46A   8   8   REP #$20
39:B46C  16   8   LDA #$0100
39:B46F  16   8   STA $1A           ; Set velocity to +256 subpixels.
39:B471  16   8   SEP #$20
39:B473   8   8   LDA #$04
39:B475   8   8   STA $03           ; Select return. No integration on this call.
39:B477   8   8   RTS
```

### 39:B478

Retract to the saved integer X and signal the arm.

```asm
; Source    M   X   Instruction       Interpretation
39:B478   8   8   JSL $02D7F3       ; Move one pixel to the right.
39:B47C   8   8   REP #$20
39:B47E  16   8   LDA $05
39:B480  16   8   CMP $34           ; Compare integer X against launch.
39:B482  16   8   SEP #$20
39:B484   8   8   BMI $39:B4A4      ; While below launch, check the segment threshold.
39:B486   8   8   LDA $34
39:B488   8   8   STA $05           ; Only the low integer byte is written after SEP.
39:B48A   8   8   LDA #$02
39:B48C   8   8   STA $7FCD91       ; Publish two before retiring.
39:B490   8   8   LDA #$04
39:B492   8   8   STA $01           ; Queue cleanup mode four.
39:B494   8   8   STA $02           ; Store four in +$02.
39:B496   8   8   STZ $03           ; Reset step.
39:B498   8   8   LDA #$00
39:B49A   8   8   STA $7FCDC0       ; Clear the low horizontal pointer byte.
39:B49E   8   8   STA $7FCDC1       ; Clear the high byte.
39:B4A2   8   8   BRA $39:B4B6      ; Run the release code once even at the endpoint.
```

### 39:B4A4

Compare return distance at the current link index.

```asm
; Source    M   X   Instruction       Interpretation
39:B4A4   8   8   LDA $37
39:B4A6   8   8   ASL A             ; Convert the current index to a byte offset.
39:B4A7   8   8   TAX
39:B4A8   8   8   REP #$20
39:B4AA  16   8   LDA $34
39:B4AC  16   8   SEC
39:B4AD  16   8   SBC $05           ; Compute remaining separation from the launch point.
39:B4AF  16   8   CMP $F381,X       ; Compare at the current index before decrementing it.
39:B4B2  16   8   SEP #$20
39:B4B4   8   8   BPL $39:B4C4      ; If the result is nonnegative, keep the link state.
```

### 39:B4B6

Request removal of one indexed link.

```asm
; Source    M   X   Instruction       Interpretation
39:B4B6   8   8   LDA $37
39:B4B8   8   8   CLC
39:B4B9   8   8   ADC #$10          ; Add $10 to select the horizontal group.
39:B4BB   8   8   TAX
39:B4BC   8   8   LDA #$01
39:B4BE   8   8   STA $7FCDA0,X     ; Write command one at $7F:CDB0 + index.
39:B4C2   8   8   DEC $37           ; Decrement after publication. The first release may address the next unused index and the terminal one can wrap zero to $FF.
39:B4C4   8   8   RTS
```

### 39:B57F

Retire the projectile.

```asm
; Source    M   X   Instruction       Interpretation
39:B57F   8   8   JSL $02D933       ; Clear the projectile record through the shared service.
39:B583   8   8   RTS
```

### 39:B5D8

Allocate one link and arm its independent command byte.

```asm
; Source    M   X   Instruction       Interpretation
39:B5D8   8   8   REP #$10
39:B5DA   8  16   JSL $02D859       ; Request a 32-byte effect slot.
39:B5DE   8  16   BNE $39:B620      ; Skip directly to return on exhaustion, retaining Z clear.
39:B5E0   8  16   JSR $B623         ; Configure ID $35 and the owner word.
39:B5E3   8  16   LDA #$02
39:B5E5   8  16   STA $0012,X       ; Set local +$12 to two.
39:B5E8   8  16   LDA #$0B
39:B5EA   8  16   STA $0003,X       ; Set script selector $0B.
39:B5ED   8  16   LDA $37
39:B5EF   8  16   CLC
39:B5F0   8  16   ADC #$10
39:B5F2   8  16   STA $0002,X       ; Save the link index plus $10 at effect +$02.
39:B5F5   8  16   LDA #$39
39:B5F7   8  16   STA $0011,X       ; Set attributes.
39:B5FA   8  16   LDA $37
39:B5FC   8  16   ASL A             ; Double the index for the threshold word.
39:B5FD   8  16   REP #$20
39:B5FF  16  16   AND #$00FF
39:B602  16  16   TAY
39:B603  16  16   LDA $34
39:B605  16  16   SEC
39:B606  16  16   SBC $F381,Y       ; Subtract the threshold from launch X.
39:B609  16  16   CLC
39:B60A  16  16   ADC #$0005        ; Bias placement five pixels right.
39:B60D  16  16   STA $0005,X       ; Replace the initial integer effect X.
39:B610  16  16   SEP #$30          ; Restore byte widths.
39:B612   8   8   LDA $37
39:B614   8   8   CLC
39:B615   8   8   ADC #$10          ; Select the horizontal command range.
39:B617   8   8   TAX
39:B618   8   8   LDA #$00
39:B61A   8   8   STA $7FCDA0,X     ; Arm the command byte at zero.
39:B61E   8   8   LDA #$00          ; Return zero to indicate success.
```

### 39:B620

Preserve allocation status on return.

```asm
; Source    M   X   Instruction       Interpretation
39:B620   8  16   SEP #$10          ; SEP changes X width without modifying Z. The failure path arrives with X16 and the success path with X8.
39:B622   8   8   RTS
```

### 02:D859

Scan forty effect slots, independently of the projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818        ; Start at $1818.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; A free initial word branches to the common success exit at $02:D8C1.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Step $20 bytes.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E      ; The upper bound is $1D18 exclusive.
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; A equal to one clears Z on exhaustion.
02:D872   8  16   RTL
```

### 39:B623

Initialize a link effect from the current drill.

```asm
; Source    M   X   Instruction       Interpretation
39:B623   8  16   PHP               ; Save M8/X16.
39:B624   8  16   INC $0000,X       ; Activate the chosen slot.
39:B627   8  16   LDA #$35
39:B629   8  16   STA $000A,X       ; Set object ID $35.
39:B62C   8  16   LDA $18
39:B62E   8  16   STA $0018,X       ; Copy +$18.
39:B631   8  16   LDA $16
39:B633   8  16   STA $0016,X       ; Copy +$16.
39:B636   8  16   STZ $1E           ; This unindexed store clears drill +$1E.
39:B638   8  16   REP #$20
39:B63A  16  16   LDA $05
39:B63C  16  16   STA $0005,X       ; Copy integer X before the placement override.
39:B63F  16  16   LDA $08
39:B641  16  16   STA $0008,X       ; Copy integer Y.
39:B644  16  16   TDC
39:B645  16  16   STA $001A,X       ; Store the drill DP at effect +$1A.
39:B648  16  16   SEP #$20
39:B64A   8  16   PLP               ; Restore M8/X16.
```

### 39:B64B

Return the populated effect index.

```asm
; Source    M   X   Instruction       Interpretation
39:B64B   8  16   RTS               ; Resume with X still pointing to the effect.
```

### 00:DA16

Select the later effect pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DA16   8   8   LDX $1F29
00:DA19   8   8   BEQ $00:DA20      ; Zero $1F29 selects the ordinary pass.
00:DA1B   8   8   JSR $DB2C         ; Otherwise call the alternate pass.
00:DA1E   8   8   BRA $00:DA23      ; Rejoin after the ordinary call.
```

### 00:DA20

Process active effects.

```asm
; Source    M   X   Instruction       Interpretation
00:DA20   8   8   JSR $DB07         ; The ordinary effect loop follows both projectile and enemy dispatch.
```

### 00:DB07

Find ID $35 in the separate effect table.

```asm
; Source    M   X   Instruction       Interpretation
00:DB07   8   8   REP #$20
00:DB09  16   8   LDA #$1818        ; Install the first $1818 slot.
00:DB0C  16   8   TCD
00:DB0D  16   8   SEP #$30
00:DB0F   8   8   LDA $00
00:DB11   8   8   BEQ $00:DB1E      ; Skip empty status.
00:DB13   8   8   LDA #$80
00:DB15   8   8   TRB $0E           ; Clear visibility bit seven.
00:DB17   8   8   LDA $0A
00:DB19   8   8   ASL A             ; Double object ID.
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; Index the bank $00 table at $F527.
00:DB1E   8   8   REP #$21
00:DB20  16   8   TDC
00:DB21  16   8   ADC #$0020        ; Step $20 bytes.
00:DB24  16   8   CMP #$1D18
00:DB27  16   8   BCC $00:DB0C      ; Stop before $1D18.
00:DB29  16   8   SEP #$30
00:DB2B   8   8   RTS
```

### 00:F6AE

Bridge to the link effect.

```asm
; Source    M   X   Instruction       Interpretation
00:F6AE   8   8   JSL $02FF2A       ; Run the controller on this effect DP.
00:F6B2   8   8   RTS
```

### 02:FF2A

Choose a link lifecycle phase.

```asm
; Source    M   X   Instruction       Interpretation
02:FF2A   8   8   LDX $01
02:FF2C   8   8   JSR ($FF30,X)     ; Dispatch offsets zero, two and four.
02:FF2F   8   8   RTL
```

### 02:FF36

Cache the initial local setting.

```asm
; Source    M   X   Instruction       Interpretation
02:FF36   8   8   SEP #$30
02:FF38   8   8   LDA #$02
02:FF3A   8   8   STA $01           ; Enter active mode.
02:FF3C   8   8   LDA $03
02:FF3E   8   8   JSL $04B967       ; Pass +$03 to the script selector.
02:FF42   8   8   LDA $12
02:FF44   8   8   STA $1E           ; Save +$12 in +$1E.
02:FF46   8   8   RTS
```

### 02:FF47

Poll the shared command without following the stored drill pointer.

```asm
; Source    M   X   Instruction       Interpretation
02:FF47   8   8   SEP #$20
02:FF49   8   8   JSL $02D636       ; Refresh visibility.
02:FF4D   8   8   REP #$30
02:FF4F  16  16   LDA $02
02:FF51  16  16   AND #$00FF        ; Limit the slot selector to the low byte of the loaded word.
02:FF54  16  16   TAX
02:FF55  16  16   LDA $7FCDA0,X     ; Read a word at $7F:CDA0 + selector.
02:FF59  16  16   AND #$00FF        ; Test only the low command byte.
02:FF5C  16  16   SEP #$30
02:FF5E   8   8   BEQ $02:FF69      ; Zero restores the saved setting.
02:FF60   8   8   CMP #$01
02:FF62   8   8   BEQ $02:FF6E      ; One retires the link immediately.
02:FF64   8   8   LDA #$0C
02:FF66   8   8   STA $12           ; Other values force +$12 to $0C.
02:FF68   8   8   RTS
```

### 02:FF69

Restore the saved setting on zero.

```asm
; Source    M   X   Instruction       Interpretation
02:FF69   8   8   LDA $1E
02:FF6B   8   8   STA $12           ; Copy +$1E back to +$12.
02:FF6D   8   8   RTS
```

### 02:FF6E

Retire a link.

```asm
; Source    M   X   Instruction       Interpretation
02:FF6E   8   8   JSL $02D928       ; Clear through the ordinary record service.
02:FF72   8   8   RTS
```

### 02:D928

Free the ordinary record or effect.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20          ; Widen stores.
02:D92A  16   8   STZ $00           ; Clear status and mode.
02:D92C  16   8   STZ $02           ; Clear the adjacent selector bytes.
02:D92E  16   8   STZ $0E           ; Clear +$0E and +$0F.
02:D930  16   8   SEP #$20          ; Restore byte A.
02:D932   8   8   RTL
```

### 02:D933

Free the projectile.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20          ; Widen stores.
02:D935  16   8   STZ $00           ; Clear the allocation word.
02:D937  16   8   STZ $02           ; Reset axis and step.
02:D939  16   8   STZ $0E           ; Reset the visibility and marker word.
02:D93B  16   8   STZ $2C           ; Also clear +$2C and +$2D.
02:D93D  16   8   SEP #$20          ; Restore byte A.
02:D93F   8   8   RTL
```

### 3C:A607

Release link commands during defeat.

```asm
; Source    M   X   Instruction       Interpretation
3C:A607   8   8   JSL $3FE1C9       ; Call the shared defeat service.
3C:A60B   8   8   LDA $03
3C:A60D   8   8   CMP #$04
3C:A60F   8   8   BNE $3C:A624      ; Only step four reaches the bulk write.
3C:A611   8   8   LDA #$02
3C:A613   8   8   TRB $00C1         ; Clear mask two.
3C:A616   8   8   JSR $A9CA         ; Run the room helper.
3C:A619   8   8   LDX #$20          ; Start at index $20.
3C:A61B   8   8   LDA #$01
3C:A61D   8   8   STA $7FCDA0,X     ; Write one at $7F:CDA0 + X.
3C:A621   8   8   DEX
3C:A622   8   8   BPL $3C:A61B      ; Descend through zero. The inclusive 33-byte range reaches $7F:CDC0, also the low horizontal pointer byte.
```

## Sources

- `docs/enemies/native/review/X3-HellCrusher.md`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusher.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusherPart.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusherDrill.cs`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`
- `XSharp.Tests/X3HellCrusherTests.cs`

## Open questions

- HellCrusherDrill.OnThink moves horizontally until separation reaches 88 and has no per-link allocation check. A useful regression would allow the projectile but exhaust only the $1818 effect pool. The first extension should enter hold after one move. HellCrusherCanRetractWhenTheProjectilePoolIsFull exercises a different allocation failure.
- On projectile allocation failure $3C:A8E7 skips creation and the arm caller does not issue a completion signal. HellCrusher.Launch explicitly signals on that failure. This is an existing host safeguard. No permanent original-game stall is inferred.
- The numeric example assumes a stationary body and arm and a fresh zero projectile fraction. The factory copies integer coordinates alone. Slot reuse, a moving owner, alternate scan flags and actual stage pressure need a runtime trace. There is no independent bounds test on the threshold index in the reviewed handlers.
- The room placement comes from the existing encounter review. Actual spawning still requires the resource gate and available slots. This static pass focuses on the horizontal path, with the attached tracks acknowledgment and defeat cleanup. Vertical motion, moving-track combat, rendering and whole-encounter playback are not verified.
- Reading $7F:CD91 as a single shared byte matters for a slot-order test. If an attached track runs before the waiting arm, it may promote two to five before the arm checks for two. The normal factory requests the arm first. No reversed order or resulting stall is claimed.
