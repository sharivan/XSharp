# X3 — Ice De Voux shell release and shard timing

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. XSharp selects Ice for event $29 on stages 1 and 2. The supplied placement review identifies three Ice records in stage 2. Other stages use Iwan in the roster. Both use the same native body and projectile $13. This trace follows the shell and returning shards. In ordinary unskipped projectile-before-body passes with a stationary core, the first shard movement within ten horizontal pixels is movement 66 for every retained fraction. One initialization pass and 66 movements leave thirteen settle updates before the 80th body countdown. The shard still holds its slot with three settle ticks left when the body requests a replacement. The core therefore needs a separate free record. The absolute ROM table reads assume the ordinary data bank $06. These counts are inferred from the verified branches, not a live capture.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body direct page | +$01 | 1 | Main mode. Offset two is active and four finalizes the body. | `07:E9EF`, `07:EA42`, `07:ECCF` |
| Body direct page | +$02 | 1 | Active byte offset into the body state table. In major mode four, zero runs destruction and nonzero bypasses it. | `07:EAA4`, `07:EAE2`, `07:EA44`, `07:ECD1`, `08:C13F` |
| Body direct page | +$35 | 1 | Nonzero while the shell protects the owner. A negative weapon result clears this before the shell releases its record. | `07:EA2E`, `07:EAA9`, `08:C1A2`, `07:ECBE` |
| Body direct page | +$36 | 1 | Rebuild timer in active owner passes. The first stage can be written both at loss detection and at child release. | `07:EB5B`, `07:EBC1`, `08:C13A`, `07:ECAB`, `07:ECDE`, `07:ECF9` |
| Body direct page | +$3A | 1 | Rebuild phase. Zero waits for the selector update, one launches pieces and the next value requests the replacement. | `08:C135`, `07:ECAF`, `07:ECE0`, `07:ECFB`, `07:ECCA` |
| Body direct page | +$3E | 2 | Low WRAM offset of the attached shell. A shard receives a parent link but never replaces this offset. | `07:ED30` |
| Projectile direct page | +$00 | 1 | Active byte in the eight-record pool. Shell initialization sets bit 6. | `07:ED06`, `07:ED76`, `08:C0A4`, `00:DC61` |
| Projectile direct page | +$01 | 1 | Byte displacement into the major mode table. Zero initializes, two runs and four releases. | `08:C070`, `08:C088`, `08:C1D0`, `08:C256` |
| Projectile direct page | +$02 | 1 | Active displacement from zero to ten in steps of two. In release mode only zero permits writes through the parent offset. | `08:C11B`, `08:C12D`, `08:C1D2`, `08:C232`, `08:C258` |
| Projectile direct page | +$03 | 1 | Initializer displacement zero for the shell and two for a returning piece. | `07:ED1D`, `07:ED95`, `08:C08E` |
| Projectile direct page | +$04 | 3 | X with fractional byte then integer word. Shell and shard creation overwrite the integer part only. | `07:ED24`, `07:EDA7`, `02:D795`, `08:C219` |
| Projectile direct page | +$07 | 3 | Y with fractional byte then integer word. ReserveX3Projectile applies slot fractions in XSharp. | `07:ED29`, `07:EDB0`, `02:D7AB` |
| Projectile direct page | +$0A | 1 | Projectile ID $13 for both roles. | `07:ED0B`, `07:ED7B`, `00:DCB9` |
| Projectile direct page | +$0B | 1 | Vector row number for a returning piece. Multiplied by four in byte mode. | `07:ED90`, `08:C0C8` |
| Projectile direct page | +$1A | 2 | Signed horizontal speed in subpixels per active movement. Incoming magnitude 1083. Settle skips integration without explicitly clearing it, unlike DeVouxShard.OnThink which clears Velocity. | `08:C0D7`, `02:D793`, `08:C247` |
| Projectile direct page | +$1C | 2 | Signed vertical speed in subpixels per movement, positive upward. | `08:C0E1`, `02:D7A9`, `08:C243` |
| Projectile direct page | +$1E | 2 | Signed vertical and horizontal acceleration bytes, respectively. The integrator subtracts each from its matching speed. | `08:C0EA`, `08:C0EC`, `08:C241`, `02:D7C6`, `02:D7DC` |
| Projectile direct page | +$26 | 1 | Player contact damage, six for the shell and two for incoming pieces. | `08:C09A`, `08:C0C2` |
| Projectile direct page | +$27 | 1 | Health, nine for the shell and two for a piece. | `08:C09E`, `08:C0C4`, `08:C110` |
| Projectile direct page | +$28 | 1 | Receiver selection. The free-record helper supplies three and the attached initializer changes it to two. | `02:D8FC`, `08:C0A8` |
| Projectile direct page | +$36 | 1 | Independent blink or settle countdown. A zero reached in settle schedules release on the following pass. | `08:C194`, `08:C1F5`, `08:C22E`, `08:C250` |
| Projectile direct page | +$3E | 2 | Owner direct-page offset in mirrored low WRAM, written using TDC. The attached and incoming branches read it as a word index. | `07:ED2D`, `07:EDB4`, `08:C133`, `08:C153`, `08:C209` |
| ROM bank $06 | +$C2F5 | 16 | Four signed X,Y word pairs, stride four bytes. Order is lower right, lower left, upper right, upper left. Magnitudes are 288 pixels. | `07:EDA4`, `07:EDAD` |
| ROM bank $06 | +$C305 | 4 | One vector index per corner, in order $1C, $04, $14, $0C. | `07:ED8D` |
| ROM bank $06 | +$E18E | 4 | Signed vector pair at base plus four times the selected index. Only rows $04, $0C, $14 and $1C were needed here. Each component has magnitude $0169 before tripling. | `08:C0CF`, `08:C0D9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA81` | `D4 FB` | `00` | `00:FBD4` | `00:DD24` | Event $29 at $FA2F plus $52. |
| `00:F8FE` | `98 F9` | `00` | `00:F998` | `00:DCBD` | Projectile $13 at $F8D8 plus $26. |
| `07:E9F5` | `01 EA` | `07` | `07:EA01` | `07:E9F1` | Body initialization at byte displacement $00. |
| `07:E9F7` | `90 EA` | `07` | `07:EA90` | `07:E9F1` | Body active at byte displacement $02. |
| `07:E9F9` | `E2 EA` | `07` | `07:EAE2` | `07:E9F1` | Body finalization at byte displacement $04. |
| `08:C076` | `82 C0` | `08` | `08:C082` | `08:C072` | Initialize role at byte displacement $00. |
| `08:C078` | `1B C1` | `08` | `08:C11B` | `08:C072` | Active at byte displacement $02. |
| `08:C07A` | `2D C1` | `08` | `08:C12D` | `08:C072` | Release at byte displacement $04. |
| `08:C07C` | `F9 C0` | `08` | `08:C0F9` | `08:C072` | Alternate countdown at byte displacement $06. |
| `08:C07E` | `06 C1` | `08` | `08:C106` | `08:C072` | Resume at byte displacement $08. |
| `08:C080` | `0C C1` | `08` | `08:C10C` | `08:C072` | Alternate HP test at byte displacement $0A. |
| `08:C094` | `98 C0` | `08` | `08:C098` | `08:C090` | Attached receiver at byte displacement $00. |
| `08:C096` | `C0 C0` | `08` | `08:C0C0` | `08:C090` | Incoming shard at byte displacement $02. |
| `08:C121` | `49 C1` | `08` | `08:C149` | `08:C11D` | Attached at byte displacement $00. |
| `08:C123` | `AC C1` | `08` | `08:C1AC` | `08:C11D` | Debris at byte displacement $02. |
| `08:C125` | `D5 C1` | `08` | `08:C1D5` | `08:C11D` | Spike blink at byte displacement $04. |
| `08:C127` | `FF C1` | `08` | `08:C1FF` | `08:C11D` | Incoming at byte displacement $06. |
| `08:C129` | `4C C2` | `08` | `08:C24C` | `08:C11D` | Settle at byte displacement $08. |
| `08:C12B` | `5B C2` | `08` | `08:C25B` | `08:C11D` | Detached at byte displacement $0A. |
| `07:EAE0` | `AB EC` | `07` | `07:ECAB` | `07:EAA6` | Body substate $0C uses the seventh word. |
| `00:D9BC` | `59 DC` | `00` | `00:DC59` | `00:D9BB` | A shell or shard already in the ordinary projectile pool runs here before the parent. |
| `00:D9D6` | `C0 DC` | `00` | `00:DCC0` | `00:D9D5` | A projectile created in this body pass missed the preceding ordinary projectile scan. |
| `00:FBD5` | `EF E9 07` | encoded | `07:E9EF` | `00:FBD4` | Long call selected by $29. The following RTS returns to the enemy scan. |
| `00:F999` | `70 C0 08` | encoded | `08:C070` | `00:F998` | Long call selected by $13. A later role byte distinguishes the children. |
| `07:EA28` | `FE EC` | `07` | `07:ECFE` | `07:EA27` | Attempt the same allocator used for a later replacement. |
| `07:ECB8` | `FE EC` | `07` | `07:ECFE` | `07:ECB7` | Later phases request the replacement shell even if returning pieces are still present. |
| `07:ECE6` | `6E ED` | `07` | `07:ED6E` | `07:ECE5` | Try corner zero. |
| `07:ECEB` | `6E ED` | `07` | `07:ED6E` | `07:ECEA` | Try corner one even if zero failed. |
| `07:ECF0` | `6E ED` | `07` | `07:ED6E` | `07:ECEF` | Try corner two regardless of preceding allocation results. |
| `07:ECF5` | `6E ED` | `07` | `07:ED6E` | `07:ECF4` | Try corner three. |
| `07:ED01` | `DE D8 02` | encoded | `02:D8DE` | `07:ED00` | The search returns Z set for success with a word index. |
| `07:ED71` | `DE D8 02` | encoded | `02:D8DE` | `07:ED70` | Search independently with a fresh scan for every Y index. |
| `08:C145` | `33 D9 02` | encoded | `02:D933` | `08:C144` | Release the child record after the optional owner writes. |
| `08:C204` | `C2 D7 02` | encoded | `02:D7C2` | `08:C203` | Integrate once. Incoming acceleration is zero. |
| `08:C264` | `C2 D7 02` | encoded | `02:D7C2` | `08:C263` | Integrate falling motion without checking player contact. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D9B1

