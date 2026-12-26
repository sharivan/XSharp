# X2 — Magna Quartz projectile timing, terrain rebounds and short-lived trail

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. ID $24 belongs to the eight-slot $FA37 projectile pool. The mobile Magna Quartz actor $4C creates subtype zero on movement timer expiry. Setup counts toward a stationary delay. Visit 21 computes the shot vector and visit 22 first moves. Each flight visit requests a trail before moving, resolves terrain, gives vertical contact priority and retires on the fourth qualifying contact. The ordinary projectile pass precedes its actor producer and the small-object pass follows both. Thus an ordinary new shot waits for the next projectile pass while a trail can run later in the same scheduler invocation.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Shot D | +$00 | 1 | Active header low byte. Allocation checks two bytes. | `80:D162`, `00:DB69` |
| Shot D | +$01 | 1 | Mode offset zero, two or four. | `29:C962`, `29:C96F`, `29:C9AE` |
| Shot D | +$04 | 3 | Fixed-point X with retained low fraction. | `00:D9B2`, `29:91FA` |
| Shot D | +$07 | 3 | Fixed-point Y with retained low fraction. | `00:D9C8`, `29:9203` |
| Shot D | +$0A | 1 | Projectile ID $24. | `80:D1BA`, `29:91B9` |
| Shot D | +$0B | 1 | Subtype offset zero. | `29:C95B`, `29:91BC` |
| Shot D | +$0E | 1 | Submission flags including prior visibility. | `80:D1B8`, `08:D758`, `00:D882` |
| Shot D | +$11 | 1 | Attribute byte. | `29:91C1`, `29:C97F`, `29:C9DC` |
| Shot D | +$12 | 1 | Presentation list offset zero. | `29:C987`, `00:D886` |
| Shot D | +$13 | 1 | Clock duration. | `08:C6C7`, `08:C677` |
| Shot D | +$14 | 2 | Current clock pointer. | `08:C6C1`, `08:C681` |
| Shot D | +$16 | 1 | Family $63. | `29:C99C`, `08:C697` |
| Shot D | +$1A | 2 | Horizontal speed in 1/256 pixel units. | `29:CA5B`, `29:CA14`, `00:D9B4` |
| Shot D | +$1C | 2 | Upward speed in the same units. | `29:CA64`, `29:C9FC`, `00:D9CA` |
| Shot D | +$20 | 2 | Bank-$06 contact and terrain descriptor. | `29:C996`, `08:CD62` |
| Shot D | +$22 | 2 | Previous integer X. | `80:D1AE`, `08:CE51` |
| Shot D | +$24 | 2 | Previous integer Y. | `80:D1B2`, `08:CD8F` |
| Shot D | +$26 | 1 | Contact value two before reduction. | `29:C98B`, `08:D963` |
| Shot D | +$27 | 1 | Nonzero contact gate initialized to two. | `29:C98D`, `08:D754` |
| Shot D | +$29 | 2 | Signed X and Y probe offsets. | `08:CE73`, `08:CE78` |
| Shot D | +$2B | 1 | Right one, left two, floor four, ceiling eight. | `08:CD73`, `29:C9EE`, `29:CA06` |
| Shot D | +$2F | 1 | Nonzero suppresses additional floor reach. No local initialization identified. | `08:CDEF`, `08:D265` |
| Shot D | +$37 | 1 | Launch countdown. | `29:C9A6`, `29:C9A8` |
| Shot D | +$38 | 1 | Inherited direction. | `29:920A`, `29:CA34` |
| Shot D | +$39 | 1 | Response budget. | `29:C9B4`, `29:CA00`, `29:CA18` |
| Actor D | +$33 | 1 | Direction for position and launch. | `29:91C7`, `29:9208` |
| Actor D | +$39 | 2 | Word movement timer reused for a byte wait. | `29:90B4`, `29:90BF` |
| Small D | +$1C | 1 | Trail lifetime. | `02:E92D`, `02:E92F` |
| Small D | +$12 | 1 | List offset incremented by two on even visits. | `02:E91F`, `02:E93E` |
| Global | $09CC | 1 | Logic parity. | `29:9084`, `02:E937` |
| Data bank $06 | $D6A9 | 32 | Sixteen signed displacement pairs. | `29:91CC`, `29:91DF` |
| Data bank $06 | $E177 | 10 | Zero center offsets, contact half-size two, terrain radii four and side inset three. | `29:C993`, `08:CE5B`, `08:CE6A` |
| Cx4 | $7F80 | 3 | Scaled direction. | `29:CA3D`, `29:CA48` |
| Cx4 | $7F83 | 3 | Magnitude $0400. | `29:CA43`, `29:CA4B` |
| Cx4 | $7F86 | 2 | First component. | `29:CA58` |
| Cx4 | $7F89 | 2 | Second component before negation. | `29:CA5D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA7F` | `4C FB` | `80` | `80:FB4C` | `80:D1BE` | Projectile $24. Indexed word at byte offset $48. |
| `29:C960` | `62 C9` | `29` | `29:C962` | `29:C95D` | Explicit subtype zero. Indexed word at byte offset $00. |
| `29:C967` | `6D C9` | `29` | `29:C96D` | `29:C964` | Setup. Indexed word at byte offset $00. |
| `29:C969` | `A8 C9` | `29` | `29:C9A8` | `29:C964` | Delay. Indexed word at byte offset $02. |
| `29:C96B` | `CD C9` | `29` | `29:C9CD` | `29:C964` | Flight. Indexed word at byte offset $04. |
| `80:FC26` | `D6 FD` | `80` | `80:FDD6` | `80:D225` | Type 3 $4C producer. Indexed word at byte offset $98. |
| `29:8FCA` | `F4 8F` | `29` | `29:8FF4` | `29:8FC5` | Active producer. Indexed word at byte offset $02. |
| `29:9016` | `6B 90` | `29` | `29:906B` | `29:8FFA` | Repeated motion and wait. Indexed word at byte offset $02. |
| `29:9070` | `76 90` | `29` | `29:9076` | `29:906D` | First move. Indexed word at byte offset $00. |
| `29:9072` | `80 90` | `29` | `29:9080` | `29:906D` | Later movement. Indexed word at byte offset $02. |
| `29:9074` | `CA 90` | `29` | `29:90CA` | `29:906D` | Wait. Indexed word at byte offset $04. |
| `80:F6C7` | `F9 F7` | `80` | `80:F7F9` | `80:D01C` | Small $3A. Indexed word at byte offset $74. |
| `02:E8B0` | `FC E8` | `02` | `02:E8FC` | `02:E8AB` | Projectile trail. Indexed word at byte offset $02. |
| `02:E901` | `05 E9` | `02` | `02:E905` | `02:E8FE` | Initialize. Indexed word at byte offset $00. |
| `02:E903` | `2F E9` | `02` | `02:E92F` | `02:E8FE` | Countdown. Indexed word at byte offset $02. |
| `00:D88F` | `B0 D8` | `00` | `00:D8B0` | `00:D88C` | Projectile list. Indexed word at byte offset $00. |
| `00:D893` | `DA D8` | `00` | `00:D8DA` | `00:D88C` | First even trail request. Indexed word at byte offset $04. |
| `00:D895` | `EF D8` | `00` | `00:D8EF` | `00:D88C` | Second even trail request. Indexed word at byte offset $06. |
| `08:CF73` | `7D CF` | `08` | `08:CF7D` | `08:CECC` | Side material $3B. Indexed word at byte offset $76. |
| `08:D0BA` | `DC D0` | `08` | `08:D0DC` | `08:D02B` | Ceiling material $3B. Indexed word at byte offset $76. |
| `08:D220` | `42 D2` | `08` | `08:D242` | `08:D18E` | Floor material $3B. Indexed word at byte offset $76. |
| `08:D218` | `65 D5` | `08` | `08:D565` | `08:D18E` | Floor material $37. Indexed word at byte offset $6E. |
| `80:CED0` | `7C D1` | `80` | `80:D17C` | `80:CECF` | Otherwise enter the restricted pass. |
| `80:CED5` | `5A D1` | `80` | `80:D15A` | `80:CED4` | Visit the $1318 pool first. |
| `80:CEEA` | `E3 D1` | `80` | `80:D1E3` | `80:CEE9` | Otherwise use restricted processing. |
| `80:CEEF` | `C1 D1` | `80` | `80:D1C1` | `80:CEEE` | A projectile created by $4C here missed the earlier pass. |
| `80:CF35` | `2D D0` | `80` | `80:D02D` | `80:CF34` | Otherwise restrict small slots. |
| `80:CF3A` | `08 D0` | `80` | `80:D008` | `80:CF39` | An earlier successful trail request can already be visible to this pass. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Save position and dispatch the projectile. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | A negative header dispatches after the position snapshot. |
| `80:D194` | `59 D8 00` | encoded | `00:D859` | `80:D193` | Refresh presentation without motion. |
| `80:FB4D` | `5B C9 29` | encoded | `29:C95B` | `80:FB4C` | Call the complete bank-$29 address for this pool entry. |
| `29:C9A1` | `90 C6 08` | encoded | `08:C690` | `29:C9A0` | Initialize sequence four. |
| `29:C9B7` | `32 CA` | `29` | `29:CA32` | `29:C9B6` | Build velocity from the stored direction, without sampling the player again. |
| `29:C9BC` | `90 C6 08` | encoded | `08:C690` | `29:C9BB` | Install sequence five. |
| `29:C9C2` | `1E 85 00` | encoded | `00:851E` | `29:C9C1` | Send one cue request on transition. |
| `29:C9C6` | `73 C6 08` | encoded | `08:C673` | `29:C9C5` | The clock advances even on each setup visit. |
| `29:C9CA` | `59 D8 00` | encoded | `00:D859` | `29:C9C9` | Submit without the flight cull or player-contact check. |
| `29:C9E2` | `0F 92` | `29` | `29:920F` | `29:C9E1` | Attempt ID $3A at the old integer position. The caller ignores allocation failure. |
| `29:C9E7` | `AF D9 00` | encoded | `00:D9AF` | `29:C9E6` | Apply the saved velocity once. |
| `29:C9EB` | `5E CD 08` | encoded | `08:CD5E` | `29:C9EA` | Resolve terrain after integration. |
| `29:CA1D` | `52 D7 08` | encoded | `08:D752` | `29:CA1C` | Check player or alternate recipient. No result branch consumes the shot here. |
| `29:CA21` | `73 C6 08` | encoded | `08:C673` | `29:CA20` | Tick after contact. |
| `29:CA25` | `13 D8 00` | encoded | `00:D813` | `29:CA24` | Use the wider lifetime rectangle. |
| `29:CA2B` | `59 D8 00` | encoded | `00:D859` | `29:CA2A` | Tail-call the tighter presentation window. |
| `29:CA2F` | `67 DB 00` | encoded | `00:DB67` | `29:CA2E` | Direct projectile cleanup without looking up an owner or stage marker. |
| `29:CA53` | `83 26 7E` | encoded | `7E:2683` | `29:CA52` | Send Cx4 command $10 with A equal to two. |
| `80:FDD7` | `C3 8F 29` | encoded | `29:8FC3` | `80:FDD6` | Enter the mobile actor in this encounter. |
| `29:9081` | `AF D9 00` | encoded | `00:D9AF` | `29:9080` | Integrate the producer before the request. |
| `29:90A0` | `0F 92` | `29` | `29:920F` | `29:909F` | This separate request uses small subtype zero. |
| `29:90BB` | `AB 91` | `29` | `29:91AB` | `29:90BA` | Try one projectile. |
| `29:90C6` | `73 C6 08` | encoded | `08:C673` | `29:90C5` | Clock the producer. |
| `29:91AF` | `1C DB 00` | encoded | `00:DB1C` | `29:91AE` | The allocator returns byte A and wide indexes. |
| `29:9213` | `97 DA 00` | encoded | `00:DA97` | `29:9212` | Attempt a free 32-byte slot. |
| `80:F7FA` | `A9 E8 02` | encoded | `02:E8A9` | `80:F7F9` | Enter its subtype directory. |
| `02:E928` | `90 C6 08` | encoded | `08:C690` | `02:E927` | Install family $63 sequence five once. |
| `02:E934` | `5C DB 00` | encoded | `00:DB5C` | `02:E933` | Free when zero, before testing parity. |
| `02:E943` | `59 D8 00` | encoded | `00:D859` | `02:E942` | Submit using the updated list offset. |
| `08:CD76` | `4C CE` | `08` | `08:CE4C` | `08:CD75` | Resolve X first. |
| `08:CD79` | `8D CD` | `08` | `08:CD8D` | `08:CD78` | Then resolve Y against the corrected center. |
| `08:CE7B` | `B5 CE` | `08` | `08:CEB5` | `08:CE7A` | Probe center first. |
| `08:CDAF` | `0E D0` | `08` | `08:D00E` | `08:CDAE` | Probe center. |
| `08:CE13` | `4E D1` | `08` | `08:D14E` | `08:CE12` | Test center first. |
| `08:CBB3` | `3C CC` | `08` | `08:CC3C` | `08:CBB2` | Resolve the foreground layout index. |
| `08:CEB6` | `6F CB` | `08` | `08:CB6F` | `08:CEB5` | Read the sampled terrain. |
| `08:CEE4` | `A8 CE` | `08` | `08:CEA8` | `08:CEE3` | Apply any deferred position correction. |
| `08:D015` | `6F CB` | `08` | `08:CB6F` | `08:D014` | Read material. |
| `08:D041` | `A8 CE` | `08` | `08:CEA8` | `08:D040` | Apply optional writeback and return. |
| `08:D15B` | `6F CB` | `08` | `08:CB6F` | `08:D15A` | Sample the lower point. |
| `08:D19F` | `A8 CE` | `08` | `08:CEA8` | `08:D19E` | Apply any deferred writeback. |
| `08:D1A7` | `A8 CE` | `08` | `08:CEA8` | `08:D1A6` | Resolve optional writeback. |
| `08:D566` | `42 D2` | `08` | `08:D242` | `08:D565` | Apply the ordinary floor correction. |
| `08:D582` | `4C CE` | `08` | `08:CE4C` | `08:D581` | Re-enter the horizontal service, which returns word widths. |
| `08:D76F` | `65 D8 08` | encoded | `08:D865` | `08:D76E` | Overlap with player record $09D8. |
| `08:D775` | `63 D9` | `08` | `08:D963` | `08:D774` | Otherwise handle player damage. |
| `08:D785` | `65 D8 08` | encoded | `08:D865` | `08:D784` | Test alternate overlap. |
| `08:D790` | `72 DA` | `08` | `08:DA72` | `08:D78F` | Transfer to alternate handler. |
| `08:D793` | `28 DA` | `08` | `08:DA28` | `08:D792` | Alternate ID zero. |
| `08:D9CD` | `15 DA` | `08` | `08:DA15` | `08:D9CC` | Reduce contact damage. |
| `08:D9DD` | `49 85 00` | encoded | `00:8549` | `08:D9DC` | Request the selected cue. |
| `29:C994` | `77 E1` | `06` | `06:E177` | `29:C993` | Immediate descriptor address stored at +$20, read with the normal data bank $06. |
| `2F:A129` | `9E BC 2F` | encoded | `2F:BC9E` | `08:C6A5` | Family $63 pointer from the word read plus the bank byte at $08:C6AD. |
| `2A:CFDE` | `1C DB 00` | encoded | `00:DB1C` | `2A:CFDD` | The conditional creator uses the usual $1318..$1517 pool. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CECA

