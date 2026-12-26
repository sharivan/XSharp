# X2 — Sea Canthller bubble launch, velocity capture and expanded contact

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Projectile ID $12 has no stage placement table of its own. Stage $03 event 14 supplies body $29. Its subtype-six part, body ID $2A, responds to command four and passes the encounter body address into the bubble. The ordinary scan processes projectiles before bodies. A part creates the shot with integer coordinates, then the shot copies body velocity on its own setup visit. Flight moves before snapping velocity and sampling terrain. A burst changes the rectangle one visit after the triggering decision, then checks contact on 19 more visits. An independent arithmetic replay seeded from each of the 14 bubble tracks in the supplied CSV matched all 386 subsequent position and velocity tuples. This is a fixture check only.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| ROM data bank $06 | $F3AA | 2 | Response class three reads a relative offset of $0124. Numerically the first three response entries are 3, 5 and 10. All are at least the initial HP of three, subject to the earlier weapon eligibility and overlap checks. | `01:D08F`, `08:DAB9`, `08:DAD4`, `08:DB02` |
| Projectile $12 at $1318 + $40*n | +$00 | 1 | Activation byte. A new shot increments zero to one and therefore takes the positive branch of an alternate scan. | `03:9442`, `80:D162`, `80:D188` |
| Projectile $12 at $1318 + $40*n | +$01 | 1 | Even lifecycle offset. Zero sets up, two flies, four dispatches shutdown. The setup visit does not submit a draw. | `01:D070`, `01:D0C2`, `01:D12B` |
| Projectile $12 at $1318 + $40*n | +$02 | 1 | During shutdown zero selects expansion, two runs the timer and four releases without expansion. | `01:D127`, `01:D12E`, `01:D14C` |
| Projectile $12 at $1318 + $40*n | +$04 | 3 | Horizontal position consists of fraction and little-endian integer. Spawning writes only integer X, equal to part X plus sixty. Integration consumes all three bytes. | `03:945B`, `00:D9B6`, `00:D9C3` |
| Projectile $12 at $1318 + $40*n | +$07 | 3 | Vertical fraction followed by integer Y. Spawning copies only part Y. Integration subtracts upward velocity from this coordinate. | `03:9460`, `00:D9CC`, `00:D9DF` |
| Projectile $12 at $1318 + $40*n | +$0A | 1 | Projectile-pool ID $12 selects $FA37 + $24. The coincident number in a stage event family does not select this routine. | `03:9447`, `80:D1BA` |
| Projectile $12 at $1318 + $40*n | +$0E | 1 | The scanner clears only bit seven. Contact and weapon checks require a nonzero remaining byte. No new position submission occurs during expansion. | `80:D1B8`, `08:D758`, `08:D7A8`, `01:D156` |
| Projectile $12 at $1318 + $40*n | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units. Integrate first, then snap the entire range 0 through 255 to zero. A negative fraction remains active. Track four starts at 123 and moves 115 subpixels before storing zero. | `01:D0AF`, `01:D0CB`, `00:D936`, `00:D953`, `01:D0DD` |
| Projectile $12 at $1318 + $40*n | +$1C | 2 | Signed upward velocity in 1/256 pixel units. Apply minus four before integration. Only a result strictly below -256 clamps and disables further acceleration. | `01:D0B4`, `00:D928`, `01:D0E7`, `01:D0EF`, `01:D0F3` |
| Projectile $12 at $1318 + $40*n | +$1E | 2 | Two bytes. Vertical decrement four at +$1E and horizontal magnitude eight at +$1F. Each can stop independently. | `01:D0BA`, `01:D0BE`, `01:D0DF`, `01:D0F3` |
| Projectile $12 at $1318 + $40*n | +$20 | 2 | Rectangle word in ordinary DBR $06. $E008 gives zero center offsets and half extents 5 by 6. $E012 gives centered half extents 12 by 12. | `01:D0A8`, `01:D13E`, `08:D76E` |
| Projectile $12 at $1318 + $40*n | +$26 | 1 | Contact amount four both during flight and in the expanded state. | `01:D097`, `01:D144` |
| Projectile $12 at $1318 + $40*n | +$27 | 1 | Initial HP three. The contact service tests the entire byte. The weapon service first masks bit seven and may set it again. | `01:D093`, `08:D754`, `08:D79E`, `08:DB36` |
| Projectile $12 at $1318 + $40*n | +$28 | 1 | Incoming weapon response row three, indexed by twice this selector. | `01:D08F`, `08:DAB2`, `08:DAB9` |
| Projectile $12 at $1318 + $40*n | +$29 | 2 | Signed probe coordinate corrections. Both are zero for the foreground test, so no rectangle radius is added. | `01:D0F7`, `01:D0F9`, `08:CB78`, `08:CB8B` |
| Projectile $12 at $1318 + $40*n | +$37 | 2 | Link to the encounter body. The part passes its own +$33 word. Setup samples body velocities once without a local ID or activation check. | `03:9463`, `03:9465`, `01:D0AA`, `01:D0AC`, `01:D0B1` |
| Projectile $12 at $1318 + $40*n | +$39 | 1 | Expansion countdown loaded with twenty. The decremented values 19 through 1 attempt contact. Zero releases with no contact call. | `01:D148`, `01:D152`, `01:D154` |
| Projectile $12 at $1318 + $40*n | +$3A | 1 | Cached initial attributes merged into +$11 before contact. Positive weapon return removes mask $0E from the current byte. | `01:D087`, `01:D103`, `01:D105`, `01:D117` |
| Encounter part $2A | +$33 | 2 | Direct page of the encounter body. Used to follow coordinates, inspect command four and forward a stable slot address to the projectile. | `07:D7F0`, `03:9489`, `03:9405`, `03:9463` |
| Encounter part $2A | +$0F | 1 | Sequence flags sampled before advancing. High bit ends the attack first. Otherwise a nonzero low-seven-bit value attempts one shot per dispatched update. | `03:941C`, `03:941E`, `03:9432`, `03:9434`, `03:918C` |
| Encounter body $29 | +$3B | 1 | Command four arms a living subtype-six part. Sequence completion clears the command. Projectile pool exhaustion leaves it untouched. | `03:9407`, `03:940A`, `03:9424`, `03:943D` |
| ROM data bank $06 | $CC8A | 8 | The record at zero-based index six selects behavior four at byte six. Eight verified action offsets in ascending subtype order are 0, 8, 2, 0, 0, 0, 4, 0. | `03:90E6`, `03:9107`, `03:9169` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA5B` | `F2 FA` | `80` | `80:FAF2` | `80:D1BE` | Program-bank word at $FA37 plus twice ID $12. Dispatch at $80D1BE uses the $80 mirror. |
| `01:D075` | `7B D0` | `01` | `01:D07B` | `01:D072` | Byte offset $00. Initialize and sample the linked body velocity. |
| `01:D077` | `C5 D0` | `01` | `01:D0C5` | `01:D072` | Byte offset $02. Cull before motion and choose drag by the sign of horizontal velocity. |
| `01:D079` | `2E D1` | `01` | `01:D12E` | `01:D072` | Byte offset $04. Dispatch the shutdown phase. |
| `01:D133` | `39 D1` | `01` | `01:D139` | `01:D130` | Byte offset $00. Expand the contact rectangle and request an independent effect. |
| `01:D135` | `52 D1` | `01` | `01:D152` | `01:D130` | Byte offset $02. Spend the burst lifetime. |
| `01:D137` | `5A D1` | `01` | `01:D15A` | `01:D130` | Byte offset $04. Reset this projectile slot. |
| `01:D0A6` | `08 E0` | `06` | `06:E008` | `01:D0A5` | Small contact descriptor in normal DBR $06. |
| `01:D13C` | `12 E0` | `06` | `06:E012` | `01:D13B` | Expanded contact descriptor in normal DBR $06. |
| `80:FBE2` | `2C FD` | `80` | `80:FD2C` | `80:D225` | Body ID $2A selects this local wrapper. |
| `03:90CA` | `D0 90` | `03` | `03:90D0` | `03:90C7` | Part setup. |
| `03:90CC` | `32 91` | `03` | `03:9132` | `03:90C7` | Active part. |
| `03:91AB` | `F8 93` | `03` | `03:93F8` | `03:9169` | Behavior four from the subtype-six row. |
| `03:91AD` | `F8 93` | `03` | `03:93F8` | `03:9169` | Behavior six aliases the same action. No subtype among the eight startup rows selects six. |
| `03:9108` | `60 CC` | `06` | `06:CC60` | `03:9107` | Indexed behavior column of eight-byte rows under DBR $06. |
| `80:FBE0` | `27 FD` | `80` | `80:FD27` | `80:D225` | Body ID $29, stage $03 event 14. |
| `07:D767` | `6D D7` | `07` | `07:D76D` | `07:D764` | Startup step selection. |
| `08:DABA` | `A4 F3` | `06` | `06:F3A4` | `08:DAB9` | Base for the receiver class directory, ordinary DBR $06. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Snapshot and dispatch in the projectile pool. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Shared helper. |
| `80:FAF3` | `70 D0 01` | encoded | `01:D070` | `80:FAF2` | Dispatch the Sea Canthller bubble. |
| `01:D0C6` | `13 D8 00` | encoded | `00:D813` | `01:D0C5` | Check the pre-movement removal window. |
| `01:D0D0` | `19 D9 00` | encoded | `00:D919` | `01:D0CF` | Subtract vertical and horizontal adjustments. |
| `01:D0D6` | `3A D9 00` | encoded | `00:D93A` | `01:D0D5` | Subtract vertical adjustment but add horizontal adjustment. |
| `01:D0FC` | `5C CB 08` | encoded | `08:CB5C` | `01:D0FB` | Long-call wrapper for terrain sampling. |
| `01:D108` | `52 D7 08` | encoded | `08:D752` | `01:D107` | Gate contact on the stored slot state. |
| `01:D10E` | `9A D7 08` | encoded | `08:D79A` | `01:D10D` | Test incoming weapon slots. |
| `01:D14F` | `F0 E0 08` | encoded | `08:E0F0` | `01:D14E` | Prepare the independent burst effect. |
| `01:D157` | `52 D7 08` | encoded | `08:D752` | `01:D156` | Gate contact on the stored slot state. |
| `01:D15B` | `67 DB 00` | encoded | `00:DB67` | `01:D15A` | Release the projectile slot. |
| `80:FD2D` | `C5 90 03` | encoded | `03:90C5` | `80:FD2C` | Select the linked part lifecycle. |
| `03:9161` | `87 94` | `03` | `03:9487` | `03:9160` | Follow the body. |
| `03:917A` | `9A D7 08` | encoded | `08:D79A` | `03:9179` | Test incoming weapon slots. |
| `03:9189` | `52 D7 08` | encoded | `08:D752` | `03:9188` | Gate contact on the stored slot state. |
| `03:943A` | `1C DB 00` | encoded | `00:DB1C` | `03:9439` | Scan the projectile allocation range. |
| `80:CED0` | `7C D1` | `80` | `80:D17C` | `80:CECF` | Alternate projectile pass. |
| `80:CED5` | `5A D1` | `80` | `80:D15A` | `80:CED4` | Scan all eight projectile slots. |
| `80:CEEF` | `C1 D1` | `80` | `80:D1C1` | `80:CEEE` | Dispatch active bodies in increasing slot order. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Dispatch the body-pool parent and part. |
| `08:CB5D` | `60 CB` | `08` | `08:CB60` | `08:CB5C` | Prepare the current-object sample. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | Resolve a weapon response using the projectile row. |
| `80:FD28` | `62 D7 07` | encoded | `07:D762` | `80:FD27` | Select the encounter lifecycle. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D15A

Scan all eight projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; First slot is $1318.
80:D15F  16   8   TCD
80:D160  16   8   SEP #$30          ; Normalize byte widths.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Skip a free slot.
80:D166   8   8   JSR $D1AA         ; Snapshot and dispatch an active slot.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; Divert to the alternate stride check if $1F26 changes.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Increment by $40.
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F      ; The limit $1518 is exclusive.
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Alternate projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197
80:D188   8   8   BPL $80:D18F      ; Positive activation bytes take the status path.
80:D18A   8   8   JSR $D1B4         ; Negative active bytes skip the previous-position snapshot and still dispatch.
80:D18D   8   8   BRA $80:D197
```