Select the projectile sweep before the enemy sweep.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B1   8   8   LDA $1F26         ; Read the projectile restriction byte.
00:D9B4   8   8   BEQ $00:D9BB      ; Zero selects the ordinary projectile sweep.
00:D9B6   8   8   JSR $DC7B         ; A nonzero gate calls the restricted sweep instead.
00:D9B9   8   8   BRA $00:D9BE      ; Both choices continue at the next pool gate.
```

### 00:D9BB

Dispatch projectiles, then select the intervening pool.

```asm
; Source    M   X   Instruction       Interpretation
00:D9BB   8   8   JSR $DC59         ; A shell or shard already in the ordinary projectile pool runs here before the parent.
00:D9BE   8   8   LDX $1F28
00:D9C1   8   8   BEQ $00:D9C8      ; This intervening choice does not repeat the projectile sweep.
00:D9C3   8   8   JSR $DAC2         ; Call the alternate intermediate pool.
00:D9C6   8   8   BRA $00:D9CB      ; Join the enemy sweep selection.
```

### 00:D9C8

Select the independent enemy sweep.

```asm
; Source    M   X   Instruction       Interpretation
00:D9C8   8   8   JSR $DAA0         ; Ordinary intermediate pool call.
00:D9CB   8   8   LDA $1F27
00:D9CE   8   8   BEQ $00:D9D5      ; Zero at $1F27 selects the ordinary enemy sweep.
00:D9D0   8   8   JSR $DCE2         ; Otherwise select its restricted counterpart.
00:D9D3   8   8   BRA $00:D9D8      ; Bypass the ordinary enemy sweep.
```

### 00:D9D5

Run the ordinary body pool.

```asm
; Source    M   X   Instruction       Interpretation
00:D9D5   8   8   JSR $DCC0         ; A projectile created in this body pass missed the preceding ordinary projectile scan.
```

### 00:DC59

Walk the ordinary projectile records.

```asm
; Source    M   X   Instruction       Interpretation
00:DC59   8   8   REP #$20
00:DC5B  16   8   LDA #$1318        ; First offset $1318. The eight records have stride $40.
00:DC5E  16   8   TCD
00:DC5F  16   8   SEP #$30          ; Use byte registers at each dispatch.
00:DC61   8   8   LDA $00
00:DC63   8   8   BEQ $00:DC68      ; Skip a zero active byte.
00:DC65   8   8   JSR $DCA9         ; Save old integer positions and dispatch using the projectile ID.
00:DC68   8   8   LDA $1F26
00:DC6B   8   8   BNE $00:DC96      ; Changing $1F26 during the scan changes the remaining path.
00:DC6D   8   8   REP #$21
00:DC6F  16   8   TDC
00:DC70  16   8   ADC #$0040        ; Advance 64 bytes.
00:DC73  16   8   CMP #$1518
00:DC76  16   8   BCC $00:DC5E      ; Stop at $1518 exclusive.
00:DC78  16   8   SEP #$30
00:DC7A   8   8   RTS
```

### 00:DCA9

Use the projectile dispatch directory.

```asm
; Source    M   X   Instruction       Interpretation
00:DCA9   8   8   REP #$20
00:DCAB  16   8   LDA $05
00:DCAD  16   8   STA $22           ; Cache the old integer X word.
00:DCAF  16   8   LDA $08
00:DCB1  16   8   STA $24           ; Cache the old integer Y word.
00:DCB3  16   8   SEP #$20
00:DCB5   8   8   LDA #$80
00:DCB7   8   8   TRB $0E           ; Clear the prior high submission bit.
00:DCB9   8   8   LDA $0A           ; Load projectile ID $13 for both child kinds.
00:DCBB   8   8   ASL A
00:DCBC   8   8   TAX
00:DCBD   8   8   JMP ($F8D8,X)     ; ID times two is $26. Use the word at $00:F8FE in program bank zero.
```

### 00:DCC0

Walk the ordinary enemy records.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20
00:DCC2  16   8   LDA #$0D18        ; Begin at $0D18.
00:DCC5  16   8   TCD
00:DCC6  16   8   SEP #$30          ; Force byte registers before calling a body.
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF      ; Inactive records skip the indirect dispatch.
00:DCCC   8   8   JSR $DD10         ; Pass the record through D to the event handler.
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD      ; A changed gate can switch the remaining path.
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040        ; Advance to the next 64-byte body.
00:DCDA  16   8   CMP #$10D8
00:DCDD  16   8   BCC $00:DCC5      ; End at $10D8 exclusive.
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DD10

Dispatch body ID $29.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Keep the prior integer X.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Keep the prior integer Y.
00:DD1A  16   8   SEP #$20
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear the previous submission bit.
00:DD20   8   8   LDA $0A
00:DD22   8   8   ASL A
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Use the word at $FA2F + twice the event ID. The roster distinction is outside this dispatch.
```