Choose the projectile pass before the actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CECA   8   8   LDA $1F26
80:CECD   8   8   BEQ $80:CED4      ; Zero $1F26 selects ordinary processing.
80:CECF   8   8   JSR $D17C         ; Otherwise enter the restricted pass.
80:CED2   8   8   BRA $80:CED7      ; Rejoin after it.
```

### 80:CED4

Ordinary projectile pass and intervening scheduler test.

```asm
; Source    M   X   Instruction       Interpretation
80:CED4   8   8   JSR $D15A         ; Visit the $1318 pool first.
80:CED7   8   8   LDX $1F28
80:CEDA   8   8   BEQ $80:CEE1      ; Branch around the other restricted service.
80:CEDC   8   8   JSR $CFC3
80:CEDF   8   8   BRA $80:CEE4      ; Rejoin before actors.
```

### 80:CEE1

Select the type 3 pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEE1   8   8   JSR $CFA1
80:CEE4   8   8   LDA $1F27
80:CEE7   8   8   BEQ $80:CEEE      ; Zero $1F27 permits the ordinary producer.
80:CEE9   8   8   JSR $D1E3         ; Otherwise use restricted processing.
80:CEEC   8   8   BRA $80:CEF1      ; Skip the normal call.
```

### 80:CEEE

Actor pass after projectiles.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE   8   8   JSR $D1C1         ; A projectile created by $4C here missed the earlier pass.
```

### 80:CF2F

Later small-object test.

```asm
; Source    M   X   Instruction       Interpretation
80:CF2F   8   8   LDX $1F29
80:CF32   8   8   BEQ $80:CF39      ; Zero $1F29 permits normal trail updates.
80:CF34   8   8   JSR $D02D         ; Otherwise restrict small slots.
80:CF37   8   8   BRA $80:CF3C      ; Rejoin afterward.
```

### 80:CF39

Small pass after actors.

```asm
; Source    M   X   Instruction       Interpretation
80:CF39   8   8   JSR $D008         ; An earlier successful trail request can already be visible to this pass.
```

### 80:D15A

Normal projectile scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; Begin at $1318.
80:D15F  16   8   TCD               ; Set D to the slot.
80:D160  16   8   SEP #$30          ; Normalize to byte widths.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Skip inactive low header.
80:D166   8   8   JSR $D1AA         ; Save position and dispatch the projectile.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; A restriction change can redirect the remaining slots.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Add $40.
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F      ; End before $1518, eight possible records.
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restricted projectile scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Skip unused records.
80:D188   8   8   BPL $80:D18F      ; Status one skips the controller and can only submit.
80:D18A   8   8   JSR $D1B4         ; A negative header dispatches after the position snapshot.
80:D18D   8   8   BRA $80:D197      ; Continue after submission path.
```

### 80:D18F

Restricted presentation and loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Require bit seven from the preceding submission.
80:D193   8   8   JSL $00D859       ; Refresh presentation without motion.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; A zero restriction flag rejoins the normal loop.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181      ; Same stride and end.
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Projectile directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Store integer X before movement.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Store integer Y before movement.
80:D1B4  16   8   SEP #$20          ; The restricted path can enter here.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear bit seven but preserve low status.
80:D1BA   8   8   LDA $0A           ; Local ID only.
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; $FA37 plus twice $24 selects the word at $80:FA7F.
```

### 80:FB4C

Projectile $24 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB4C   8   8   JSL $29C95B       ; Call the complete bank-$29 address for this pool entry.
80:FB50   8   8   RTS               ; Return to the saved slot-loop address.
```

### 29:C95B

Subtype dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:C95B   8   8   LDX $0B           ; Use +$0B unchanged as a byte offset.
29:C95D   8   8   JMP ($C960,X)     ; Only one word precedes the next routine. Both identified store sequences write zero.
```

### 29:C962

Mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:C962   8   8   LDX $01           ; Read the independent lifecycle offset.
29:C964   8   8   JMP ($C967,X)     ; Three words for zero, two and four.
```

### 29:C96D

Stationary setup, countdown and launch transition.