### 80:D18F

Resubmit or skip positive slots during alternate processing.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; A clear status high bit skips resubmission.
80:D193   8   8   JSL $00D859       ; Position check without projectile motion or timer spending.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; If the mode clears, resume the ordinary scan.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181      ; Repeat at the next projectile slot.
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Snapshot and dispatch in the projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save integer X at +$22.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Save integer Y at +$24.
80:D1B4  16   8   SEP #$20
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear status bit seven.
80:D1BA   8   8   LDA $0A           ; Double the ID byte.
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; ID $12 selects word $FA5B in the program bank.
```

### 80:FAF2

Family table $FA37, ID $12 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FAF2   8   8   JSL $01D070       ; Long call into bank $01.
80:FAF6   8   8   RTS               ; Return to the scanner via its original near call.
```

### 01:D070

Dispatch the Sea Canthller bubble.

```asm
; Source    M   X   Instruction       Interpretation
01:D070   8   8   LDX $01
01:D072   8   8   JMP ($D075,X)     ; +$01 selects setup, flight or shutdown.
```

### 01:D07B

Initialize and sample the linked body velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:D07B   8   8   LDA $7F8247
01:D07F   8   8   STA $18
01:D081   8   8   LDA $7F8347
01:D085   8   8   STA $11
01:D087   8   8   STA $3A           ; Save the initial attribute byte for later merges.
01:D089   8   8   LDA #$04
01:D08B   8   8   STA $12           ; Queue offset four.
01:D08D   8   8   LDA #$03
01:D08F   8   8   STA $28           ; Weapon response row three.
01:D091   8   8   LDA #$03
01:D093   8   8   STA $27           ; Seed health three.
01:D095   8   8   LDA #$04
01:D097   8   8   STA $26           ; Contact amount four.
01:D099   8   8   LDA #$35
01:D09B   8   8   STA $16
01:D09D   8   8   LDA #$0C
01:D09F   8   8   JSL $08C690       ; Start sequence twelve.
01:D0A3   8   8   REP #$30
01:D0A5  16  16   LDA #$E008
01:D0A8  16  16   STA $20           ; Install the small rectangle.
01:D0AA  16  16   LDX $37           ; Fetch a word pointer to the encounter body.
01:D0AC  16  16   LDA $001A,X
01:D0AF  16  16   STA $1A           ; Copy its horizontal velocity.
01:D0B1  16  16   LDA $001C,X
01:D0B4  16  16   STA $1C           ; Copy its vertical velocity.
01:D0B6  16  16   SEP #$30
01:D0B8   8   8   LDA #$08
01:D0BA   8   8   STA $1F           ; Horizontal adjustment eight.
01:D0BC   8   8   LDA #$04
01:D0BE   8   8   STA $1E           ; Vertical adjustment four.
01:D0C0   8   8   LDA #$02
01:D0C2   8   8   STA $01           ; Select flight. Return without a motion or draw call.
01:D0C4   8   8   RTL
```

### 01:D0C5

Cull before motion and choose drag by the sign of horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:D0C5   8   8   JSL $00D813
01:D0C9   8   8   BCS $01:D125      ; Carry selects a direct removal request with no burst.
01:D0CB   8   8   LDA $1B
01:D0CD   8   8   BMI $01:D0D5      ; A negative velocity takes the add-eight path.
01:D0CF   8   8   JSL $00D919       ; Nonnegative velocity takes the subtract-eight path before integration.
01:D0D3   8   8   BRA $01:D0D9
```