### 00:FBD4

Enter the shared event body.

```asm
; Source    M   X   Instruction       Interpretation
00:FBD4   8   8   JSL $07E9EF       ; Long call selected by $29. The following RTS returns to the enemy scan.
00:FBD8   8   8   RTS
```

### 00:F998

Enter the shared shell and shard controller.

```asm
; Source    M   X   Instruction       Interpretation
00:F998   8   8   JSL $08C070       ; Long call selected by $13. A later role byte distinguishes the children.
00:F99C   8   8   RTS
```

### 07:E9EF

Select the body mode by an even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
07:E9EF   8   8   LDX $01           ; Load the major mode.
07:E9F1   8   8   JSR ($E9F5,X)     ; The normal body mode is $02 and the finalization mode is $04.
07:E9F4   8   8   RTL
```

### 07:EA23

Reserve the first shell before the trigger can advance.

```asm
; Source    M   X   Instruction       Interpretation
07:EA23   8   8   LDA #$04
07:EA25   8   8   STA $39           ; Initialize the body byte to four.
07:EA27   8   8   JSR $ECFE         ; Attempt the same allocator used for a later replacement.
07:EA2A   8   8   BNE $07:EA40      ; Failure selects the silent exit at $07:EA40.
07:EA2C   8   8   LDA #$01
07:EA2E   8   8   STA $35           ; Set the shell-presence flag after success.
07:EA30   8   8   LDA #$01
07:EA32   8   8   JSL $04B967       ; Request the protected body selector.
07:EA36   8   8   REP #$20
07:EA38  16   8   LDA #$C2EB
07:EA3B  16   8   STA $20           ; Set the body descriptor word.
07:EA3D  16   8   SEP #$20
07:EA3F   8   8   RTS
```

### 07:EA40

Initial failure skips destruction effects.

```asm
; Source    M   X   Instruction       Interpretation
07:EA40   8   8   LDA #$04
07:EA42   8   8   STA $01           ; Set major mode four.
07:EA44   8   8   STA $02           ; A nonzero secondary mode skips the destruction path at $07:EAE4.
07:EA46   8   8   RTS
```

### 07:EA90

Process the owner state and gate its own collision calls.

```asm
; Source    M   X   Instruction       Interpretation
07:EA90   8   8   LDA $10
07:EA92   8   8   TSB $11
07:EA94   8   8   JSL $02D58A       ; Test body retention before running its local state.
07:EA98   8   8   BCS $07:EAC6      ; Out-of-range retirement bypasses the normal collision path.
07:EA9A   8   8   LDA $02
07:EA9C   8   8   CMP #$0A
07:EA9E   8   8   BEQ $07:EAA4      ; The spike state handles its own submission.
07:EAA0   8   8   JSL $02D636       ; Submit the normal body before the substate call.
07:EAA4   8   8   LDX $02
07:EAA6   8   8   JSR ($EAD4,X)     ; Offset $0C selects the rebuild handler at $07:ECAB.
07:EAA9   8   8   LDA $35
07:EAAB   8   8   BNE $07:EABD      ; A nonzero shell flag skips both direct core collision calls.
07:EAAD   8   8   JSL $04CB31       ; Process player contact first for an exposed core.
07:EAB1   8   8   JSL $04CB74       ; Then test weapon interaction.
07:EAB5   8   8   BEQ $07:EABD      ; Zero skips the hit reaction.
07:EAB7   8   8   BMI $07:EACD      ; A negative result arms destruction.
07:EAB9   8   8   LDA #$0E
07:EABB   8   8   TRB $11           ; Clear masked response bits for the remaining case.
07:EABD   8   8   LDA $02
07:EABF   8   8   BEQ $07:EAC5      ; Skip advancement during the hanging substate.
07:EAC1   8   8   JSL $04B94A       ; Advance the current body selector.
07:EAC5   8   8   RTS
```

### 07:EAC6

Retire an out-of-range owner.

```asm
; Source    M   X   Instruction       Interpretation
07:EAC6   8   8   LDA #$04
07:EAC8   8   8   STA $01           ; Enter mode four.
07:EACA   8   8   STA $02           ; Use a nonzero secondary mode to skip the destruction effects.
07:EACC   8   8   RTS
```

### 07:EACD

Arm the normal destruction path.

```asm
; Source    M   X   Instruction       Interpretation
07:EACD   8   8   LDA #$04
07:EACF   8   8   STA $01           ; Select mode four for the next pass.
07:EAD1   8   8   STZ $02           ; Clear the secondary mode so the effects run.
07:EAD3   8   8   RTS
```

### 07:EAE2

Separate silent release from destruction.

```asm
; Source    M   X   Instruction       Interpretation
07:EAE2   8   8   LDA $02
07:EAE4   8   8   BNE $07:EB12      ; Any nonzero secondary mode bypasses the four fragment requests and the drop.
07:EAE6   8   8   LDA #$02
07:EAE8   8   8   STA $0000         ; Set shared fragment scratch.
07:EAEB   8   8   LDA #$2B
07:EAED   8   8   STA $0001         ; Set the next scratch byte.
07:EAF0   8   8   LDA #$00
07:EAF2   8   8   JSL $02D96D       ; First of four requests with the same selector.
07:EAF6   8   8   LDA #$00
07:EAF8   8   8   JSL $02D96D       ; Second request.
07:EAFC   8   8   LDA #$00
07:EAFE   8   8   JSL $02D96D       ; Third request.
07:EB02   8   8   LDA #$00
07:EB04   8   8   JSL $02D96D       ; Fourth request.
07:EB08   8   8   JSL $04D6E0       ; Request the explosion before the drop.
07:EB0C   8   8   LDA #$00
07:EB0E   8   8   JSL $04D5E5       ; Use drop row zero.
07:EB12   8   8   JSL $02D917       ; Both outcomes release the owner and rearm an available linked row.
07:EB16   8   8   RTS
```

### 07:EB51

Detect shell loss during the fall.

```asm
; Source    M   X   Instruction       Interpretation
07:EB51   8   8   LDA $35           ; Read the protection flag cleared by the projectile.
07:EB53   8   8   BNE $07:EB60      ; A present shell continues movement.
07:EB55   8   8   LDA #$0C
07:EB57   8   8   STA $02           ; Otherwise enter the rebuild substate without moving.
07:EB59   8   8   LDA #$30
07:EB5B   8   8   STA $36           ; Preload 48 before the shell release can restart the same count.
07:EB5D   8   8   STZ $3A           ; Reset the phase.
07:EB5F   8   8   RTS
```

### 07:EBB7

Detect shell loss during the rebound.

```asm
; Source    M   X   Instruction       Interpretation
07:EBB7   8   8   LDA $35           ; Read the protection flag cleared by the projectile.
07:EBB9   8   8   BNE $07:EBC6      ; A present shell continues movement.
07:EBBB   8   8   LDA #$0C
07:EBBD   8   8   STA $02           ; Otherwise enter the rebuild substate without moving.
07:EBBF   8   8   LDA #$30
07:EBC1   8   8   STA $36           ; Preload 48 before the shell release can restart the same count.
07:EBC3   8   8   STZ $3A           ; Reset the phase.
07:EBC5   8   8   RTS
```

### 07:ECAB

Count down and choose the next rebuild phase.

```asm
; Source    M   X   Instruction       Interpretation
07:ECAB   8   8   DEC $36           ; Decrement the byte before testing expiration.
07:ECAD   8   8   BNE $07:ECFD      ; A nonzero result returns through $07:ECFD.
07:ECAF   8   8   LDA $3A
07:ECB1   8   8   BEQ $07:ECD4      ; Phase zero switches to the rebuild selector.
07:ECB3   8   8   CMP #$01
07:ECB5   8   8   BEQ $07:ECE3      ; Phase one attempts all four shards.
07:ECB7   8   8   JSR $ECFE         ; Later phases request the replacement shell even if returning pieces are still present.
07:ECBA   8   8   BNE $07:ECCD      ; A full pool selects destruction at $07:ECCD.
07:ECBC   8   8   LDA #$01
07:ECBE   8   8   STA $35           ; The new shell takes ownership of contact checks.
07:ECC0   8   8   LDA #$08
07:ECC2   8   8   STA $02           ; Resume at the direction-choice state.
07:ECC4   8   8   LDA #$01
07:ECC6   8   8   JSL $04B967       ; Restore the protected body selector.
07:ECCA   8   8   STZ $3A           ; Reset the rebuild phase.
07:ECCC   8   8   RTS
```

### 07:ECCD

Treat replacement failure differently from initial failure.

```asm
; Source    M   X   Instruction       Interpretation
07:ECCD   8   8   LDA #$04
07:ECCF   8   8   STA $01           ; Enter mode four.
07:ECD1   8   8   STZ $02           ; Zero selects the destruction path, including the drop attempt.
07:ECD3   8   8   RTS
```

### 07:ECD4

Expire the first delay and wait 32 more updates.

```asm
; Source    M   X   Instruction       Interpretation
07:ECD4   8   8   STZ $35           ; Keep the core exposed.
07:ECD6   8   8   LDA #$02
07:ECD8   8   8   JSL $04B967       ; Set the rebuild selector.
07:ECDC   8   8   LDA #$20
07:ECDE   8   8   STA $36           ; Load 32.
07:ECE0   8   8   INC $3A           ; Advance to phase one.
07:ECE2   8   8   RTS
```

### 07:ECE3

Try four corner indices and start the final countdown.

```asm
; Source    M   X   Instruction       Interpretation
07:ECE3   8   8   LDY #$00
07:ECE5   8   8   JSR $ED6E         ; Try corner zero.
07:ECE8   8   8   LDY #$01
07:ECEA   8   8   JSR $ED6E         ; Try corner one even if zero failed.
07:ECED   8   8   LDY #$02
07:ECEF   8   8   JSR $ED6E         ; Try corner two regardless of preceding allocation results.
07:ECF2   8   8   LDY #$03
07:ECF4   8   8   JSR $ED6E         ; Try corner three.
07:ECF7   8   8   LDA #$50
07:ECF9   8   8   STA $36           ; Set the 80-update timer without counting successful requests.
07:ECFB   8   8   INC $3A           ; Advance to the replacement phase.
07:ECFD   8   8   RTS
```

### 07:ECFE

Reserve a reciprocal shell link and transfer integer position.

```asm
; Source    M   X   Instruction       Interpretation
07:ECFE   8   8   REP #$10
07:ED00   8  16   JSL $02D8DE       ; The search returns Z set for success with a word index.
07:ED04   8  16   BNE $07:ED35      ; Failure preserves clear Z through the narrowing SEP and RTS.
07:ED06   8  16   INC $0000,X       ; Claim the free slot.
07:ED09   8  16   LDA #$13
07:ED0B   8  16   STA $000A,X       ; Assign projectile ID $13.
07:ED0E   8  16   LDA $18
07:ED10   8  16   STA $0018,X       ; Copy owner byte $18.
07:ED13   8  16   LDA $16
07:ED15   8  16   STA $0016,X       ; Copy owner byte $16.
07:ED18   8  16   LDA $10
07:ED1A   8  16   STA $0011,X       ; Copy owner flags into child offset $11.
07:ED1D   8  16   STZ $0003,X       ; Role zero selects the attached shell.
07:ED20   8  16   REP #$20
07:ED22  16  16   LDA $05
07:ED24  16  16   STA $0005,X       ; Write integer X, retaining the old fraction at $04.
07:ED27  16  16   LDA $08
07:ED29  16  16   STA $0008,X       ; Write integer Y, retaining the old fraction at $07.
07:ED2C  16  16   TDC
07:ED2D  16  16   STA $003E,X       ; Use D as the owner offset in the child.
07:ED30  16  16   STX $3E           ; Save the reciprocal child offset in the owner.
07:ED32  16  16   LDA #$0000        ; Return a successful zero result.
07:ED35  16  16   SEP #$30          ; Restore both byte widths without altering Z.
07:ED37   8   8   RTS
```

### 07:ED6E

Place a returning piece using one of four signed diagonal offsets.

```asm
; Source    M   X   Instruction       Interpretation
07:ED6E   8   8   REP #$10
07:ED70   8  16   JSL $02D8DE       ; Search independently with a fresh scan for every Y index.
07:ED74   8  16   BNE $07:EDB9      ; An unavailable record skips all writes for this one request.
07:ED76   8  16   INC $0000,X       ; Claim the record.
07:ED79   8  16   LDA #$13
07:ED7B   8  16   STA $000A,X       ; Use the same projectile ID as the shell.
07:ED7E   8  16   LDA $18
07:ED80   8  16   STA $0018,X       ; Copy owner byte $18.
07:ED83   8  16   LDA $16
07:ED85   8  16   STA $0016,X       ; Copy owner byte $16.
07:ED88   8  16   LDA $10
07:ED8A   8  16   STA $0011,X       ; Copy flags into the child.
07:ED8D   8  16   LDA $C305,Y       ; DBR $06 supplies indices $1C, $04, $14, $0C in corner order.
07:ED90   8  16   STA $000B,X       ; Save the index for the velocity table.
07:ED93   8  16   LDA #$02
07:ED95   8  16   STA $0003,X       ; Role two selects the incoming initialization word.
07:ED98   8  16   TYA
07:ED99   8  16   ASL A             ; Multiply the corner index by four for paired coordinate words.
07:ED9A   8  16   ASL A
07:ED9B   8  16   REP #$20
07:ED9D  16  16   AND #$00FF        ; Clear the hidden accumulator byte before transferring to word Y.
07:EDA0  16  16   TAY
07:EDA1  16  16   LDA $05
07:EDA3  16  16   CLC
07:EDA4  16  16   ADC $C2F5,Y       ; Add signed X offsets +288, -288, +288, -288.
07:EDA7  16  16   STA $0005,X       ; Only integer X changes.
07:EDAA  16  16   LDA $08
07:EDAC  16  16   CLC
07:EDAD  16  16   ADC $C2F7,Y       ; Add signed Y offsets +288, +288, -288, -288.
07:EDB0  16  16   STA $0008,X       ; Only integer Y changes.
07:EDB3  16  16   TDC
07:EDB4  16  16   STA $003E,X       ; Link the shard to the body without overwriting the reciprocal shell offset on the body.
07:EDB7  16  16   SEP #$20
07:EDB9   8  16   SEP #$10          ; Restore byte indices for the next request.
07:EDBB   8   8   RTS
```

### 02:D8DE

Search all eight 64-byte projectile records.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318        ; Begin at $1318 each time.
02:D8E3  16  16   LDA $0000,X       ; Read a leading word, including the major mode.
02:D8E6  16  16   BEQ $02:D8F8      ; Zero word selects this record.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Add $40 to the address.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Repeat below the exclusive bound $1518.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; A full scan returns nonzero with X still wide.
02:D8F7   8  16   RTL
```