```asm
; Source    M   X   Instruction       Interpretation
29:C96D   8   8   LDA #$02
29:C96F   8   8   STA $01           ; Select the countdown path for later calls.
29:C971   8   8   LDA $7F8270
29:C975   8   8   STA $18           ; Copy the runtime resource byte.
29:C977   8   8   LDA $11
29:C979   8   8   AND #$C0          ; Retain only the upper two attribute bits.
29:C97B   8   8   ORA $7F8370
29:C97F   8   8   STA $11           ; Merge runtime attributes.
29:C981   8   8   LDA #$70
29:C983   8   8   STA $10           ; Runtime row $70.
29:C985   8   8   LDA #$00
29:C987   8   8   STA $12           ; Use presentation list zero.
29:C989   8   8   LDA #$02
29:C98B   8   8   STA $26           ; Contact value two.
29:C98D   8   8   STA $27           ; Set the contact gate to two.
29:C98F   8   8   STZ $28           ; Clear the receiver row.
29:C991   8   8   REP #$20
29:C993  16   8   LDA #$E177
29:C996  16   8   STA $20           ; Descriptor $06:E177.
29:C998  16   8   SEP #$20
29:C99A   8   8   LDA #$63
29:C99C   8   8   STA $16           ; Family $63.
29:C99E   8   8   LDA #$04
29:C9A0   8   8   JSL $08C690       ; Initialize sequence four.
29:C9A4   8   8   LDA #$14
29:C9A6   8   8   STA $37           ; Seed countdown 20.
29:C9A8   8   8   DEC $37           ; Decrement on setup too.
29:C9AA   8   8   BPL $29:C9C5      ; Zero still waits. Negative on call 21 continues through launch setup.
29:C9AC   8   8   LDA #$04
29:C9AE   8   8   STA $01           ; Start flight on the following dispatch.
29:C9B0   8   8   STZ $37           ; Clear the expired byte.
29:C9B2   8   8   LDA #$04
29:C9B4   8   8   STA $39           ; Set a budget of four terrain responses.
29:C9B6   8   8   JSR $CA32         ; Build velocity from the stored direction, without sampling the player again.
29:C9B9   8   8   LDA #$05
29:C9BB   8   8   JSL $08C690       ; Install sequence five.
29:C9BF   8   8   LDA #$2F
29:C9C1   8   8   JSL $00851E       ; Send one cue request on transition.
29:C9C5   8   8   JSL $08C673       ; The clock advances even on each setup visit.
29:C9C9   8   8   JML $00D859       ; Submit without the flight cull or player-contact check.
```

### 29:C9CD

Request trail before movement and prioritize vertical response.

```asm
; Source    M   X   Instruction       Interpretation
29:C9CD   8   8   LDA #$02
29:C9CF   8   8   STA $0000         ; Subtype two for the small effect.
29:C9D2   8   8   REP #$30
29:C9D4  16  16   STZ $0002         ; Zero both deltas.
29:C9D7  16  16   STZ $0004
29:C9DA  16  16   SEP #$20
29:C9DC   8  16   LDA $11
29:C9DE   8  16   STA $0006         ; Copy attributes into scratch.
29:C9E1   8  16   JSR $920F         ; Attempt ID $3A at the old integer position. The caller ignores allocation failure.
29:C9E4   8  16   SEP #$10          ; Restore byte indexes. The helper restored A8 and X16.
29:C9E6   8   8   JSL $00D9AF       ; Apply the saved velocity once.
29:C9EA   8   8   JSL $08CD5E       ; Resolve terrain after integration.
29:C9EE   8   8   LDA $2B
29:C9F0   8   8   AND #$0C          ; Test vertical masks $04 and $08 together.
29:C9F2   8   8   BEQ $29:CA06      ; Only a zero result permits the wall test.
29:C9F4   8   8   REP #$20
29:C9F6  16   8   LDA $1C
29:C9F8  16   8   EOR #$FFFF
29:C9FB  16   8   INC A
29:C9FC  16   8   STA $1C           ; Negate upward velocity as a word.
29:C9FE  16   8   SEP #$20
29:CA00   8   8   DEC $39           ; Spend one response.
29:CA02   8   8   BEQ $29:CA2E      ; The fourth retires before player contact, clock or submission.
29:CA04   8   8   BRA $29:CA1C      ; A vertical contact skips horizontal inversion even at a corner.
```

### 29:CA06

Wall response, player contact and flight culling.

```asm
; Source    M   X   Instruction       Interpretation
29:CA06   8   8   LDA $2B
29:CA08   8   8   AND #$03          ; Horizontal masks one and two.
29:CA0A   8   8   BEQ $29:CA1C      ; Neither means no budget use.
29:CA0C   8   8   REP #$20
29:CA0E  16   8   LDA $1A
29:CA10  16   8   EOR #$FFFF
29:CA13  16   8   INC A
29:CA14  16   8   STA $1A           ; Reverse the horizontal velocity.
29:CA16  16   8   SEP #$20
29:CA18   8   8   DEC $39           ; Spend one response.
29:CA1A   8   8   BEQ $29:CA2E      ; The fourth goes directly to release.
29:CA1C   8   8   JSL $08D752       ; Check player or alternate recipient. No result branch consumes the shot here.
29:CA20   8   8   JSL $08C673       ; Tick after contact.
29:CA24   8   8   JSL $00D813       ; Use the wider lifetime rectangle.
29:CA28   8   8   BCS $29:CA2E      ; Carry set retires.
29:CA2A   8   8   JML $00D859       ; Tail-call the tighter presentation window.
```

### 29:CA2E

Release.

```asm
; Source    M   X   Instruction       Interpretation
29:CA2E   8   8   JML $00DB67       ; Direct projectile cleanup without looking up an owner or stage marker.
```

### 29:CA32

Vector from heading.

```asm
; Source    M   X   Instruction       Interpretation
29:CA32   8   8   REP #$20
29:CA34  16   8   LDA $38           ; Word load includes adjacent +$39.
29:CA36  16   8   AND #$00FE        ; Mask with $00FE, dropping bit zero and all budget bits.
29:CA39  16   8   ASL A
29:CA3A  16   8   ASL A
29:CA3B  16   8   ASL A
29:CA3C  16   8   ASL A
29:CA3D  16   8   STA $7F80         ; Supply the even direction times sixteen.
29:CA40  16   8   LDA #$0400
29:CA43  16   8   STA $7F83         ; Supply $0400.
29:CA46  16   8   SEP #$20
29:CA48   8   8   STZ $7F82         ; Clear extension bytes for both inputs.
29:CA4B   8   8   STZ $7F85
29:CA4E   8   8   LDA #$02
29:CA50   8   8   LDY #$10
29:CA52   8   8   JSL $7E2683       ; Send Cx4 command $10 with A equal to two.
29:CA56   8   8   REP #$20
29:CA58  16   8   LDA $7F86
29:CA5B  16   8   STA $1A           ; Use the first result word directly for horizontal motion.
29:CA5D  16   8   LDA $7F89
29:CA60  16   8   EOR #$FFFF
29:CA63  16   8   INC A
29:CA64  16   8   STA $1C           ; Negate the second for positive-up motion.
29:CA66  16   8   SEP #$20          ; Restore byte A.
29:CA68   8   8   RTS
```

### 80:D211

Producer type 3 directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20          ; Restore byte A after saving the pre-move position.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; This pool uses $FB8E instead of the projectile directory.
```

### 80:FDD6

Type 3 $4C bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FDD6   8   8   JSL $298FC3       ; Enter the mobile actor in this encounter.
80:FDDA   8   8   RTS
```

### 29:8FC3

Producer lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
29:8FC3   8   8   LDX $01
29:8FC5   8   8   JMP ($8FC8,X)     ; Follow mode two for the active path.
```

### 29:8FF4

Producer action before parent stop test.

```asm
; Source    M   X   Instruction       Interpretation
29:8FF4   8   8   LDA $38
29:8FF6   8   8   TSB $11
29:8FF8   8   8   LDX $02
29:8FFA   8   8   JSR ($9014,X)     ; Action two includes the projectile trigger.
29:8FFD   8   8   LDA $1F53         ; Check the parent signal only after that action.
29:9000   8   8   BEQ $29:9008
29:9002   8   8   LDA #$04
29:9004   8   8   STA $01           ; A nonzero signal schedules shutdown even if this visit already issued a shot.
29:9006   8   8   STZ $02
```

### 29:906B

Producer movement selector.

```asm
; Source    M   X   Instruction       Interpretation
29:906B   8   8   LDX $03
29:906D   8   8   JMP ($9070,X)     ; Step zero starts a one-visit movement. Step two continues movement.
```

### 29:9076

Producer timer and fire attempt.

```asm
; Source    M   X   Instruction       Interpretation
29:9076   8   8   LDA #$04
29:9078   8   8   STA $03
29:907A   8   8   STZ $39
29:907C   8   8   STZ $3A
29:907E   8   8   INC $39           ; Seed the word at one for the first visit.
29:9080   8   8   JSL $00D9AF       ; Integrate the producer before the request.
29:9084   8   8   LDA $09CC
29:9087   8   8   AND #$01
29:9089   8   8   BEQ $29:90B2      ; Even counter skips the producer effect only.
29:908B   8   8   REP #$10
29:908D   8  16   STZ $0000
29:9090   8  16   REP #$20
29:9092  16  16   STZ $0002
29:9095  16  16   STZ $0004
29:9098  16  16   SEP #$20
29:909A   8  16   LDA $11
29:909C   8  16   STA $0006
29:909F   8  16   JSR $920F         ; This separate request uses small subtype zero.
29:90A2   8  16   LDA #$00
29:90A4   8  16   XBA
29:90A5   8  16   LDA $33
29:90A7   8  16   AND #$FE
29:90A9   8  16   TAY
29:90AA   8  16   LDA $D689,Y
29:90AD   8  16   STA $001A,X       ; Producer writes an extra selector after its own small request.
29:90B0   8  16   SEP #$10          ; Return to byte indexes.
29:90B2   8   8   REP #$20
29:90B4  16   8   DEC $39           ; Word timer decrements independently of parity.
29:90B6  16   8   SEP #$20
29:90B8   8   8   BNE $29:90C5      ; Nonzero continues moving without a shot.
29:90BA   8   8   JSR $91AB         ; Try one projectile.
29:90BD   8   8   LDA #$30
29:90BF   8   8   STA $39           ; Set wait to 48 even on failure.
29:90C1   8   8   LDA #$04
29:90C3   8   8   STA $03           ; Step four waits before another move.
29:90C5   8   8   JSL $08C673       ; Clock the producer.
29:90C9   8   8   RTS
```

### 29:91AB

Reserve a projectile from the actor.

```asm
; Source    M   X   Instruction       Interpretation
29:91AB   8   8   PHP               ; Save A8 and X8 status.
29:91AC   8   8   SEP #$20
29:91AE   8   8   JSL $00DB1C       ; The allocator returns byte A and wide indexes.
```

### 29:91B2

Populate the projectile only on success.

```asm
; Source    M   X   Instruction       Interpretation
29:91B2   8  16   BNE $29:920D      ; Z clear skips every child write.
29:91B4   8  16   INC $0000,X       ; Mark the free slot active.
29:91B7   8  16   LDA #$24
29:91B9   8  16   STA $000A,X       ; Assign the pool-specific ID.
29:91BC   8  16   STZ $000B,X       ; Explicitly set subtype zero.
29:91BF   8  16   LDA $11
29:91C1   8  16   STA $0011,X       ; Copy actor attributes.
29:91C4   8  16   LDA #$00
29:91C6   8  16   XBA               ; Clear the hidden high accumulator before transfer to wide Y.
29:91C7   8  16   LDA $33
29:91C9   8  16   AND #$1E          ; Select one of sixteen even displacement pairs.
29:91CB   8  16   TAY
29:91CC   8  16   LDA $D6A9,Y       ; Read X displacement from bank $06.
29:91CF   8  16   STA $0002
29:91D2   8  16   STZ $0003
29:91D5   8  16   BIT $0002
29:91D8   8  16   BPL $29:91DF      ; Sign extend negative X.
29:91DA   8  16   LDA #$FF
29:91DC   8  16   STA $0003
29:91DF   8  16   LDA $D6AA,Y       ; Read adjacent Y displacement.
29:91E2   8  16   STA $0004
29:91E5   8  16   STZ $0005
29:91E8   8  16   BIT $0004
29:91EB   8  16   BPL $29:91F2      ; Sign extend negative Y.
29:91ED   8  16   LDA #$FF
29:91EF   8  16   STA $0005
29:91F2   8  16   REP #$20
29:91F4  16  16   LDA $05
29:91F6  16  16   CLC
29:91F7  16  16   ADC $0002
29:91FA  16  16   STA $0005,X       ; Write actor integer X plus delta.
29:91FD  16  16   LDA $08
29:91FF  16  16   CLC
29:9200  16  16   ADC $0004
29:9203  16  16   STA $0008,X       ; Write actor integer Y plus delta. Neither fractional byte is initialized here.
29:9206  16  16   SEP #$20
29:9208   8  16   LDA $33
29:920A   8  16   STA $0038,X       ; Save full direction before the projectile later masks it.
29:920D   8  16   PLP               ; Restore byte widths.
```

### 29:920E

Reservation return.

```asm
; Source    M   X   Instruction       Interpretation
29:920E   8   8   RTS               ; No owner link is stored on this path.
```

### 00:DB1C

First free projectile allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; Start at $1318.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; Require zero across the two-byte header.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Stride 64.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Stop before $1518.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Return one on exhaustion, with X16.
00:DB35   8  16   RTL
```