### 01:D0D5

Integrate from a negative horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:D0D5   8   8   JSL $00D93A       ; Add the horizontal adjustment and subtract the vertical adjustment.
```

### 01:D0D9

Snap velocity after motion, then check terrain, contact and weapons in order.

```asm
; Source    M   X   Instruction       Interpretation
01:D0D9   8   8   LDA $1B
01:D0DB   8   8   BNE $01:D0E1      ; Only a zero high byte snaps. This includes positive fractions below one pixel.
01:D0DD   8   8   STZ $1A           ; Clear the remaining horizontal fraction.
01:D0DF   8   8   STZ $1F           ; Stop the horizontal adjustment.
01:D0E1   8   8   REP #$20
01:D0E3  16   8   LDA $1C
01:D0E5  16   8   BPL $01:D0F5      ; Nonnegative vertical speeds skip the lower limit.
01:D0E7  16   8   CMP #$FF00
01:D0EA  16   8   BPL $01:D0F5      ; Negative values at least $FF00 also skip it, including equality.
01:D0EC  16   8   LDA #$FF00
01:D0EF  16   8   STA $1C           ; Clamp to minus one pixel per visit after displacement.
01:D0F1  16   8   SEP #$20
01:D0F3   8   8   STZ $1E           ; Clear the vertical adjustment only on the strict overshoot.
01:D0F5   8   8   SEP #$20
01:D0F7   8   8   STZ $29           ; Clear both signed probe offsets.
01:D0F9   8   8   STZ $2A
01:D0FB   8   8   JSL $08CB5C       ; Sample the post-move origin.
01:D0FF   8   8   CMP #$33
01:D101   8   8   BCS $01:D121      ; Compare the full material byte against $33. Equality selects the burst.
01:D103   8   8   LDA $3A
01:D105   8   8   TSB $11           ; Restore initial attribute bits.
01:D107   8   8   JSL $08D752       ; Resolve contact before weapon handling.
01:D10B   8   8   BNE $01:D121      ; Any nonzero contact return selects the burst.
01:D10D   8   8   JSL $08D79A
01:D111   8   8   BEQ $01:D119      ; Zero weapon result continues animation.
01:D113   8   8   BMI $01:D121      ; Negative weapon result selects the burst.
01:D115   8   8   LDA #$0E
01:D117   8   8   TRB $11           ; A positive weapon result clears attribute mask $0E.
01:D119   8   8   JSL $08C673       ; Only the surviving path advances the sequence.
01:D11D   8   8   JML $00D859       ; Submit the updated position last.
```

### 01:D121

Request a burst.

```asm
; Source    M   X   Instruction       Interpretation
01:D121   8   8   LDA #$00          ; Select shutdown offset zero for terrain, contact or a negative weapon result.
01:D123   8   8   BRA $01:D127
```

### 01:D125

Request removal or commit the pending burst.

```asm
; Source    M   X   Instruction       Interpretation
01:D125   8   8   LDA #$04          ; Out-of-range status selects shutdown offset four.
01:D127   8   8   STA $02           ; Save offset zero or four.
01:D129   8   8   LDA #$04
01:D12B   8   8   STA $01           ; Lifecycle four starts on the next controller visit.
01:D12D   8   8   RTL
```

### 01:D12E

Dispatch the shutdown phase.

```asm
; Source    M   X   Instruction       Interpretation
01:D12E   8   8   LDX $02
01:D130   8   8   JMP ($D133,X)     ; +$02 chooses burst setup, countdown or immediate slot reset.
```

### 01:D139

Expand the contact rectangle and request an independent effect.

```asm
; Source    M   X   Instruction       Interpretation
01:D139   8   8   REP #$20
01:D13B  16   8   LDA #$E012
01:D13E  16   8   STA $20           ; Install a 12 by 12 half-extent rectangle.
01:D140  16   8   SEP #$20
01:D142   8   8   LDA #$04
01:D144   8   8   STA $26           ; Keep the contact amount at four.
01:D146   8   8   LDA #$14
01:D148   8   8   STA $39           ; Seed twenty visits.
01:D14A   8   8   LDA #$02
01:D14C   8   8   STA $02           ; Select the countdown before effect allocation.
01:D14E   8   8   JML $08E0F0       ; Tail-call the effect helper. No contact call occurs on this setup visit.
```

### 01:D152

Spend the burst lifetime.

```asm
; Source    M   X   Instruction       Interpretation
01:D152   8   8   DEC $39
01:D154   8   8   BEQ $01:D15A      ; A zero result releases without testing contact.
01:D156   8   8   JML $08D752       ; Counts nineteen through one invoke the shared contact routine with no motion, animation or new queue submission.
```

### 01:D15A

Reset this projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
01:D15A   8   8   JML $00DB67       ; Both the expired countdown and the out-of-range branch use the same reset.
```