### 02:D8F8

Return the first free record.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Initialize offset $28 to three. The shell overwrites this with two.
02:D8FF   8  16   SEP #$22          ; Set Z explicitly despite A holding three.
02:D901   8  16   RTL
```

### 02:D933

Free a projectile record.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear the status and major mode together.
02:D937  16   8   STZ $02           ; Clear substate and role together.
02:D939  16   8   STZ $0E           ; Clear the submission word.
02:D93B  16   8   STZ $2C           ; Clear another local word. Neither coordinate fraction is cleared.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 08:C070

Dispatch projectile $13.

```asm
; Source    M   X   Instruction       Interpretation
08:C070   8   8   LDX $01           ; The major mode is a byte offset.
08:C072   8   8   JSR ($C076,X)     ; Index the six observed program-bank words by that offset.
08:C075   8   8   RTL
```

### 08:C082

Choose the attachment or returning initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:C082   8   8   LDA #$04
08:C084   8   8   STA $12           ; Set byte $12 to four.
08:C086   8   8   LDA #$02
08:C088   8   8   STA $01           ; Next ordinary dispatch uses mode two.
08:C08A   8   8   LDA $11
08:C08C   8   8   STA $10           ; Copy initial flags.
08:C08E   8   8   LDX $03
08:C090   8   8   JSR ($C094,X)     ; Role offsets zero and two index distinct initializer words.
08:C093   8   8   RTS
```