### 00:DAFF

Common successful allocator return.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Both allocators branch here with A16 and X16. Force Z and A8 while preserving X16.
00:DB01   8  16   RTL
```

### 2A:CFDA

Conditional entry of a second projectile creator. Representative byte widths.

```asm
; Source    M   X   Instruction       Interpretation
2A:CFDA   8   8   PHP               ; Save the supplied native status. No ordinary entry path is confirmed.
2A:CFDB   8   8   SEP #$20          ; Choose a byte accumulator independently of incoming M.
2A:CFDD   8   8   JSL $00DB1C       ; Call the eight-header allocator. On return A8, X16 and Z indicates success.
```

### 2A:CFE1

Additional candidate code after the $2A:CFDD allocator call.

```asm
; Source    M   X   Instruction       Interpretation
2A:CFE1   8  16   BNE $2A:CFFF      ; Z clear skips writes.
2A:CFE3   8  16   INC $0000,X
2A:CFE6   8  16   LDA #$24
2A:CFE8   8  16   STA $000A,X       ; Also names $24.
2A:CFEB   8  16   STZ $000B,X       ; Subtype zero.
2A:CFEE   8  16   LDA $11
2A:CFF0   8  16   STA $0011,X       ; Copy attributes.
2A:CFF3   8  16   LDA $05
2A:CFF5   8  16   STA $0005,X       ; This alternate sequence writes only the low byte of integer X.
2A:CFF8   8  16   LDA $08
2A:CFFA   8  16   STA $0008,X       ; Likewise Y. No direction store appears.
2A:CFFD   8  16   SEP #$20
2A:CFFF   8  16   PLP               ; Restore unknown original status. An inbound call to this sequence was not established.
```

### 2A:D000

Return after the restored P. The opcode has the same length for all four width combinations.

```asm
; Source    M   X   Instruction       Interpretation
2A:D000   8   8   RTS               ; RTS with P restored by the preceding PLP. A caller would need a near return on the stack.
```

### 29:920F

Shared small-effect builder.

```asm
; Source    M   X   Instruction       Interpretation
29:920F   8  16   PHP
29:9210   8  16   SEP #$20
29:9212   8  16   JSL $00DA97       ; Attempt a free 32-byte slot.
29:9216   8  16   BNE $29:9248      ; Failure jumps to status restore and skips the writes.
29:9218   8  16   INC $0000,X
29:921B   8  16   LDA #$3A
29:921D   8  16   STA $000A,X       ; Set small ID $3A.
29:9220   8  16   LDA $0000
29:9223   8  16   STA $000B,X       ; Copy subtype two from this projectile.
29:9226   8  16   LDA $0006
29:9229   8  16   STA $0011,X       ; Copy saved attributes.
29:922C   8  16   REP #$20
29:922E  16  16   LDA $0002
29:9231  16  16   BIT $10           ; Attribute bit six selects the sign of the zero horizontal offset.
29:9233  16  16   BVC $29:9239
29:9235  16  16   EOR #$FFFF
29:9238  16  16   INC A
29:9239  16  16   CLC
29:923A  16  16   ADC $05
29:923C  16  16   STA $0005,X       ; Store the old integer X.
29:923F  16  16   LDA $08
29:9241  16  16   CLC
29:9242  16  16   ADC $0004
29:9245  16  16   STA $0008,X       ; Store the old integer Y.
29:9248  16  16   PLP               ; Success reaches PLP with A16 and failure with A8. Both return A8 and X16 here.
```

### 29:9249

Small builder return.

```asm
; Source    M   X   Instruction       Interpretation
29:9249   8  16   RTS               ; The flight caller narrows indexes immediately.
```

### 00:DA97

First free small slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30
00:DA99  16  16   LDX #$1818        ; Begin at $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Test the full header.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Stride 32.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Forty records ending before $1D18.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; On failure leave the end pointer in X. This projectile does not use it.
00:DAB0   8  16   RTL
```

### 80:D008

Small dispatch after actors.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818
80:D00D  16   8   TCD               ; Set D to the small record.
80:D00E  16   8   SEP #$30
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip inactive.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Word table $F653 indexed by twice the small ID.
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020
80:D025  16   8   CMP #$1D18
80:D028  16   8   BCC $80:D00D      ; Advance by 32 through forty slots.
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:F7F9

Small $3A bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F7F9   8   8   JSL $02E8A9       ; Enter its subtype directory.
80:F7FD   8   8   RTS
```

### 02:E8A9

Small subtype.

```asm
; Source    M   X   Instruction       Interpretation
02:E8A9   8   8   LDX $0B
02:E8AB   8   8   JMP ($E8AE,X)     ; Projectile trail uses byte offset two.
```

### 02:E8FC

Trail lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
02:E8FC   8   8   LDX $01
02:E8FE   8   8   JMP ($E901,X)     ; Setup and countdown entries.
```

### 02:E905

Trail lasts three eligible visits and releases on the fourth.

```asm
; Source    M   X   Instruction       Interpretation
02:E905   8   8   LDA #$02
02:E907   8   8   STA $01           ; Set continuation mode.
02:E909   8   8   LDA $7F8270
02:E90D   8   8   STA $18
02:E90F   8   8   LDA $11
02:E911   8   8   AND #$C0          ; Keep upper attribute bits.
02:E913   8   8   ORA $7F8370
02:E917   8   8   STA $11
02:E919   8   8   LDA #$70
02:E91B   8   8   STA $10
02:E91D   8   8   LDA #$02
02:E91F   8   8   STA $12           ; Initialize list offset two.
02:E921   8   8   LDA #$63
02:E923   8   8   STA $16
02:E925   8   8   LDA #$05
02:E927   8   8   JSL $08C690       ; Install family $63 sequence five once.
02:E92B   8   8   LDA #$04
02:E92D   8   8   STA $1C           ; Seed four.
02:E92F   8   8   DEC $1C           ; Decrement immediately.
02:E931   8   8   BNE $02:E937      ; Only nonzero survivors test parity.
02:E933   8   8   JML $00DB5C       ; Free when zero, before testing parity.
```

### 02:E937

Trail parity.

```asm
; Source    M   X   Instruction       Interpretation
02:E937   8   8   LDA $09CC
02:E93A   8   8   AND #$01
02:E93C   8   8   BNE $02:E946      ; Odd counter skips submission without extending lifetime.
02:E93E   8   8   INC $12           ; Even counter advances the list selector by two before submission.
02:E940   8   8   INC $12
02:E942   8   8   JML $00D859       ; Submit using the updated list offset.
```

### 02:E946

Odd trail return.

```asm
; Source    M   X   Instruction       Interpretation
02:E946   8   8   RTL               ; No separate clock advance in this controller.
```

### 00:DB5C

Small cleanup.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear header.
00:DB60  16   8   STZ $02           ; Clear action pair.
00:DB62  16   8   STZ $0E           ; Clear status and record flags.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 00:DB67

Projectile cleanup.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear active and phase.
00:DB6B  16   8   STZ $02           ; Clear secondary state.
00:DB6D  16   8   STZ $0E           ; Clear status and flags.
00:DB6F  16   8   STZ $2C           ; Clear +$2C word too. Position fractions and direction survive this local service.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 00:D9AF