### 07:D7C1

Begin the Sea Canthller part allocation loop.

```asm
; Source    M   X   Instruction       Interpretation
07:D7C1   8   8   REP #$10
07:D7C3   8  16   LDA #$07          ; Start at part seven.
07:D7C5   8  16   STA $34
07:D7C7   8  16   JSL $00DAE5       ; Request a body slot with word indexes.
07:D7CB   8  16   BEQ $07:D7D0      ; On success initialize the next part.
07:D7CD   8  16   SEP #$10
07:D7CF   8   8   RTL               ; Return early on failure without undoing earlier allocations.
```

### 07:D7D0

Install the body pointer in each part.

```asm
; Source    M   X   Instruction       Interpretation
07:D7D0   8  16   INC $0000,X
07:D7D3   8  16   LDA #$2A
07:D7D5   8  16   STA $000A,X       ; Set body-pool ID $2A.
07:D7D8   8  16   LDA $34
07:D7DA   8  16   STA $000B,X       ; Store the part index as subtype.
07:D7DD   8  16   STZ $0001,X
07:D7E0   8  16   REP #$20
07:D7E2  16  16   STZ $0002,X       ; Clear both action fields.
07:D7E5  16  16   LDA $05
07:D7E7  16  16   STA $0005,X
07:D7EA  16  16   LDA $08
07:D7EC  16  16   STA $0008,X
07:D7EF  16  16   TDC
07:D7F0  16  16   STA $0033,X       ; Parent direct page becomes the word at part +$33.
07:D7F3  16  16   SEP #$20
07:D7F5   8  16   DEC $34
07:D7F7   8  16   BPL $07:D7C7      ; Continue through index zero.
07:D7F9   8  16   REP #$20
07:D7FB  16  16   LDA #$0200
07:D7FE  16  16   STA $37
07:D800  16  16   SEP #$30
07:D802   8   8   LDA #$02
07:D804   8   8   STA $01           ; Select the main body update only after completing the loop.
07:D806   8   8   LDA $CB7D
07:D809   8   8   STA $02
07:D80B   8   8   STZ $03
07:D80D   8   8   RTL
```

### 80:D211

Dispatch the body-pool parent and part.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
80:D221   8   8   LDA $0A           ; Double the body ID.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; The part is body ID $2A, distinct from projectile $12.
```

### 80:FD2C

Part ID $2A bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD2C   8   8   JSL $0390C5       ; Call the shared linked-part controller.
80:FD30   8   8   RTS
```

### 03:90C5