### 08:C098

Initialize the attached receiver.

```asm
; Source    M   X   Instruction       Interpretation
08:C098   8   8   LDA #$06
08:C09A   8   8   STA $26           ; Set contact damage six.
08:C09C   8   8   LDA #$09
08:C09E   8   8   STA $27           ; Set shell health nine independently of the core.
08:C0A0   8   8   STZ $30           ; Clear local byte $30.
08:C0A2   8   8   LDA #$40
08:C0A4   8   8   TSB $00           ; Set bit 6 of the active byte.
08:C0A6   8   8   LDA #$02
08:C0A8   8   8   STA $28           ; Override default row three with row two.
08:C0AA   8   8   LDA #$00
08:C0AC   8   8   JSL $04B967       ; Select the shell sequence.
08:C0B0   8   8   LDA #$01
08:C0B2   8   8   STA $2F           ; Set flag $2F to one.
08:C0B4   8   8   STZ $02           ; Use attached substate zero.
08:C0B6   8   8   REP #$20
08:C0B8  16   8   LDA #$D2DB
08:C0BB  16   8   STA $20           ; Record the shell descriptor word.
08:C0BD  16   8   SEP #$20
08:C0BF   8   8   RTS
```

### 08:C0C0

Initialize an incoming piece at triple diagonal speed.