Fixed-point flight integration.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP
00:D9B0   8   8   REP #$21          ; Widen A and clear carry.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Add signed X velocity to the lower position word.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Include sign and carry in the high byte.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract upward velocity from Y.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Propagate sign and borrow to the third byte.
00:D9E1   8   8   PLP               ; Restore caller widths.
```

### 00:D9E2

Integration return.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; A8 and X8 on this path.
```

### 00:D813

Flight lifetime test.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180        ; Require unsigned relative X plus 64 below 384.
00:D822  16   8   BCS $00:D831      ; X rejection returns with carry already set.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Otherwise unsigned relative Y plus 64 must be below 352.
00:D831  16   8   SEP #$20          ; Narrow A without changing carry.
00:D833   8   8   RTL
```

### 00:D859

Presentation test.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Require unsigned relative X plus 32 below 320.
00:D868  16   8   BCS $00:D879      ; Reject on equality or above.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Require relative Y plus 16 below 256.
00:D877  16   8   BCC $00:D87E      ; Branch with word A still selected.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Outside clears the presentation byte without releasing.
00:D87D   8   8   RTL
```

### 00:D87E

Presentation queue selection.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20          ; Narrow A after the accepted word comparison.
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Set status $81 before list capacity is tested.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Use the list selector.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Offset zero for this projectile, later offsets for its trail.
```

### 00:D8B0

Projectile list.

```asm
; Source    M   X   Instruction       Interpretation
00:D8B0   8   8   LDA $00E9
00:D8B3   8   8   CMP #$20
00:D8B5   8   8   BCS $00:D8C4      ; No append when the count reaches 32.
00:D8B7   8   8   ASL A
00:D8B8   8   8   TAX
00:D8B9   8   8   REP #$20
00:D8BB  16   8   TDC
00:D8BC  16   8   STA $0740,X       ; Store D at a word stride.
00:D8BF  16   8   SEP #$20
00:D8C1   8   8   INC $00E9         ; Advance the list count.
00:D8C4   8   8   RTL
```

### 00:D8DA

First even trail list.

```asm
; Source    M   X   Instruction       Interpretation
00:D8DA   8   8   LDA $00EB
00:D8DD   8   8   CMP #$20
00:D8DF   8   8   BCS $00:D8EE
00:D8E1   8   8   ASL A
00:D8E2   8   8   TAX
00:D8E3   8   8   REP #$20          ; Store D if the list has room.
00:D8E5  16   8   TDC
00:D8E6  16   8   STA $07C0,X
00:D8E9  16   8   SEP #$20
00:D8EB   8   8   INC $00EB
00:D8EE   8   8   RTL
```

### 00:D8EF

Second even trail list.

```asm
; Source    M   X   Instruction       Interpretation
00:D8EF   8   8   LDA $00EC
00:D8F2   8   8   CMP #$20
00:D8F4   8   8   BCS $00:D903
00:D8F6   8   8   ASL A
00:D8F7   8   8   TAX
00:D8F8   8   8   REP #$20          ; Store D if the list has room.
00:D8FA  16   8   TDC
00:D8FB  16   8   STA $0800,X
00:D8FE  16   8   SEP #$20
00:D900   8   8   INC $00EC
00:D903   8   8   RTL
```

### 00:CE41

Command stubs copied on startup.

```asm
; Source    M   X   Instruction       Interpretation
00:CE41   8   8   REP #$10
00:CE43   8  16   LDX #$014E        ; Copy with byte A, from offset $014E through zero.
00:CE46   8  16   LDA $00CCF2,X     ; ROM source starts at $00:CCF2.
00:CE4A   8  16   STA $7E2680,X     ; Destination starts at $7E:2680.
00:CE4E   8  16   DEX
00:CE4F   8  16   BPL $00:CE46
00:CE51   8  16   SEP #$10
00:CE53   8   8   RTL
```

### 00:CCF5

Copied branch.

Executed from `7E:2683` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CCF5  7E:2683   8   8   BRL $00:CD47      ; At runtime $7E:2683 branches to $7E:26D5, the copy of $00:CD47.
```

### 00:CD47

Copied command interface.

Executed from `7E:26D5` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CD47  7E:26D5   8   8   PHA
00:CD48  7E:26D6   8   8   LDA $007F5E
00:CD4C  7E:26DA   8   8   AND #$40
00:CD4E  7E:26DC   8   8   BNE $00:CD48      ; Wait for bit six to clear.
00:CD50  7E:26DE   8   8   PLA
00:CD51  7E:26DF   8   8   STA $007F4D       ; Send A as the low parameter byte.
00:CD55  7E:26E3   8   8   LDA #$00
00:CD57  7E:26E5   8   8   STA $007F4E       ; Clear the next byte.
00:CD5B  7E:26E9   8   8   LDA $0000C3
00:CD5F  7E:26ED   8   8   AND #$01
00:CD61  7E:26EF   8   8   STA $004200       ; Temporarily mask interrupt control.
00:CD65  7E:26F3   8   8   TYA
00:CD66  7E:26F4   8   8   STA $007F4F       ; Send Y as the command byte.
00:CD6A  7E:26F8   8   8   LDA $007F5E
00:CD6E  7E:26FC   8   8   AND #$40
00:CD70  7E:26FE   8   8   BNE $00:CD6A      ; Wait again.
00:CD72  7E:2700   8   8   LDA $0000C3
00:CD76  7E:2704   8   8   STA $4200         ; Restore the control byte.
00:CD79  7E:2707   8   8   RTL               ; Return in the original byte widths.
```

### 08:C690

Install a sequence and share the clock reload tail.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C         ; Compute three times family $63.
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X     ; Word at $2F:A129.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Read the following bank byte.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A             ; Double the selector for a relative word.
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Read the relative offset.
08:C6BF  16  16   ADC $14           ; Add the directory base.
08:C6C1  16  16   STA $14           ; Install the record pointer. Setup has X16 and the clock path has X8 before SEP.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Record duration.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Control byte.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17
08:C6D8   8   8   PLB
08:C6D9   8   8   PLP               ; Restore the saved caller status.
```

### 08:C6DA

Sequence return.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; Both reviewed callers use byte widths.
```

### 08:C673

Projectile clock.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Decrement duration before testing.
08:C679   8   8   BNE $08:C6D8      ; Skip record change while nonzero.
08:C67B   8   8   LDA #$2F
08:C67D   8   8   PHA
08:C67E   8   8   PLB
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Advance three bytes.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; A nonnegative flag installs the next record.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)         ; Negative means add the relative displacement at that location.
08:C68E  16   8   BRA $08:C6C1      ; Merge into the setup tail.
```

### 08:CD5E

Terrain service.

```asm
; Source    M   X   Instruction       Interpretation
08:CD5E   8   8   PHP
08:CD5F   8   8   PHD
08:CD60   8   8   REP #$30
08:CD62  16  16   LDA $20
08:CD64  16  16   BEQ $08:CD7B      ; A null descriptor skips checks.
08:CD66  16  16   TDC
08:CD67  16  16   TAX               ; Put the current direct page in X.
08:CD68  16  16   LDA #$0000
08:CD6B  16  16   TCD               ; Work with D zero.
08:CD6C  16  16   STZ $14
08:CD6E  16  16   LDA $2B,X
08:CD70  16  16   AND #$FF00
08:CD73  16  16   STA $2B,X         ; Clear only the low terrain flag byte.
08:CD75  16  16   JSR $CE4C         ; Resolve X first.
08:CD78  16  16   JSR $CD8D         ; Then resolve Y against the corrected center.
08:CD7B  16  16   PLD
08:CD7C  16  16   PLP               ; Restore the projectile widths.
```

### 08:CD7D

Terrain return.

```asm
; Source    M   X   Instruction       Interpretation
08:CD7D   8   8   RTL               ; Return A8 and X8.
```

### 08:CE4C

Leading side selection.

```asm
; Source    M   X   Instruction       Interpretation
08:CE4C  16  16   REP #$30          ; Normal entry with word widths. A material-specific retry can enter with A8.
08:CE4E  16  16   LDA $05,X
08:CE50  16  16   SEC
08:CE51  16  16   SBC $22,X         ; Subtract the integer X snapshot.
08:CE53  16  16   STA $00
08:CE55  16  16   SEP #$20
08:CE57   8  16   BEQ $08:CEA5      ; No integer step skips side probes.
08:CE59   8  16   LDY $20,X
08:CE5B   8  16   LDA $0005,Y       ; Descriptor center offset is zero.
08:CE5E   8  16   BIT $11,X
08:CE60   8  16   BVC $08:CE65
08:CE62   8  16   EOR #$FF
08:CE64   8  16   INC A
08:CE65   8  16   BIT $00
08:CE67   8  16   BPL $08:CE6F      ; Displacement sign chooses the leading side.
08:CE69   8  16   SEC
08:CE6A   8  16   SBC $0007,Y       ; Subtract the four-pixel radius.
08:CE6D   8  16   BRA $08:CE73      ; Join the probe.
```

### 08:CE6F

Probe leading side at center and then one pixel either side.

```asm
; Source    M   X   Instruction       Interpretation
08:CE6F   8  16   CLC
08:CE70   8  16   ADC $0007,Y       ; Positive step adds radius four.
08:CE73   8  16   STA $29,X
08:CE75   8  16   LDA $0006,Y
08:CE78   8  16   STA $2A,X
08:CE7A   8  16   JSR $CEB5         ; Probe center first.
08:CE7D   8  16   BNE $08:CEA5      ; An accepted response stops further tests.
08:CE7F   8  16   LDY $20,X
08:CE81   8  16   LDA $0006,Y
08:CE84   8  16   SEC
08:CE85   8  16   SBC $0008,Y
08:CE88   8  16   CLC
08:CE89   8  16   ADC $0009,Y       ; Combine radius four and inset three for a minus-one probe.
08:CE8C   8  16   STA $2A,X
08:CE8E   8  16   JSR $CEB5
08:CE91   8  16   BNE $08:CEA5      ; Second response can also end this pass.
08:CE93   8  16   LDY $20,X
08:CE95   8  16   LDA $0006,Y
08:CE98   8  16   CLC
08:CE99   8  16   ADC $0008,Y
08:CE9C   8  16   SEC
08:CE9D   8  16   SBC $0009,Y       ; Final sample is center plus one.
08:CEA0   8  16   STA $2A,X
08:CEA2   8  16   JSR $CEB5
08:CEA5   8  16   REP #$30          ; Return in word widths.
08:CEA7  16  16   RTS
```