Select the linked part lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
03:90C5   8   8   LDX $01
03:90C7   8   8   JMP ($90CA,X)     ; Zero selects part setup and two selects the active part.
```

### 03:90D0

Wait for the global setup gate.

```asm
; Source    M   X   Instruction       Interpretation
03:90D0   8   8   LDA $0040
03:90D3   8   8   BEQ $03:90D6      ; Only zero permits initialization.
03:90D5   8   8   RTL
```

### 03:90D6

Use subtype six to select behavior offset four.

```asm
; Source    M   X   Instruction       Interpretation
03:90D6   8   8   JSL $00DA22
03:90DA   8   8   LDA $11
03:90DC   8   8   ORA #$40
03:90DE   8   8   STA $11
03:90E0   8   8   STA $35
03:90E2   8   8   STZ $36
03:90E4   8   8   STZ $3C
03:90E6   8   8   LDA $0B           ; Three shifts scale the part number by eight.
03:90E8   8   8   ASL A
03:90E9   8   8   ASL A
03:90EA   8   8   ASL A
03:90EB   8   8   TAX
03:90EC   8   8   REP #$20
03:90EE  16   8   LDA $CC5A,X       ; Read the rectangle word from normal data bank $06.
03:90F1  16   8   STA $20
03:90F3  16   8   SEP #$20
03:90F5   8   8   STZ $28
03:90F7   8   8   LDA #$03
03:90F9   8   8   STA $26
03:90FB   8   8   STZ $30
03:90FD   8   8   LDA $CC5C,X
03:9100   8   8   STA $27           ; Store initial HP. For subtype six this is twelve.
03:9102   8   8   LDA $CC5D,X
03:9105   8   8   STA $12
03:9107   8   8   LDA $CC60,X       ; Subtype six reads $06:CC90, whose byte is four.
03:910A   8   8   STA $02           ; Select the action by byte offset.
03:910C   8   8   LDA $CC5E,X
03:910F   8   8   JSL $08C690
03:9113   8   8   LDA $02
03:9115   8   8   CMP #$08
03:9117   8   8   BNE $03:912B      ; Four skips the separate offset-eight setup.
```

### 03:912B

Finish part setup.

```asm
; Source    M   X   Instruction       Interpretation
03:912B   8   8   LDA #$02
03:912D   8   8   STA $01           ; Enter the active lifecycle.
03:912F   8   8   STZ $03           ; Clear the action latch.
03:9131   8   8   RTL
```

### 03:9132

Guard attacks with the parent exit signal.

```asm
; Source    M   X   Instruction       Interpretation
03:9132   8   8   LDA $1F5A
03:9135   8   8   BEQ $03:9160      ; A zero signal permits active processing.
03:9137   8   8   LDA $02
03:9139   8   8   CMP #$08
03:913B   8   8   BNE $03:9155      ; Subtype six bypasses the special searchlight restoration.
```

### 03:9155

Leave attack processing on an encounter exit.

```asm
; Source    M   X   Instruction       Interpretation
03:9155   8   8   LDA $35
03:9157   8   8   TSB $11
03:9159   8   8   LDA #$04
03:915B   8   8   STA $30
03:915D   8   8   STA $01           ; Select the part exit and return before firing or advancing the pose.
03:915F   8   8   RTL
```

### 03:9160

Run the linked action before advancing the sequence.

```asm
; Source    M   X   Instruction       Interpretation
03:9160   8   8   JSR $9487         ; Copy current integer position from the body.
03:9163   8   8   LDA $35
03:9165   8   8   TSB $11
03:9167   8   8   LDX $02
03:9169   8   8   JSR ($91A7,X)     ; Offset four dispatches through $91AB.
03:916C   8   8   SEP #$30
03:916E   8   8   STZ $28
03:9170   8   8   LDA $1F5C
03:9173   8   8   BNE $03:9179
03:9175   8   8   LDA #$02
03:9177   8   8   STA $28
03:9179   8   8   JSL $08D79A       ; Resolve weapon contact after the action.
03:917D   8   8   BEQ $03:9188
03:917F   8   8   BPL $03:9184
03:9181   8   8   JSR $96F4
03:9184   8   8   LDA #$0E
03:9186   8   8   TRB $11
03:9188   8   8   JSL $08D752
03:918C   8   8   JSL $08C673       ; Advance the pose only after consuming the incoming flags.
03:9190   8   8   REP #$10
03:9192   8  16   LDX $33           ; Load the body slot again.
03:9194   8  16   LDA $000B,X
03:9197   8  16   SEP #$10
03:9199   8   8   BEQ $03:91A3
03:919B   8   8   LDA $09CC
03:919E   8   8   BIT #$01
03:91A0   8   8   BEQ $03:91A3
03:91A2   8   8   RTL
```

### 03:9487

Follow the body.

```asm
; Source    M   X   Instruction       Interpretation
03:9487   8   8   REP #$30
03:9489  16  16   LDX $33           ; Read the body address saved in part +$33.
03:948B  16  16   LDA $0005,X
03:948E  16  16   STA $05           ; Copy integer X.
03:9490  16  16   LDA $0008,X
03:9493  16  16   STA $08           ; Copy integer Y.
03:9495  16  16   SEP #$30
03:9497   8   8   RTS
```

### 03:93F8

Require a living part before starting a new attack.

```asm
; Source    M   X   Instruction       Interpretation
03:93F8   8   8   SEP #$20
03:93FA   8   8   LDX $03
03:93FC   8   8   BNE $03:941C      ; An armed attack tests the animation flags directly.
03:93FE   8   8   LDA $27
03:9400   8   8   BNE $03:9403      ; A nonzero HP byte permits testing the body command.
03:9402   8   8   RTS
```

### 03:9403

Recognize body command four.

```asm
; Source    M   X   Instruction       Interpretation
03:9403   8   8   REP #$10
03:9405   8  16   LDX $33           ; Load the body slot.
03:9407   8  16   LDA $003B,X       ; Read its +$3B command.
03:940A   8  16   CMP #$04
03:940C   8  16   SEP #$10
03:940E   8   8   BEQ $03:9411      ; On equality start the bubble sequence.
03:9410   8   8   RTS
```

### 03:9411

Arm the part.

```asm
; Source    M   X   Instruction       Interpretation
03:9411   8   8   LDA #$0B
03:9413   8   8   JSL $08C690       ; Start sequence eleven.
03:9417   8   8   LDA #$02
03:9419   8   8   STA $03           ; Latch step two. No projectile request yet.
03:941B   8   8   RTS
```

### 03:941C

Finish on a negative animation flag.

```asm
; Source    M   X   Instruction       Interpretation
03:941C   8   8   LDA $0F
03:941E   8   8   BPL $03:9432      ; Bit seven takes priority over every low bit.
03:9420   8   8   REP #$10
03:9422   8  16   LDX $33
03:9424   8  16   STZ $003B,X       ; Clear the parent command.
03:9427   8  16   SEP #$10
03:9429   8   8   LDA #$0E
03:942B   8   8   JSL $08C690       ; Return to sequence fourteen.
03:942F   8   8   STZ $03           ; Disarm.
03:9431   8   8   RTS
```

### 03:9432

Test remaining pose flags.

```asm
; Source    M   X   Instruction       Interpretation
03:9432   8   8   AND #$7F
03:9434   8   8   BNE $03:9437      ; Any nonzero low seven bits can attempt a shot each visit. No edge latch appears here.
03:9436   8   8   RTS
```

### 03:9437

Request a projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
03:9437   8   8   REP #$10
03:9439   8  16   JSL $00DB1C       ; The shared allocator scans eight slots.
03:943D   8  16   BEQ $03:9442      ; On exhaustion return without resetting the attack latch or body command.
03:943F   8  16   SEP #$10
03:9441   8   8   RTS
```

### 03:9442

Initialize projectile ID $12 with a link to the body.