```asm
; Source    M   X   Instruction       Interpretation
08:C0C0   8   8   LDA #$02
08:C0C2   8   8   STA $26           ; Set contact damage two.
08:C0C4   8   8   STA $27           ; Set health two.
08:C0C6   8   8   STA $30           ; Set local byte $30 to two.
08:C0C8   8   8   LDA $0B
08:C0CA   8   8   ASL A             ; Two shifts form a four-byte velocity row displacement.
08:C0CB   8   8   ASL A
08:C0CC   8   8   TAX
08:C0CD   8   8   REP #$20
08:C0CF  16   8   LDA $E18E,X       ; Read signed X component from the bank-$06 vector table.
08:C0D2  16   8   ASL A
08:C0D3  16   8   CLC
08:C0D4  16   8   ADC $E18E,X
08:C0D7  16   8   STA $1A           ; Store three times the base component, magnitude 1083 subpixels.
08:C0D9  16   8   LDA $E190,X       ; The following signed word is positive upward.
08:C0DC  16   8   ASL A
08:C0DD  16   8   CLC
08:C0DE  16   8   ADC $E190,X
08:C0E1  16   8   STA $1C           ; Store three times the Y component.
08:C0E3  16   8   LDA #$D2E5
08:C0E6  16   8   STA $20           ; Select the smaller piece descriptor.
08:C0E8  16   8   SEP #$20
08:C0EA   8   8   STZ $1E           ; Clear vertical acceleration.
08:C0EC   8   8   STZ $1F           ; Clear horizontal acceleration.
08:C0EE   8   8   LDA #$06
08:C0F0   8   8   STA $02           ; Select flight substate six.
08:C0F2   8   8   LDA #$03
08:C0F4   8   8   JSL $04B967       ; Request the piece selector and return without movement.
08:C0F8   8   8   RTS
```

### 08:C0F9

Follow alternate mode six.

```asm
; Source    M   X   Instruction       Interpretation
08:C0F9   8   8   LDA $33
08:C0FB   8   8   BMI $08:C101      ; A negative status bypasses the local countdown.
08:C0FD   8   8   DEC $30           ; Otherwise decrement byte $30.
08:C0FF   8   8   BNE $08:C11B      ; Nonzero continues to the normal secondary dispatch.
08:C101   8   8   JSL $02DB3F       ; Invoke the alternate helper on expiry or negative status.
08:C105   8   8   RTS
```

### 08:C106

Resume from mode eight.

```asm
; Source    M   X   Instruction       Interpretation
08:C106   8   8   LDA #$02
08:C108   8   8   STA $01           ; Restore mode two.
08:C10A   8   8   BRA $08:C11B      ; Dispatch the secondary state immediately.
```

### 08:C10C

Follow mode ten.

```asm
; Source    M   X   Instruction       Interpretation
08:C10C   8   8   JSL $02DDF6       ; Call the alternate helper before reading HP.
08:C110   8   8   LDA $27
08:C112   8   8   BNE $08:C11A      ; Nonzero health returns.
08:C114   8   8   LDA #$02
08:C116   8   8   STA $01           ; Zero selects active mode.
08:C118   8   8   STA $02           ; Select the debris substate.
08:C11A   8   8   RTS
```

### 08:C11B

Dispatch the secondary mode.

```asm
; Source    M   X   Instruction       Interpretation
08:C11B   8   8   LDX $02
08:C11D   8   8   JSR ($C121,X)     ; Six even offsets from $00 through $0A select attached, debris, blink, flight, settle or detached behavior.
08:C120   8   8   RTS
```

### 08:C12D

Only a zero substate on release restarts the owner countdown.

```asm
; Source    M   X   Instruction       Interpretation
08:C12D   8   8   LDA $02
08:C12F   8   8   BNE $08:C144      ; A nonzero substate bypasses every owner write.
08:C131   8   8   REP #$10
08:C133   8  16   LDX $3E           ; Read the saved owner offset without repeating its active check.
08:C135   8  16   STZ $003A,X       ; Reset the parent phase.
08:C138   8  16   LDA #$30
08:C13A   8  16   STA $0036,X       ; Write the full count 48.
08:C13D   8  16   LDA #$0C
08:C13F   8  16   STA $0002,X       ; Select parent substate $0C.
08:C142   8  16   SEP #$10
08:C144   8   8   JSL $02D933       ; Release the child record after the optional owner writes.
08:C148   8   8   RTS
```

### 08:C149

Validate the owner and sequence attached collision calls.

```asm
; Source    M   X   Instruction       Interpretation
08:C149   8   8   LDA $10
08:C14B   8   8   TSB $11           ; Merge cached flags.
08:C14D   8   8   JSL $02D636       ; Submit before checking the owner.
08:C151   8   8   REP #$10
08:C153   8  16   LDX $3E           ; Read the word owner offset.
08:C155   8  16   LDA $0000,X
08:C158   8  16   BEQ $08:C187      ; A zero active byte takes the silent retirement path.
08:C15A   8  16   LDA $0001,X
08:C15D   8  16   CMP #$04
08:C15F   8  16   BEQ $08:C187      ; Owner mode four also schedules silent retirement.
08:C161   8  16   LDA $0002,X
08:C164   8  16   BEQ $08:C184      ; A hanging owner bypasses collisions.
08:C166   8  16   CMP #$02
08:C168   8  16   BEQ $08:C184      ; Shaking bypasses collisions too.
08:C16A   8  16   CMP #$0A
08:C16C   8  16   BEQ $08:C190      ; The spike state starts the blink timer.
08:C16E   8  16   SEP #$10
08:C170   8   8   JSL $04CB31       ; Process player contact before the weapon pass.
08:C174   8   8   JSL $04CB74       ; Use the weapon result flags immediately.
08:C178   8   8   BEQ $08:C180      ; Zero advances the current selector.
08:C17A   8   8   BMI $08:C19B      ; Negative exposes the core before the debris dispatch.
08:C17C   8   8   LDA #$0E
08:C17E   8   8   TRB $11           ; Clear masked bits for the positive result.
08:C180   8   8   JSL $04B94A       ; Advance the selected sequence.
08:C184   8   8   SEP #$10          ; Restore byte indices, including when the hanging or shaking branch arrived with word X.
08:C186   8   8   RTS
```