### 08:CD8D

Choose vertical direction and check the ceiling.

```asm
; Source    M   X   Instruction       Interpretation
08:CD8D  16  16   LDA $08,X
08:CD8F  16  16   CMP $24,X         ; Compare current and previous integer Y.
08:CD91  16  16   BEQ $08:CD85      ; Equal uses the saved velocity.
08:CD93  16  16   BPL $08:CDE2      ; Positive displacement goes to floor tests.
08:CD95  16  16   SEP #$20
08:CD97   8  16   LDY $20,X
08:CD99   8  16   LDA $0006,Y
08:CD9C   8  16   SEC
08:CD9D   8  16   SBC $0008,Y       ; Compute Y minus four.
08:CDA0   8  16   STA $2A,X
08:CDA2   8  16   LDA $0005,Y
08:CDA5   8  16   BIT $11,X
08:CDA7   8  16   BVC $08:CDAC
08:CDA9   8  16   EOR #$FF
08:CDAB   8  16   INC A
08:CDAC   8  16   STA $29,X
08:CDAE   8  16   JSR $D00E         ; Probe center.
08:CDB1   8  16   BNE $08:CDDF      ; Early success skips the sides.
08:CDB3   8  16   LDY $20,X
08:CDB5   8  16   LDA $0005,Y
08:CDB8   8  16   BIT $11,X
08:CDBA   8  16   BVC $08:CDBF
08:CDBC   8  16   EOR #$FF
08:CDBE   8  16   INC A
08:CDBF   8  16   SEC
08:CDC0   8  16   SBC $0007,Y       ; Move four left.
08:CDC3   8  16   STA $29,X
08:CDC5   8  16   JSR $D00E
08:CDC8   8  16   BNE $08:CDDF      ; Stop after a qualifying result.
08:CDCA   8  16   LDY $20,X
08:CDCC   8  16   LDA $0005,Y
08:CDCF   8  16   BIT $11,X
08:CDD1   8  16   BVC $08:CDD6
08:CDD3   8  16   EOR #$FF
08:CDD5   8  16   INC A
08:CDD6   8  16   CLC
08:CDD7   8  16   ADC $0007,Y       ; Last sample is four right.
08:CDDA   8  16   STA $29,X
08:CDDC   8  16   JSR $D00E
08:CDDF   8  16   REP #$30          ; Return word widths.
08:CDE1  16  16   RTS
```

### 08:CD85

No integer Y displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:CD85  16  16   LDA $1C,X
08:CD87  16  16   BEQ $08:CD7E      ; Zero velocity checks scratch $14.
08:CD89  16  16   BPL $08:CD95      ; Positive upward velocity still tests the ceiling.
08:CD8B  16  16   BRA $08:CDE2      ; Negative goes to floor.
```

### 08:CD7E

Neither vertical displacement nor speed.

```asm
; Source    M   X   Instruction       Interpretation
08:CD7E  16  16   LDA $14
08:CD80  16  16   BEQ $08:CDE2      ; Zero scratch selects floor probing.
08:CD82  16  16   SEP #$30          ; The other return narrows both widths before the outer PLP.
08:CD84   8   8   RTS
```

### 08:CDE2

Floor probes.

```asm
; Source    M   X   Instruction       Interpretation
08:CDE2  16  16   SEP #$20
08:CDE4   8  16   LDY #$0004        ; Start with four pixels of extra reach.
08:CDE7   8  16   LDA $1F2E
08:CDEA   8  16   BEQ $08:CDEF      ; Nonzero $1F2E selects six.
08:CDEC   8  16   LDY #$0006
08:CDEF   8  16   LDA $2F,X
08:CDF1   8  16   BEQ $08:CDF6      ; Nonzero +$2F disables extra reach.
08:CDF3   8  16   LDY #$0000
08:CDF6   8  16   TYA
08:CDF7   8  16   ORA #$80
08:CDF9   8  16   STA $08           ; Keep the initial probe flag separately in bit seven.
08:CDFB   8  16   LDY $20,X
08:CDFD   8  16   LDA $0006,Y
08:CE00   8  16   CLC
08:CE01   8  16   ADC $0008,Y
08:CE04   8  16   STA $2A,X         ; Base foot is four pixels below center.
08:CE06   8  16   LDA $0005,Y
08:CE09   8  16   BIT $11,X
08:CE0B   8  16   BVC $08:CE10
08:CE0D   8  16   EOR #$FF
08:CE0F   8  16   INC A
08:CE10   8  16   STA $29,X
08:CE12   8  16   JSR $D14E         ; Test center first.
08:CE15   8  16   BNE $08:CE49      ; Success stops here.
08:CE17   8  16   LDA $08
08:CE19   8  16   AND #$7F          ; Clear first-probe flag.
08:CE1B   8  16   STA $08
08:CE1D   8  16   LDY $20,X
08:CE1F   8  16   LDA $0005,Y
08:CE22   8  16   BIT $11,X
08:CE24   8  16   BVC $08:CE29
08:CE26   8  16   EOR #$FF
08:CE28   8  16   INC A
08:CE29   8  16   SEC
08:CE2A   8  16   SBC $0007,Y       ; Move four left.
08:CE2D   8  16   STA $29,X
08:CE2F   8  16   JSR $D14E
08:CE32   8  16   BNE $08:CE49      ; Stop after a successful second test.
08:CE34   8  16   LDY $20,X
08:CE36   8  16   LDA $0005,Y
08:CE39   8  16   BIT $11,X
08:CE3B   8  16   BVC $08:CE40
08:CE3D   8  16   EOR #$FF
08:CE3F   8  16   INC A
08:CE40   8  16   CLC
08:CE41   8  16   ADC $0007,Y       ; Final sample is four right.
08:CE44   8  16   STA $29,X
08:CE46   8  16   JSR $D14E
08:CE49   8  16   REP #$30          ; Restore word widths.
08:CE4B  16  16   RTS
```

### 08:CB6F

Read material at the signed probe delta.

```asm
; Source    M   X   Instruction       Interpretation
08:CB6F   8  16   PHD
08:CB70   8  16   PHX
08:CB71   8  16   PHP
08:CB72   8  16   SEP #$20
08:CB74   8  16   REP #$10
08:CB76   8  16   STZ $01
08:CB78   8  16   LDA $29,X
08:CB7A   8  16   BPL $08:CB7E      ; Sign extend horizontal offset.
08:CB7C   8  16   DEC $01
08:CB7E   8  16   CLC
08:CB7F   8  16   ADC $05,X
08:CB81   8  16   STA $00
08:CB83   8  16   LDA $06,X
08:CB85   8  16   ADC $01
08:CB87   8  16   STA $01           ; Store sample X.
08:CB89   8  16   STZ $03
08:CB8B   8  16   LDA $2A,X
08:CB8D   8  16   BPL $08:CB91      ; Sign extend Y.
08:CB8F   8  16   DEC $03
08:CB91   8  16   CLC
08:CB92   8  16   ADC $08,X
08:CB94   8  16   STA $02
08:CB96   8  16   AND #$F0
08:CB98   8  16   STA $0A
08:CB9A   8  16   LDA $09,X
08:CB9C   8  16   ADC $03
08:CB9E   8  16   STA $03           ; Complete sample Y.
08:CBA0   8  16   STA $0B
08:CBA2   8  16   LDA $00
08:CBA4   8  16   AND #$0F
08:CBA6   8  16   INC A
08:CBA7   8  16   STA $0C           ; Save local X modulo 16 plus one.
08:CBA9   8  16   LDA $02
08:CBAB   8  16   AND #$0F
08:CBAD   8  16   INC A
08:CBAE   8  16   STA $0E           ; Save corresponding local Y plus one.
08:CBB0   8  16   REP #$20
08:CBB2  16  16   JSR $CC3C         ; Resolve the foreground layout index.
08:CBB5  16  16   LDA $7E2800,X     ; Map word supplies the material offset.
08:CBB9  16  16   TAY
08:CBBA  16  16   LDA $09C2
08:CBBD  16  16   STA $10
08:CBBF  16  16   LDA $09C4
08:CBC2  16  16   STA $12
08:CBC4  16  16   LDA [$10],Y       ; Read through the base from $09C2..$09C4.
08:CBC6  16  16   AND #$00FF
08:CBC9  16  16   PLP               ; Restore A8 and X16 for these probes.
```

### 08:CBCA

Probe return.

```asm
; Source    M   X   Instruction       Interpretation
08:CBCA   8  16   PLX               ; Restore the projectile index and then D zero.
08:CBCB   8  16   PLD
08:CBCC   8  16   RTS
```

### 08:CEB5

Side material test.

```asm
; Source    M   X   Instruction       Interpretation
08:CEB5   8  16   JSR $CB6F         ; Read the sampled terrain.
08:CEB8   8  16   LDY $05,X
08:CEBA   8  16   STY $10
08:CEBC   8  16   LDY $08,X
08:CEBE   8  16   STY $12
08:CEC0   8  16   STA $2D,X         ; Keep the material at +$2D.
08:CEC2   8  16   STX $2C
08:CEC4   8  16   AND #$3F          ; Six-bit index, doubled.
08:CEC6   8  16   ASL A
08:CEC7   8  16   XBA
08:CEC8   8  16   LDA #$00
08:CECA   8  16   XBA
08:CECB   8  16   TAX
08:CECC   8  16   JSR ($CEFD,X)     ; Call a word in $08:CEFD.
08:CECF   8  16   PHP               ; Preserve the result flags.
08:CED0   8  16   LDX $2C
08:CED2   8  16   LDA #$01
08:CED4   8  16   BIT $29,X         ; Select right mask one or left mask two from offset sign.
08:CED6   8  16   BPL $08:CEDA
08:CED8   8  16   LDA #$02
08:CEDA   8  16   PLP               ; Restore flags in byte A and wide X.
```

### 08:CEDB

Positive side result.

```asm
; Source    M   X   Instruction       Interpretation
08:CEDB   8  16   BEQ $08:CEE9      ; Zero clears the mask and continues.
08:CEDD   8  16   BMI $08:CEF5      ; Negative clears the mask but ends side processing.
08:CEDF   8  16   ORA $2B,X
08:CEE1   8  16   STA $2B,X         ; Set the chosen wall bit.
08:CEE3   8  16   JSR $CEA8         ; Apply any deferred position correction.
08:CEE6   8  16   LDA #$01
08:CEE8   8  16   RTS
```

### 08:CEE9

Miss.

```asm
; Source    M   X   Instruction       Interpretation
08:CEE9   8  16   EOR #$FF
08:CEEB   8  16   AND $2B,X
08:CEED   8  16   STA $2B,X         ; Remove the side mask.
08:CEEF   8  16   JSR $CEA8
08:CEF2   8  16   LDA #$00          ; Permit another probe.
08:CEF4   8  16   RTS
```

### 08:CEF5

Negative response.

```asm
; Source    M   X   Instruction       Interpretation
08:CEF5   8  16   EOR #$FF
08:CEF7   8  16   AND $2B,X
08:CEF9   8  16   STA $2B,X         ; Clear the side mask.
08:CEFB   8  16   BRA $08:CEE3      ; Rejoin the early exit.
```

### 08:CEA8

Conditional coordinate writeback.

```asm
; Source    M   X   Instruction       Interpretation
08:CEA8   8  16   LDA $14
08:CEAA   8  16   BEQ $08:CEB4      ; Zero leaves the existing correction intact.
08:CEAC   8  16   LDY $10
08:CEAE   8  16   STY $05,X         ; Copy saved X.
08:CEB0   8  16   LDY $12
08:CEB2   8  16   STY $08,X         ; Copy saved Y.
08:CEB4   8  16   RTS
```

### 08:D00E

Ceiling material dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:D00E   8  16   LDA #$F7
08:D010   8  16   AND $2B,X
08:D012   8  16   STA $2B,X         ; Clear bit $08.
08:D014   8  16   JSR $CB6F         ; Read material.
08:D017   8  16   LDY $05,X
08:D019   8  16   STY $10
08:D01B   8  16   LDY $08,X
08:D01D   8  16   STY $12
08:D01F   8  16   STA $2E,X         ; Keep the raw byte.
08:D021   8  16   STX $2C
08:D023   8  16   AND #$3F          ; Mask to six bits before doubling.
08:D025   8  16   ASL A
08:D026   8  16   XBA
08:D027   8  16   LDA #$00
08:D029   8  16   XBA
08:D02A   8  16   TAX
08:D02B   8  16   JSR ($D044,X)     ; Index the bank-$08 ceiling table.
08:D02E   8  16   BEQ $08:D03E      ; Zero skips the ceiling bit.
08:D030   8  16   LDX $2C
08:D032   8  16   LDA #$08
08:D034   8  16   ORA $2B,X
08:D036   8  16   STA $2B,X         ; Record ceiling contact.
08:D038   8  16   JSR $CEA8
08:D03B   8  16   LDA #$01
08:D03D   8  16   RTS
```