```asm
; Source    M   X   Instruction       Interpretation
03:9442   8  16   INC $0000,X
03:9445   8  16   LDA #$12
03:9447   8  16   STA $000A,X       ; Set ID $12.
03:944A   8  16   STZ $000B,X       ; Clear subtype.
03:944D   8  16   STZ $0001,X
03:9450   8  16   REP #$20
03:9452  16  16   STZ $0002,X       ; Clear the phase word.
03:9455  16  16   LDA $05
03:9457  16  16   CLC
03:9458  16  16   ADC #$003C        ; Add sixty pixels to the part X.
03:945B  16  16   STA $0005,X       ; Only the integer X word is written.
03:945E  16  16   LDA $08
03:9460  16  16   STA $0008,X       ; Copy integer Y without an offset.
03:9463  16  16   LDA $33           ; Fetch the linked body address, not the part address.
03:9465  16  16   STA $0037,X       ; Transfer it to shot +$37 for later velocity capture.
03:9468  16  16   SEP #$30
03:946A   8   8   RTS
```

### 00:DB1C

Scan the projectile allocation range.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8  16   REP #$30
00:DB1E  16  16   LDX #$1318
00:DB21  16  16   LDA $0000,X       ; Require both activity and lifecycle to be zero.
00:DB24  16  16   BEQ $00:DAFF      ; A match leaves Z set via $00:DAFF.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance by $40.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Stop at $1518 exclusive.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Return one with word indexes when exhausted.
00:DB35   8  16   RTL
```

### 80:CECA

Choose the projectile scan before the other object pools.

```asm
; Source    M   X   Instruction       Interpretation
80:CECA   8   8   LDA $1F26
80:CECD   8   8   BEQ $80:CED4      ; Zero $1F26 selects the normal pass.
80:CECF   8   8   JSR $D17C         ; Otherwise call the alternate projectile pass.
80:CED2   8   8   BRA $80:CED7
```

### 80:CED4

Run ordinary projectile processing.

```asm
; Source    M   X   Instruction       Interpretation
80:CED4   8   8   JSR $D15A         ; Process shots before scenery and bodies.
80:CED7   8   8   LDX $1F28
80:CEDA   8   8   BEQ $80:CEE1      ; Select the ordinary scenery pass if the flag is zero.
80:CEDC   8   8   JSR $CFC3
80:CEDF   8   8   BRA $80:CEE4
```

### 80:CEE1

Process scenery and choose the later body scan.

```asm
; Source    M   X   Instruction       Interpretation
80:CEE1   8   8   JSR $CFA1
80:CEE4   8   8   LDA $1F27
80:CEE7   8   8   BEQ $80:CEEE      ; Zero $1F27 selects ordinary bodies.
80:CEE9   8   8   JSR $D1E3         ; Otherwise select the alternate pass.
80:CEEC   8   8   BRA $80:CEF1
```

### 80:CEEE

Run the ordinary body scan.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE   8   8   JSR $D1C1         ; A bubble created by a part here has missed this iteration of the earlier projectile pass.
```

### 80:D1C1

Dispatch active bodies in increasing slot order.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; Start at $0D18.
80:D1C6  16   8   TCD
80:D1C7  16   8   SEP #$30
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0
80:D1CD   8   8   JSR $D211         ; Invoke the body controller.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040        ; Advance by $40 bytes.
80:D1DB  16   8   CMP #$10D8
80:D1DE  16   8   BCC $80:D1C6      ; Stop before $10D8.
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 00:D813

Check the pre-movement removal window.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180        ; Permit X minus camera X from -64 through 319 under the unsigned offset comparison.
00:D822  16   8   BCS $00:D831      ; If X fails keep carry set and skip Y.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Permit Y minus camera Y from -64 through 287.
00:D831  16   8   SEP #$20          ; Return to byte A preserving carry.
00:D833   8   8   RTL
```

### 00:D919

Subtract vertical and horizontal adjustments.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF
00:D922  16   8   SBC $1C
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; Store vertical velocity minus the unsigned adjustment at +$1E.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF
00:D930  16   8   SBC $1A
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; Subtract +$1F from horizontal velocity.
00:D938  16   8   BRA $00:D9B0      ; Continue with word A.
```

### 00:D93A

Subtract vertical adjustment but add horizontal adjustment.

```asm
; Source    M   X   Instruction       Interpretation
00:D93A   8   8   PHP
00:D93B   8   8   REP #$20
00:D93D  16   8   SEC
00:D93E  16   8   LDA $1E
00:D940  16   8   AND #$00FF
00:D943  16   8   SBC $1C
00:D945  16   8   EOR #$FFFF
00:D948  16   8   INC A
00:D949  16   8   STA $1C           ; Apply the same vertical rule.
00:D94B  16   8   CLC
00:D94C  16   8   LDA $1F
00:D94E  16   8   AND #$00FF
00:D951  16   8   ADC $1A
00:D953  16   8   STA $1A           ; Add +$1F for negative horizontal velocity.
00:D955  16   8   BRA $00:D9B0
```

### 00:D9B0

Integrate both 24-bit positions.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Add signed X velocity to the low two position bytes.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Carry its sign into the high byte.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C
00:D9CC  16   8   STA $07           ; Subtract upward velocity before the flight clamp.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Propagate signed borrow.
00:D9E1   8   8   PLP               ; Restore entry widths before RTL.
```

### 08:CB5C

Long-call wrapper for terrain sampling.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5C   8   8   JSR $CB60         ; Sample the current direct page.
08:CB5F   8   8   RTL
```

### 08:CB60

Prepare the current-object sample.

```asm
; Source    M   X   Instruction       Interpretation
08:CB60   8   8   PHD
08:CB61   8   8   PHX
08:CB62   8   8   PHP
08:CB63   8   8   REP #$30
08:CB65  16  16   TDC
08:CB66  16  16   TAX               ; X becomes the original direct page.
08:CB67  16  16   LDA #$0000
08:CB6A  16  16   TCD               ; Set D to zero for scratch.
08:CB6B  16  16   SEP #$20
08:CB6D   8  16   BRA $08:CB76
```

### 08:CB76

Sample the foreground material.