### 08:C187

Retire a shell without scheduling owner writes.

```asm
; Source    M   X   Instruction       Interpretation
08:C187   8  16   SEP #$10
08:C189   8   8   LDA #$04
08:C18B   8   8   STA $01           ; Set major mode four.
08:C18D   8   8   STA $02           ; The nonzero substate bypasses the owner-restart block.
08:C18F   8   8   RTS
```

### 08:C190

Start the independent spike blink.

```asm
; Source    M   X   Instruction       Interpretation
08:C190   8  16   SEP #$10
08:C192   8   8   LDA #$20
08:C194   8   8   STA $36           ; Load 32.
08:C196   8   8   LDA #$04
08:C198   8   8   STA $02           ; Select substate four.
08:C19A   8   8   RTS
```

### 08:C19B

Expose the owner immediately on the negative result.

```asm
; Source    M   X   Instruction       Interpretation
08:C19B   8   8   REP #$10
08:C19D   8  16   LDX $3E           ; Resolve the parent offset.
08:C19F   8  16   STZ $003A,X       ; Reset the parent phase.
08:C1A2   8  16   STZ $0035,X       ; Clear the parent protection flag before the later owner pass.
08:C1A5   8  16   SEP #$10
08:C1A7   8   8   LDA #$02
08:C1A9   8   8   STA $02           ; Run the debris state on the next active pass.
08:C1AB   8   8   RTS
```

### 08:C1AC

Request four fragments before the release pass.

```asm
; Source    M   X   Instruction       Interpretation
08:C1AC   8   8   LDA #$02
08:C1AE   8   8   STA $0000         ; Set shared scratch to two.
08:C1B1   8   8   LDA #$2B
08:C1B3   8   8   STA $0001         ; Set the common fragment identifier.
08:C1B6   8   8   LDA #$03
08:C1B8   8   8   JSL $02D9C0       ; Request selector three.
08:C1BC   8   8   LDA #$03
08:C1BE   8   8   JSL $02D9C0       ; Repeat selector three.
08:C1C2   8   8   LDA #$04
08:C1C4   8   8   JSL $02D9C0       ; Request selector four.
08:C1C8   8   8   LDA #$05
08:C1CA   8   8   JSL $02D9C0       ; Request selector five.
08:C1CE   8   8   LDA #$04
08:C1D0   8   8   STA $01           ; Schedule mode four.
08:C1D2   8   8   STZ $02           ; Zero enables the owner writes on the next dispatch.
08:C1D4   8   8   RTS
```

### 08:C1D5

Select the blink mask before decrementing.

```asm
; Source    M   X   Instruction       Interpretation
08:C1D5   8   8   LDA $36
08:C1D7   8   8   BEQ $08:C1F8      ; Zero schedules retirement.
08:C1D9   8   8   CMP #$20
08:C1DB   8   8   BPL $08:C1E7      ; The initial count 32 uses the every-other mask.
08:C1DD   8   8   CMP #$10
08:C1DF   8   8   BPL $08:C1ED      ; Counts 16 to 31 use mask three.
08:C1E1   8   8   AND #$07
08:C1E3   8   8   BNE $08:C1F5      ; Below 16 skip submission unless divisible by eight.
08:C1E5   8   8   BRA $08:C1F1      ; Submit a matching count.
```

### 08:C1E7

Test the opening blink count.

```asm
; Source    M   X   Instruction       Interpretation
08:C1E7   8   8   AND #$01
08:C1E9   8   8   BNE $08:C1F5      ; Odd counts skip submission.
08:C1EB   8   8   BRA $08:C1F1      ; Even counts submit.
```

### 08:C1ED

Finish the blink update.

```asm
; Source    M   X   Instruction       Interpretation
08:C1ED   8   8   AND #$03
08:C1EF   8   8   BNE $08:C1F5      ; Skip unmatched counts.
08:C1F1   8   8   JSL $02D636       ; Submit matching counts.
08:C1F5   8   8   DEC $36           ; Every positive count decrements once.
08:C1F7   8   8   RTS
```

### 08:C1F8

End the blink without a rebuild.

```asm
; Source    M   X   Instruction       Interpretation
08:C1F8   8   8   LDA #$04
08:C1FA   8   8   STA $01           ; Select mode four.
08:C1FC   8   8   STA $02           ; A nonzero substate prevents a parent restart.
08:C1FE   8   8   RTS
```

### 08:C1FF

Move before testing the owner and horizontal arrival.

```asm
; Source    M   X   Instruction       Interpretation
08:C1FF   8   8   JSL $02D636       ; Submit the old position even when the piece is outside the draw window.
08:C203   8   8   JSL $02D7C2       ; Integrate once. Incoming acceleration is zero.
08:C207   8   8   REP #$10
08:C209   8  16   LDX $3E           ; Read the owner offset after movement.
08:C20B   8  16   LDA $0000,X
08:C20E   8  16   BEQ $08:C239      ; An inactive owner detaches this piece.
08:C210   8  16   LDA $0001,X
08:C213   8  16   CMP #$04
08:C215   8  16   BEQ $08:C239      ; An owner in mode four also detaches it.
08:C217   8  16   REP #$20
08:C219  16  16   LDA $05
08:C21B  16  16   SEC
08:C21C  16  16   SBC $0005,X       ; Subtract integer X words. Y never enters this test.
08:C21F  16  16   BPL $08:C225      ; Nonnegative differences bypass the word negation.
08:C221  16  16   EOR #$FFFF
08:C224  16  16   INC A             ; Finish the word negation for a negative word.
08:C225  16  16   CMP #$000A        ; Compare the magnitude with ten.
08:C228  16  16   SEP #$30
08:C22A   8   8   BPL $08:C234      ; BPL tests the sign of the 16-bit compare result retained through SEP. At ordinary gaps ten is still in flight.
08:C22C   8   8   LDA #$10
08:C22E   8   8   STA $36           ; Below ten load 16. For a fixed owner, move 65 leaves 13 or 14 integer pixels and move 66 leaves 8 or 9.
08:C230   8   8   LDA #$08
08:C232   8   8   STA $02           ; Enter settle without clearing the stored velocities.
08:C234   8   8   JSL $04CB31       ; The arrival update still checks contact after changing substate.
08:C238   8   8   RTS
```