### 08:D03E

Ceiling miss.

```asm
; Source    M   X   Instruction       Interpretation
08:D03E   8  16   LDX $2C
08:D040   8  16   JSR $CEA8         ; Apply optional writeback and return.
08:D043   8  16   RTS
```

### 08:D14E

Floor material dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:D14E   8  16   LDA $2A,X
08:D150   8  16   PHA
08:D151   8  16   LDA $08
08:D153   8  16   AND #$7F
08:D155   8  16   CLC
08:D156   8  16   ADC $2A,X
08:D158   8  16   STA $2A,X         ; Temporarily add extra reach.
08:D15A   8  16   JSR $CB6F         ; Sample the lower point.
08:D15D   8  16   STA $2E,X         ; Record its material.
08:D15F   8  16   STA $18
08:D161   8  16   AND #$3F          ; Six-bit material number.
08:D163   8  16   ASL A
08:D164   8  16   XBA
08:D165   8  16   LDA #$00
08:D167   8  16   XBA
08:D168   8  16   TAY
08:D169   8  16   STY $28
08:D16B   8  16   STX $2C
08:D16D   8  16   PLA
08:D16E   8  16   STA $2A,X         ; Restore the ordinary foot offset.
08:D170   8  16   LDX $2C
08:D172   8  16   LDA #$FB
08:D174   8  16   AND $2B,X
08:D176   8  16   STA $2B,X         ; Clear floor bit four.
08:D178   8  16   STZ $01
08:D17A   8  16   STZ $03
08:D17C   8  16   LDA $2A,X
08:D17E   8  16   STA $02
08:D180   8  16   BPL $08:D184
08:D182   8  16   DEC $03
08:D184   8  16   LDY $05,X
08:D186   8  16   STY $10
08:D188   8  16   LDY $08,X
08:D18A   8  16   STY $12
08:D18C   8  16   LDX $28
08:D18E   8  16   JSR ($D1AA,X)     ; Call the floor table using twice the material number.
08:D191   8  16   BEQ $08:D1A4      ; Zero skips the floor response.
08:D193   8  16   LDX $2C
08:D195   8  16   LDA #$04
08:D197   8  16   ORA $2B,X
08:D199   8  16   STA $2B,X         ; Set the floor bit.
08:D19B   8  16   JSR $D5A9
08:D19E   8  16   JSR $CEA8         ; Apply any deferred writeback.
08:D1A1   8  16   LDA #$01
08:D1A3   8  16   RTS
```

### 08:D1A4

Floor miss.

```asm
; Source    M   X   Instruction       Interpretation
08:D1A4   8  16   LDX $2C
08:D1A6   8  16   JSR $CEA8         ; Resolve optional writeback.
08:D1A9   8  16   RTS
```

### 08:CF7D

Flat wall example for material $3B.

```asm
; Source    M   X   Instruction       Interpretation
08:CF7D   8  16   LDX $2C
08:CF7F   8  16   STZ $01
08:CF81   8  16   LDA #$11
08:CF83   8  16   SEC
08:CF84   8  16   SBC $0C           ; Compute 16 minus the local X for the left probe.
08:CF86   8  16   BIT $29,X
08:CF88   8  16   BMI $08:CF91      ; Negative offset keeps that correction.
08:CF8A   8  16   DEC $01
08:CF8C   8  16   LDA $0C
08:CF8E   8  16   EOR #$FF
08:CF90   8  16   INC A             ; Other side uses minus local X minus one.
08:CF91   8  16   CLC
08:CF92   8  16   ADC $05,X
08:CF94   8  16   STA $05,X         ; Apply to integer position without clearing the fraction.
08:CF96   8  16   LDA $06,X
08:CF98   8  16   ADC $01
08:CF9A   8  16   STA $06,X
08:CF9C   8  16   LDA $1F2E
08:CF9F   8  16   BEQ $08:CFA7
08:CFA1   8  16   REP #$20
08:CFA3  16  16   STZ $A7,X
08:CFA5  16  16   SEP #$20
08:CFA7   8  16   LDA #$01          ; Report success.
08:CFA9   8  16   RTS
```

### 08:D0DC

Flat ceiling example for material $3B.

```asm
; Source    M   X   Instruction       Interpretation
08:D0DC   8  16   LDX $2C
08:D0DE   8  16   LDA #$11
08:D0E0   8  16   SEC
08:D0E1   8  16   SBC $0E           ; Compute 16 minus the sampled local Y.
08:D0E3   8  16   CLC
08:D0E4   8  16   ADC $08,X
08:D0E6   8  16   STA $08,X         ; Correct integer Y.
08:D0E8   8  16   LDA $09,X
08:D0EA   8  16   ADC #$00
08:D0EC   8  16   STA $09,X
08:D0EE   8  16   LDA #$01          ; Report success.
08:D0F0   8  16   RTS
```

### 08:D242

Flat floor example for material $3B.

```asm
; Source    M   X   Instruction       Interpretation
08:D242   8  16   LDX $2C
08:D244   8  16   LDA $0E
08:D246   8  16   STA $00           ; Save local Y plus one.
08:D248   8  16   STZ $01
08:D24A   8  16   REP #$21
08:D24C  16  16   LDA $1F2E
08:D24F  16  16   AND #$00FF
08:D252  16  16   BEQ $08:D256
08:D254  16  16   STZ $A7,X
08:D256  16  16   LDA $08
08:D258  16  16   AND #$007F        ; Isolate extra reach.
08:D25B  16  16   CLC
08:D25C  16  16   ADC $08,X
08:D25E  16  16   SEC
08:D25F  16  16   SBC $00           ; Subtract the saved amount after adding that reach.
08:D261  16  16   STA $08,X         ; Update integer Y.
08:D263  16  16   SEP #$20
08:D265   8  16   STZ $2F,X         ; Clear +$2F.
08:D267   8  16   LDA #$01          ; Report success.
08:D269   8  16   RTS
```

### 08:D565

Distinct floor material $37.

```asm
; Source    M   X   Instruction       Interpretation
08:D565   8  16   JSR $D242         ; Apply the ordinary floor correction.
08:D568   8  16   BEQ $08:D588
08:D56A   8  16   REP #$21
08:D56C  16  16   LDA #$FF80        ; Prepare a further horizontal shift of minus half a pixel.
08:D56F  16  16   STZ $18
08:D571  16  16   DEC $18
08:D573  16  16   LDX $2C
08:D575  16  16   ADC $04,X
08:D577  16  16   STA $04,X         ; Update the fractional and low integer bytes.
08:D579  16  16   SEP #$20
08:D57B   8  16   LDA $06,X
08:D57D   8  16   ADC $18
08:D57F   8  16   STA $06,X         ; Propagate into high X.
08:D581   8  16   JSR $CE4C         ; Re-enter the horizontal service, which returns word widths.
```

### 08:D584

Return from the wall recheck.

```asm
; Source    M   X   Instruction       Interpretation
08:D584  16  16   SEP #$20          ; Now narrow A.
08:D586   8  16   LDA #$01          ; Report floor success.
08:D588   8  16   RTS
```

### 08:D752

Player contact eligibility.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; Zero +$27 skips.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; Zero prior submission status skips.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795      ; A global lock also skips.
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777      ; Either player flag can redirect contact.
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777
08:D76B   8  16   LDX #$09D8
08:D76E   8  16   JSL $08D865       ; Overlap with player record $09D8.
08:D772   8  16   BCC $08:D795      ; Carry clear means none.
08:D774   8  16   JMP $D963         ; Otherwise handle player damage.
```