```asm
; Source    M   X   Instruction       Interpretation
08:CB76   8  16   STZ $01
08:CB78   8  16   LDA $29,X         ; Read the signed X adjustment, zeroed by this projectile.
08:CB7A   8  16   BPL $08:CB7E
08:CB7C   8  16   DEC $01
08:CB7E   8  16   CLC
08:CB7F   8  16   ADC $05,X
08:CB81   8  16   STA $00
08:CB83   8  16   LDA $06,X
08:CB85   8  16   ADC $01
08:CB87   8  16   STA $01
08:CB89   8  16   STZ $03
08:CB8B   8  16   LDA $2A,X         ; Read the signed Y adjustment.
08:CB8D   8  16   BPL $08:CB91
08:CB8F   8  16   DEC $03
08:CB91   8  16   CLC
08:CB92   8  16   ADC $08,X
08:CB94   8  16   STA $02
08:CB96   8  16   AND #$F0
08:CB98   8  16   STA $0A
08:CB9A   8  16   LDA $09,X
08:CB9C   8  16   ADC $03
08:CB9E   8  16   STA $03
08:CBA0   8  16   STA $0B
08:CBA2   8  16   LDA $00
08:CBA4   8  16   AND #$0F
08:CBA6   8  16   INC A
08:CBA7   8  16   STA $0C
08:CBA9   8  16   LDA $02
08:CBAB   8  16   AND #$0F
08:CBAD   8  16   INC A
08:CBAE   8  16   STA $0E
08:CBB0   8  16   REP #$20
08:CBB2  16  16   JSR $CC3C         ; Map the coordinate to a foreground index.
08:CBB5  16  16   LDA $7E2800,X     ; Fetch the map word.
08:CBB9  16  16   TAY
08:CBBA  16  16   LDA $09C2
08:CBBD  16  16   STA $10
08:CBBF  16  16   LDA $09C4
08:CBC2  16  16   STA $12
08:CBC4  16  16   LDA [$10],Y       ; Read the material through the long pointer.
08:CBC6  16  16   AND #$00FF        ; Retain all eight bits before restoring flags.
08:CBC9  16  16   PLP
```

### 08:CBCA

Finish the material query.

```asm
; Source    M   X   Instruction       Interpretation
08:CBCA   8   8   PLX
08:CBCB   8   8   PLD               ; Restore the original direct page.
08:CBCC   8   8   RTS
```

### 08:D752

Gate contact on the stored slot state.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; Zero raw HP bypasses contact.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; Zero status bypasses contact. The previous submission can leave low bit one set.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795      ; A global inhibition flag skips contact.
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777      ; Either player gate can divert to the alternate target.
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777
08:D76B   8  16   LDX #$09D8
08:D76E   8  16   JSL $08D865       ; Compare with the player using the current rectangle.
08:D772   8  16   BCC $08:D795      ; Missing overlap returns zero.
08:D774   8  16   JMP $D963         ; Successful overlap enters player handling.
```

### 08:D777

Check the alternate contact target.

```asm
; Source    M   X   Instruction       Interpretation
08:D777   8  16   LDA $0CC8
08:D77A   8  16   BEQ $08:D795      ; An empty $0CC8 skips the test.
08:D77C   8  16   LDA $0CF8
08:D77F   8  16   BNE $08:D795
08:D781   8  16   LDX #$0CC8
08:D784   8  16   JSL $08D865       ; Use $0CC8 as the second candidate.
08:D788   8  16   BCC $08:D795
08:D78A   8  16   LDA $0CD2
08:D78D   8  16   BEQ $08:D792      ; Choose its response by the candidate ID.
08:D78F   8  16   JMP $DA72
```

### 08:D795

Return a contact miss.

```asm
; Source    M   X   Instruction       Interpretation
08:D795   8  16   SEP #$10
08:D797   8   8   LDA #$00          ; Return zero with byte indexes.
08:D799   8   8   RTL
```

### 08:D79A

Test incoming weapon slots.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F          ; Mask the HP high bit here, after contact.
08:D7A0   8  16   STA $27
08:D7A2   8  16   BEQ $08:D7D0
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; Suppress weapon processing on nonzero +$30.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; Require nonzero status.
08:D7AC   8  16   LDX #$10D8        ; Start at the first player weapon slot.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4
08:D7BB   8  16   JSL $08D865       ; Test rectangles.
08:D7BF   8  16   BCC $08:D7C4
08:D7C1   8  16   JMP $DA9B         ; On overlap continue through the response lookup.
```

### 08:D7C4

Advance the weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; Increment by $40.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318
08:D7CE  16  16   BCC $08:D7AF      ; Stop below the separate projectile pool.
```

### 08:E0F0

Prepare the independent burst effect.

```asm
; Source    M   X   Instruction       Interpretation
08:E0F0   8   8   PHP
08:E0F1   8   8   LDA #$23
08:E0F3   8   8   JSL $00851E       ; Issue a notification.
08:E0F7   8   8   REP #$20
08:E0F9  16   8   LDA $05
08:E0FB  16   8   STA $0000         ; Copy projectile X.
08:E0FE  16   8   LDA $08
08:E100  16   8   STA $0002         ; Copy projectile Y.
08:E103  16   8   LDA #$0508
08:E106  16   8   STA $0004         ; The low byte supplies sheet eight and the high byte supplies subtype five.
08:E109  16   8   BRA $08:E0BF      ; Transfer to the common effect allocator.
```

### 08:E0BF

Attempt a type one ID two effect.

```asm
; Source    M   X   Instruction       Interpretation
08:E0BF  16   8   REP #$10
08:E0C1  16  16   SEP #$20
08:E0C3   8  16   JSL $00DA97       ; Allocate a scene slot.
08:E0C7   8  16   BNE $08:E0EE      ; Skip all effect writes on failure. The projectile countdown is already armed.
08:E0C9   8  16   INC $0000,X
08:E0CC   8  16   LDA #$02
08:E0CE   8  16   STA $000A,X       ; Assign scene ID two.
08:E0D1   8  16   LDA $0004
08:E0D4   8  16   STA $0016,X       ; Write sheet eight.
08:E0D7   8  16   LDA $0005
08:E0DA   8  16   STA $000B,X       ; Write subtype five.
08:E0DD   8  16   STZ $0018,X
08:E0E0   8  16   REP #$20
08:E0E2  16  16   LDA $0000
08:E0E5  16  16   STA $0005,X       ; Copy integer X.
08:E0E8  16  16   LDA $0002
08:E0EB  16  16   STA $0008,X       ; Copy integer Y.
08:E0EE  16  16   PLP               ; Restore original status. The failure edge enters with byte A.
```

### 00:DB67

Release the projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear the header word.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E           ; Clear the status word.
00:DB6F  16   8   STZ $2C           ; Clear +$2C and +$2D, leaving the fractional position bytes untouched.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 80:FD27

Encounter body ID $29 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD27   8   8   JSL $07D762       ; Invoke the Sea Canthller controller.
80:FD2B   8   8   RTS
```