### 08:C239

Detach without another contact call.

```asm
; Source    M   X   Instruction       Interpretation
08:C239   8  16   SEP #$10
08:C23B   8   8   LDA #$0A
08:C23D   8   8   STA $02           ; Select detached substate $0A.
08:C23F   8   8   LDA #$40
08:C241   8   8   STA $1E           ; Set downward acceleration to 64 subpixels per update squared.
08:C243   8   8   STZ $1C           ; Clear both bytes of vertical velocity.
08:C245   8   8   STZ $1D
08:C247   8   8   STZ $1A           ; Clear both bytes of horizontal velocity.
08:C249   8   8   STZ $1B
08:C24B   8   8   RTS
```

### 08:C24C

Keep the settling record occupied.

```asm
; Source    M   X   Instruction       Interpretation
08:C24C   8   8   JSL $02D636       ; Submit without moving or checking contact.
08:C250   8   8   DEC $36           ; Decrement the delay before testing.
08:C252   8   8   BNE $08:C25A      ; Return while nonzero.
08:C254   8   8   LDA #$04
08:C256   8   8   STA $01           ; At zero select mode four for the next pass.
08:C258   8   8   STA $02           ; A nonzero substate suppresses the parent restart.
08:C25A   8   8   RTS
```

### 08:C25B

Move a detached piece only after successful submission.

```asm
; Source    M   X   Instruction       Interpretation
08:C25B   8   8   JSL $02D636       ; Submit the prior position.
08:C25F   8   8   LDA $0E
08:C261   8   8   BEQ $08:C268      ; A zero submission byte skips movement and schedules retirement.
08:C263   8   8   JSL $02D7C2       ; Integrate falling motion without checking player contact.
08:C267   8   8   RTS
```

### 08:C268

Schedule a detached release.

```asm
; Source    M   X   Instruction       Interpretation
08:C268   8   8   LDA #$04
08:C26A   8   8   STA $01           ; Select mode four.
08:C26C   8   8   STA $02           ; Keep the owner restart disabled.
08:C26E   8   8   RTS
```

### 02:D7C2

Apply signed byte acceleration before the position update.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C2   8   8   PHP               ; Preserve the caller status.
02:D7C3   8   8   REP #$20
02:D7C5  16   8   SEC
02:D7C6  16   8   LDA $1E
02:D7C8  16   8   AND #$00FF
02:D7CB  16   8   BIT #$0080
02:D7CE  16   8   BEQ $02:D7D3      ; Skip sign extension for a nonnegative vertical byte.
02:D7D0  16   8   ORA #$FF00
02:D7D3  16   8   SBC $1C
02:D7D5  16   8   EOR #$FFFF
02:D7D8  16   8   INC A
02:D7D9  16   8   STA $1C           ; Store old vertical speed minus signed acceleration after negating the reversed subtraction.
02:D7DB  16   8   SEC
02:D7DC  16   8   LDA $1F
02:D7DE  16   8   AND #$00FF
02:D7E1  16   8   BIT #$0080
02:D7E4  16   8   BEQ $02:D7E9      ; Use the same sign extension rule for the horizontal byte.
02:D7E6  16   8   ORA #$FF00
02:D7E9  16   8   SBC $1A
02:D7EB  16   8   EOR #$FFFF
02:D7EE  16   8   INC A
02:D7EF  16   8   STA $1A           ; Store old horizontal speed minus signed acceleration.
02:D7F1  16   8   BRA $02:D78F      ; Continue into the common position integrator.
```

### 02:D78F

Translate the stored velocities into position changes.

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A           ; Add the signed horizontal word to the fractional and low integer X bytes.
02:D795  16   8   STA $04
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Sign extend a negative speed into the high X update.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Write the resulting high X byte.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract the vertical word. Positive native speed therefore moves upward.
02:D7AB  16   8   STA $07
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; Use zero for nonnegative high extension.
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000
02:D7BE   8   8   STA $09           ; Apply the final borrow to high Y.
02:D7C0   8   8   PLP               ; Restore the projectile caller status.
```

### 02:D7C1

Resume the projectile path.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; Long return after the restored byte-mode status.
```

## Sources

- `docs/enemies/native/review/X3-IceDeVoux.md`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp.Enemies.X3/Enemies/Functional/IceDeVoux.cs`
- `XSharp.Enemies.X3/Enemies/Functional/DeVoux.cs`
- `XSharp.Enemies.X3/Enemies/Functional/DeVouxShell.cs`
- `XSharp.Enemies.X3/Enemies/Functional/DeVouxShard.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3ProjectileSlots.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`
- `XSharp.Tests/X3IceDeVouxReviewTests.cs`
- `XSharp.Tests/X3DeVouxCombatTests.cs`

## Open questions

- The 66-movement result assumes no owner displacement, no restricted pass and no interrupted update. The existing slot-pressure test advances shards directly, including fourteen settle calls before the separate body loop. That verifies occupancy but does not demonstrate the interleaved count of three.
- The original shell release at $08:C12D writes through the saved owner offset when its substate is zero without rereading owner status. DeVouxShell.OnDeath checks a live, nonretiring owner outside spikes. Whether a stale owner can survive to that release in a real encounter is open.
- The native fall and rebound paths can preload 48 before debris release restarts it. With native slots, DeVoux.ExposeCore holds Timer at zero until StartRebuild. Compare intermediate state before release even if the later countdown agrees.
- The original makes four independent shard attempts. DeVouxShard.SpawnAround returns on the first failure. For an unchanged full pool later attempts would also fail. No difference in resulting shard count is asserted.
- The live cause of alternate projectile modes 6, 8 and 10, simultaneous weapon interactions, and exact managed scheduling were not tested. This review covers static local code and checked table arithmetic only.