### 08:D777

Alternate recipient.

```asm
; Source    M   X   Instruction       Interpretation
08:D777   8  16   LDA $0CC8
08:D77A   8  16   BEQ $08:D795      ; Require an active record at $0CC8.
08:D77C   8  16   LDA $0CF8
08:D77F   8  16   BNE $08:D795      ; Require its lock clear.
08:D781   8  16   LDX #$0CC8
08:D784   8  16   JSL $08D865       ; Test alternate overlap.
08:D788   8  16   BCC $08:D795      ; Carry clear skips.
08:D78A   8  16   LDA $0CD2
08:D78D   8  16   BEQ $08:D792      ; Branch by recipient ID.
08:D78F   8  16   JMP $DA72         ; Transfer to alternate handler.
```

### 08:D792

Other alternate target.

```asm
; Source    M   X   Instruction       Interpretation
08:D792   8  16   JMP $DA28         ; Alternate ID zero.
```

### 08:D795

No overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:D795   8  16   SEP #$10          ; Restore byte indexes.
08:D797   8   8   LDA #$00          ; Return zero.
08:D799   8   8   RTL
```

### 08:D7D0

Inactive source.

```asm
; Source    M   X   Instruction       Interpretation
08:D7D0   8  16   SEP #$30          ; Both widths become eight on this early route.
08:D7D2   8   8   LDA #$00
08:D7D4   8   8   RTL
```

### 08:D963

Ordinary player damage.

```asm
; Source    M   X   Instruction       Interpretation
08:D963   8  16   LDA $26
08:D965   8  16   BEQ $08:D95E      ; Zero and negative values take a short return.
08:D967   8  16   BMI $08:D95E
08:D969   8  16   INC $0A08
08:D96C   8  16   INC $0A62         ; Raise the player contact flag.
08:D96F   8  16   LDA #$8E
08:D971   8  16   STA $0A7B
08:D974   8  16   LDA #$80
08:D976   8  16   TRB $0A7D
08:D979   8  16   LDA $26
08:D97B   8  16   STA $0000         ; Store damage two in scratch.
08:D97E   8  16   STZ $0001
08:D981   8  16   LDA $1FD0
08:D984   8  16   BIT #$04
08:D986   8  16   BEQ $08:D9CF      ; Without equipment bit four skip reduction.
08:D988   8  16   REP #$20
08:D98A  16  16   TDC
08:D98B  16  16   CMP #$1318
08:D98E  16  16   BCC $08:D9CA      ; The projectile pool meets the address threshold.
08:D990  16  16   LDA $1FCA
08:D993  16  16   AND #$3FFF
08:D996  16  16   CMP #$1C00
08:D999  16  16   BCS $08:D9CA      ; Skip recharge when already full.
08:D99B  16  16   INC $0001
08:D99E  16  16   LDA $0A
08:D9A0  16  16   AND #$00FF
08:D9A3  16  16   ASL A             ; Double the projectile ID.
08:D9A4  16  16   TAY
08:D9A5  16  16   LDA $1FCA
08:D9A8  16  16   AND #$3FFF
08:D9AB  16  16   CLC
08:D9AC  16  16   ADC $B0E6,Y       ; ID $24 reads $0400 at $06:B12E.
08:D9AF  16  16   CMP #$1C00
08:D9B2  16  16   BCC $08:D9C4      ; Below cap stays on the ordinary recharge path.
08:D9B4  16  16   DEC $0001
08:D9B7  16  16   DEC $0001
08:D9BA  16  16   LDA #$0018
08:D9BD  16  16   JSL $008549
08:D9C1  16  16   LDA #$1C00
08:D9C4  16  16   ORA #$C000
08:D9C7  16  16   STA $1FCA         ; Write the flagged result.
08:D9CA  16  16   SEP #$20
08:D9CC   8  16   JSR $DA15         ; Reduce contact damage.
08:D9CF   8  16   LDA $0001
08:D9D2   8  16   BMI $08:D9E0      ; A negative status skips the cue.
08:D9D4   8  16   BEQ $08:D9DA
08:D9D6   8  16   LDA #$0E
08:D9D8   8  16   BRA $08:D9DC      ; Join the cue request.
```

### 08:D9DA

Player result.

```asm
; Source    M   X   Instruction       Interpretation
08:D9DA   8  16   LDA #$0D
08:D9DC   8  16   JSL $008549       ; Request the selected cue.
08:D9E0   8  16   LDA $09FF
08:D9E3   8  16   AND #$7F
08:D9E5   8  16   SEC
08:D9E6   8  16   SBC $0000         ; Subtract the resulting damage from masked HP.
08:D9E9   8  16   STA $09FF
08:D9EC   8  16   BEQ $08:D9F0
08:D9EE   8  16   BPL $08:D9FD
08:D9F0   8  16   STZ $09FF         ; Clear on depletion.
08:D9F3   8  16   LDA #$8C
08:D9F5   8  16   STA $0A7B
08:D9F8   8  16   LDA #$80
08:D9FA   8  16   TRB $0A7D
08:D9FD   8  16   LDA #$80
08:D9FF   8  16   TSB $09FF         ; Mark the player HP byte.
08:DA02   8  16   LDA #$00
08:DA04   8  16   LDY $05
08:DA06   8  16   CPY $09DD         ; Compare X for response direction.
08:DA09   8  16   BCC $08:DA0D
08:DA0B   8  16   LDA #$40
08:DA0D   8  16   STA $0A41
08:DA10   8  16   SEP #$10          ; Restore byte indexes.
08:DA12   8   8   LDA #$01
08:DA14   8   8   RTL
```

### 08:DA15

Equipment reduction.

```asm
; Source    M   X   Instruction       Interpretation
08:DA15   8  16   LDA $0000
08:DA18   8  16   DEC A             ; Subtract one from the contact value.
08:DA19   8  16   CMP #$01
08:DA1B   8  16   BCS $08:DA1F      ; Clamp low values to one.
08:DA1D   8  16   LDA #$01
08:DA1F   8  16   CMP #$05
08:DA21   8  16   BCC $08:DA24      ; Larger results can lose another unit.
08:DA23   8  16   DEC A
08:DA24   8  16   STA $0000         ; Two becomes one.
08:DA27   8  16   RTS
```

## Sources

- `docs/bosses/X2.md`
- `docs/bosses/review/morph-moth/Terrain.md`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.X2/X2ActorCulling.cs`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp.Bosses.X2/Controllers/X2FlatTerrain.cs`
- `XSharp.Bosses.X2/Controllers/MorphMothTerrain.cs`
- `EnemyExtractor/Cpu65816.cs`
- `tools/parity/test_x2_late_successors.py`

## Open questions

- The $FA37 pool has no stage family. Stage $06 index 80 is type 3 $53, Magna Quartz. Its mobile actor $4C supplies the demonstrated projectile through $29:90BA. A second candidate at $2A:CFDA also calls $00:DB1C and writes ID $24. No inbound direct call or bank-$2A word reference to that candidate was identified. Its post-call byte writes leave the integer high bytes and direction unresolved. Other actors numbered $24 in unrelated pools are excluded.
- The clock directory at $2F:BC9E has relative words for selectors four and five. Four loops through delays three and four at $2F:BD0D. Five loops on a 16-visit record at $2F:BD15. The separate trail countdown is four visits including setup.
- The shot samples no owner address or parent stop signal in its reviewed handlers. No projectile count notification was found at cleanup. The ordinary scheduler ordering does not predict restricted passes or other engine entry routes. The trail can be created on the last flight visit even if the projectile then retires. The controller contains no separate lifetime timer once moving.
- Stationary presentation does not cull. During flight the relative lifetime intervals are [-64,320) and [-64,288). Presentation uses [-32,288) and [-16,240). The ordinary dispatcher clears only bit seven before the contact test, leaving the low bit from prior presentation. Contact can therefore see the previous visibility even though the center just moved.
- The host X2ActorDispatcher uses the same eight-slot geometry. X2ActorCulling matches both unsigned windows. X2FlatTerrain models the flat correction formulas for controlled inputs. Material $37 also shifts horizontal position and repeats the wall service in the ROM. That extra behavior is outside this flat comparison. The reviewed X2 modules did not establish a matching $24 implementation and the boss inventory identifies the parent as missing.
- The three terrain directories each have 64 indexed words. Representative flat handlers and the $37 exception are shown. Other material handlers, exact Cx4 output, external slot reuse, alternate contact consequences and actual encounter timing remain untested. HunterBaseStudio describes reusable controller data separately from live equivalence.
- The alternate entry at $2A:CFDA (file $154FDA) completes the earlier listing through the RTS at $2A:D000 (file $155000). The preceding $2A:CFD9 is another RTS. No bank-local literal $CFDA or matching bank-local relative transfer, and no long $2A:CFDA or $AA:CFDA literal was found in the reviewed image. A dynamic address or another interpretation of the bytes remains possible. An explicit low-level invocation only establishes the conditional behavior.
- The control supplies all four combinations of native accumulator and index widths, two arithmetic flag masks and both allocation results. A free second slot at $1358 with stale $AA upper position bytes receives ID $24 and subtype zero. From owner integer positions $1234 and $4567 the candidate writes $AA34 and $AA67 into that slot. A full pool produces no slot writes. Both paths restore P and stack depth. With an eight-bit caller index the successful slot address in X truncates to $58 on status restoration. The dispatcher in XSharp provides a comparable pool size. Do not implement these stale-byte effects as the ordinary Magna Quartz projectile without a confirmed incoming edge.