### 07:D762

Select the encounter lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
07:D762   8   8   LDX $01
07:D764   8   8   JMP ($D767,X)     ; Offset zero enters setup.
```

### 07:D76D

Select the setup step.

```asm
; Source    M   X   Instruction       Interpretation
07:D76D   8   8   LDX $02
07:D76F   8   8   JMP ($D772,X)     ; A later startup block performs the part allocations.
```

### 08:DA9B

Resolve a weapon response using the projectile row.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30         ; Preserve the attacking slot index.
08:DAA0  16  16   LDA $000A,X
08:DAA3  16  16   AND #$00FF
08:DAA6  16  16   STA $0000
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X
08:DAB2  16  16   LDA $28           ; Read the receiver response class.
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Class three selects word $0124 at $06:F3AA.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the attacking weapon ID.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Read the response from $06:F4C8 plus weapon ID.
08:DAD7   8  16   BPL $08:DAE7      ; A nonnegative entry takes the numerical damage branch.
08:DAD9   8  16   STX $0000
08:DADC   8  16   AND #$7F
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; Negative entries select a special handler.
08:DAE2   8  16   LDX $0000
```

### 08:DAE7

Subtract numerical weapon damage.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE7   8  16   BNE $08:DAEC
08:DAE9   8  16   STZ $0004         ; A zero table result marks a zero return.
08:DAEC   8  16   LDA $1F2F
08:DAEF   8  16   CMP #$19
08:DAF1   8  16   BEQ $08:DAF7
08:DAF3   8  16   CMP #$1A
08:DAF5   8  16   BNE $08:DAFD
08:DAF7   8  16   LDA #$34
08:DAF9   8  16   JSL $00851E
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the damage value from the masked HP.
08:DB05   8  16   BMI $08:DB28      ; A negative result selects the lethal branch.
08:DB07   8  16   BEQ $08:DB28      ; Zero is lethal too.
08:DB09   8  16   STA $27           ; Save reduced HP on the surviving path.
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X
08:DB16   8  16   STZ $0002,X
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34
08:DB23   8  16   INC $0030,X
08:DB26   8  16   BRA $08:DB34
```

### 08:DB28

Prepare a negative return on lethal damage.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Clear HP.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004         ; Store $FF for the return.
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Set the raw HP high bit on the common path. A lethal numerical hit can therefore leave $80, nonzero for the later raw contact test.
08:DB38   8  16   LDA #$00
08:DB3A   8  16   STA $1F2D
08:DB3D   8  16   LDY $001A,X
08:DB40   8  16   BEQ $08:DB4B      ; Zero incoming horizontal velocity falls back to relative position.
08:DB42   8  16   BPL $08:DB54
08:DB44   8  16   LDA #$40
08:DB46   8  16   STA $1F2D
08:DB49   8  16   BRA $08:DB54
```

### 08:DB4B

Choose the fallback side.

```asm
; Source    M   X   Instruction       Interpretation
08:DB4B   8  16   LDY $0005,X
08:DB4E   8  16   CPY $05
08:DB50   8  16   BCC $08:DB54      ; Compare incoming and receiving integer X.
08:DB52   8  16   BRA $08:DB44
```

### 08:DB54

Return the saved weapon outcome to flight.

```asm
; Source    M   X   Instruction       Interpretation
08:DB54   8  16   LDA $0004         ; Preserve the byte encoding of the result.
08:DB57   8  16   PHA
08:DB58   8  16   LDA $0005
08:DB5B   8  16   PHA
08:DB5C   8  16   PHX
08:DB5D   8  16   JSL $08E191
08:DB61   8  16   PLX
08:DB62   8  16   REP #$20
08:DB64  16  16   LDA $0000
08:DB67  16  16   STA $0033,X
08:DB6A  16  16   LDA $0002
08:DB6D  16  16   STA $0035,X
08:DB70  16  16   SEP #$30          ; Restore byte A and indexes.
08:DB72   8   8   PLA
08:DB73   8   8   BEQ $08:DB77
08:DB75   8   8   SEP #$40
08:DB77   8   8   PLA               ; The final pull sets N and Z for the caller.
08:DB78   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-actor-sea-canthller.md`
- `docs/enemies/native/review/X2-SeaCanthller.md`
- `docs/parity/native-code/x2/x2-service-08cb60.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthller.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerPart.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerProjectile.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerProjectileMotion.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Tests/SeaCanthllerProjectileTests.cs`
- `XSharp.Tests/Fixtures/Enemies/sea-canthller-projectiles.csv`
- `XSharp.LevelSandbox/Assets/Levels/X2/03.xlevel`

## Open questions

- The arithmetic replay reads ID 18 rows only, keeps the initial 24-bit coordinates and signed 8.8 speeds, negates CSV vertical speed for the upward-positive register, then applies each update without resetting to recorded values. The replay counted four horizontal snaps with live adjustment and four vertical overshoots. No active adjustment reached exactly -256. Starting at -252 should integrate -256 and retain adjustment four, then integrate -260 and store -256. No game, managed suite, pose decoder or combat replay was run.
- LaunchBubble and X2ActorDispatcher capture Route.Velocity by value at creation. The native projectile reads it via +$37 on setup. The ordering agrees if velocity stays unchanged between those operations. Compare a direction change there and verify the first visible update before diagnosing a divergence.
- SeaCanthllerProjectile.OnThink advances the bubble animation before its local contact check. The native contact and weapon branches can skip that advance. Compare a successful hit with a one-tick pose timer, and compare active and previously invisible shots entering the burst. The managed burst latches Visible, while native contact checks the raw status and HP bytes plus global gates. Runtime effect, special weapon reactions and actual queue pressure remain unverified.
