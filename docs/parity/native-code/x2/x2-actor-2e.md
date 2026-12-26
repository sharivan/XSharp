# X2 — Stage 04 rising hazard, camera control and linked children

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The sole type 3 ID $2E event in the reviewed placement set belongs to Flame Stag. Its spawn row at (800,2416) becomes a moving origin at (896,2704). The parent gates on player X, publishes a scroll transform, requests contact damage and coordinates two $31 children through a shared slot reference. A third path creates type 1 ID $10 effects that follow the integer displacement of the parent. The speed check at $07:E1F8 has a surprising constraint. The preceding clamp limits +$1C to $0140, below the $0180 threshold, so the close-range slowdown does not execute on this ordinary path. A distance of at least $00C0 measured by unsigned subtraction can instead set $0180 for the next integration before the next clamp. These are predictions from static control flow.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Event stream bank $29 | $E32F | 7 | Stage $04 word at $D3D9 gives $E28E. The 22nd record, zero-based index 21, is type 3, ID $2E, subtype zero, X 800, Y 2416. All five properties match the archived level event. This is the only matching row in the supplied placement index. | `00:DBA1`, `00:DD75`, `80:D221` |
| Body $2E | +$01 | 1 | Lifecycle byte offsets 0, 2 and 4. Both $31 children reject lifecycle four immediately on their next parent check. | `07:E0A1`, `07:E13B`, `07:E151`, `07:E4D7` |
| Body $2E | +$02 | 1 | Offsets 0, 2 and 4 for setup. Offsets 0 and 2 for active motion and hold. Teardown uses zero and one as an initialization latch. | `07:E0C5`, `07:E13D`, `07:E15A`, `07:E19D`, `07:E1D8` |
| Body $2E | +$04 | 3 | Fraction then integer X. Initialization writes only the integer to 896. Owner of the horizontal scroll transform. | `07:E0EE`, `00:D9B6`, `00:D236` |
| Body $2E | +$07 | 3 | Fraction then integer Y. Initialization writes 2704, final clamp writes 1632. Positive vertical speed moves upward. Contact uses integer Y only. | `07:E0F3`, `00:D9CC`, `07:E197`, `07:E236` |
| Body $2E | +$0C | 2 | Working event reference for release in bank $7E. The children use the same offset differently. | `00:DD92`, `07:E1ED`, `00:DB4F` |
| Body $2E | +$12 | 4 | Two words $0780 and $0500 serve as scroll anchors. With an unchanged camera, the rising origin adds 1072 to the computed vertical scroll over the travel. | `07:E0F8`, `07:E0FD`, `00:D22F`, `00:D23C` |
| Body $2E | +$1A | 2 | Horizontal velocity is zeroed, with zero horizontal acceleration in this setup. | `07:E0FF`, `00:D970` |
| Body $2E | +$1C | 2 | Vertical velocity in units of 1/256 pixel. Integrated before the unsigned $0140 clamp. The separation test can override it with $0180 on the continuing path. | `07:E101`, `00:D962`, `07:E18E`, `07:E225` |
| Body $2E | +$1E | 2 | Two unsigned acceleration bytes, vertical one and horizontal zero. | `07:E106`, `00:D95B`, `00:D965` |
| Body $2E | +$22 | 4 | Two saved integer position words. The type 1 effect uses the change from these to follow the parent. | `80:D215`, `80:D219`, `03:EBFF`, `03:EC0B` |
| Body $2E | +$33 | 1 | Setup uses 33 decrements and shutdown uses 21. Loading the count and spending the first decrement occur on separate visits. | `07:E10C`, `07:E11F`, `07:E1DC`, `07:E1E4` |
| Body $2E | +$34 | 1 | Counter in the conditional slowdown path. Its increment is bypassed after the normal speed clamp. | `07:E113`, `07:E1F8`, `07:E20A` |
| Body $2E | +$35 | 1 | Bit six selects whether to preserve the previous camera boundary during teardown. | `07:E0C0`, `07:E115`, `07:E157`, `07:E1C4` |
| Low memory | $00C1 | 1 | Bit one is cleared during initialization and shutdown, then set after each countdown. | `07:E110`, `07:E129`, `07:E1E0`, `07:E1EA` |
| Low memory | $09CC | 1 | Global clock low bits select moving requests every 64 ticks, held requests every 32 and optional effects every eight. Actual intervals depend on visitation. | `07:E16A`, `07:E1AA`, `07:E29E` |
| Low memory | $09DD | 2 | Player X. Setup requires at least 656. Motion starts after reaching 800. Active X of 1168 or more selects shutdown. | `07:E0AE`, `07:E12F`, `07:E145` |
| Low memory | $09E0 | 2 | Player Y. Used both in unsigned separation and in the contact correction. Equality is contact, with the request classified after a one-pixel decrement. | `07:E21A`, `07:E233`, `07:E23D` |
| Low memory | $09FE | 1 | Requested damage, eight or $7F. With equipment bit two set in $1FD0 these become six or $7D before subtraction. | `07:E255`, `08:DBF9`, `08:DC04`, `08:DA24` |
| Low memory | $09FF | 1 | The contact precheck tests the entire byte. The common service subtracts from its lower seven bits and sets bit seven again. | `07:E22A`, `08:DC0E`, `08:DC2A`, `08:DC31` |
| Low memory | $0A04 | 1 | Bit two is set on contact even if the ordinary request is suppressed by $0A62. No clearing occurs on the above-surface path. | `07:E24E`, `07:E25C`, `07:E261` |
| Low memory | $1E6E | 2 | Camera boundary receives the current horizontal camera coordinate only on the high-X exit among the two reviewed routes. | `07:E1C4`, `07:E1CB` |
| Low memory | $1E99 and $1EAA | 1 | Two separate bytes receive $0A each at initialization. At shutdown the first receives two and the second zero. | `07:E0E3`, `07:E0E6`, `07:E1D2`, `07:E1D5` |
| Low memory | $1F42 | 2 | Transient owner pointer. Publication gated by $1F3A, consumption by $1F2B. The computed scroll words are $1E9D and $1EA0. | `00:E284`, `00:CF24`, `00:D22A`, `00:D24A` |
| Low memory | $1F53 | 2 | Address of the subtype-one body. Publication requires successful allocation. Neither of the subtype-zero command writes checks that address locally. | `07:E292`, `07:E39B`, `07:E3A0`, `07:E40B`, `07:E410` |
| Body $31 | +$0B | 1 | Subtype zero moves and sends commands. Subtype one consumes sequence commands. | `07:E273`, `07:E28F`, `07:E2F7` |
| Body $31 | +$0C | 2 | Parent direct page for both subtypes. Check active byte, expected ID and lifecycle before updating. | `07:E279`, `07:E298`, `07:E4C4`, `07:E4D7` |
| Body $31 subtype zero | +$33 | 1 | Movement countdown. First low wait 20, lead-in nine, subsequent upper and lower waits 180. | `07:E319`, `07:E376`, `07:E3C3`, `07:E3DB` |
| Body $31 subtype one | +$33 | 1 | Sequence command. Bit seven marks a pending restart and the low bits select the sequence. | `07:E430`, `07:E3A0`, `07:E410`, `07:E455` |
| Type 1 ID $10 | +$02 | 1 | Action offset $14 selects the parent movement handler after initialization consumes subtype $19 or $1A. | `07:E2B5`, `07:E2C1`, `03:EACB`, `03:EB05` |
| Type 1 ID $10 | +$0C | 2 | Direct parent slot pointer. The movement handler reads current and previous position without the explicit $31 validation. | `07:E2DA`, `03:EBF9`, `03:EBFF`, `03:EC0B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:E0A6` | `AC E0` | `07` | `07:E0AC` | `07:E0A3` | Byte offset $00. Setup checks player X before every subphase. |
| `07:E0A8` | `43 E1` | `07` | `07:E143` | `07:E0A3` | Byte offset $02. Check the active upper X boundary. |
| `07:E0AA` | `BE E1` | `07` | `07:E1BE` | `07:E0A3` | Byte offset $04. Begin teardown and select the camera boundary policy. |
| `07:E0CA` | `D0 E0` | `07` | `07:E0D0` | `07:E0C7` | Byte offset $00. Repeat the lower X threshold on initialization. |
| `07:E0CC` | `1B E1` | `07` | `07:E11B` | `07:E0C7` | Byte offset $02. Publish the scroll owner during the setup countdown. |
| `07:E0CE` | `2D E1` | `07` | `07:E12D` | `07:E0C7` | Byte offset $04. Wait for player X at least 800. |
| `07:E166` | `6A E1` | `07` | `07:E16A` | `07:E15C` | Byte offset $00. Move first, then cap speed and test the upper surface. |
| `07:E168` | `AA E1` | `07` | `07:E1AA` | `07:E15C` | Byte offset $02. Hold at the top. |
| `07:E303` | `09 E3` | `07` | `07:E309` | `07:E300` | Byte offset $00. Initialize the moving child. |
| `07:E305` | `3A E3` | `07` | `07:E33A` | `07:E300` | Byte offset $02. Require a live parent for movement. |
| `07:E307` | `1B E4` | `07` | `07:E41B` | `07:E300` | Byte offset $04. Release the moving child. |
| `07:E357` | `61 E3` | `07` | `07:E361` | `07:E346` | Byte offset $00. Rise to $0560. |
| `07:E359` | `80 E3` | `07` | `07:E380` | `07:E346` | Byte offset $02. Wait at the upper endpoint and command the sibling. |
| `07:E35B` | `A8 E3` | `07` | `07:E3A8` | `07:E346` | Byte offset $04. Descend through $0668 before clamping. |
| `07:E35D` | `D1 E3` | `07` | `07:E3D1` | `07:E346` | Byte offset $06. Wait low and start the short lead-in. |
| `07:E35F` | `E9 E3` | `07` | `07:E3E9` | `07:E346` | Byte offset $08. Count the lead-in and start a new ascent. |
| `07:E424` | `2A E4` | `07` | `07:E42A` | `07:E421` | Byte offset $00. Initialize the command consumer. |
| `07:E426` | `45 E4` | `07` | `07:E445` | `07:E421` | Byte offset $02. Check parent before consuming the command. |
| `07:E428` | `63 E4` | `07` | `07:E463` | `07:E421` | Byte offset $04. Release the sibling. |
| `80:FBEA` | `40 FD` | `80` | `80:FD40` | `80:D225` | Type 3 ID $2E body slot. |
| `80:FBF0` | `4F FD` | `80` | `80:FD4F` | `80:D225` | Type 3 ID $31 linked child. |
| `80:F673` | `2B F7` | `80` | `80:F72B` | `80:D01C` | Type 1 ID $10 effect. |
| `03:EB1C` | `F7 EB` | `03` | `03:EBF7` | `03:EB05` | Action offset $14 follows the parent displacement. |
| `80:FD41` | `A1 E0 07` | encoded | `07:E0A1` | `80:FD40` | Select parent lifecycle by +$01. |
| `07:E0C3` | `BE E1` | `07` | `07:E1BE` | `07:E0C2` | Begin teardown and select the camera boundary policy. |
| `07:E118` | `7F E2` | `07` | `07:E27F` | `07:E117` | Request a body slot at initialization. |
| `07:E11C` | `6D E2 00` | encoded | `00:E26D` | `07:E11B` | Publish the transform owner unless $1F3A is set. |
| `07:E140` | `6D E2 00` | encoded | `00:E26D` | `07:E13F` | Publish the transform owner unless $1F3A is set. |
| `07:E160` | `2A E2` | `07` | `07:E22A` | `07:E15F` | Test contact against player Y and adjust the player before classifying depth. |
| `07:E163` | `6D E2 00` | encoded | `00:E26D` | `07:E162` | Publish the transform owner unless $1F3A is set. |
| `07:E17E` | `B2 DF 08` | encoded | `08:DFB2` | `07:E17D` | Store the periodic request. |
| `07:E182` | `57 D9 00` | encoded | `00:D957` | `07:E181` | Apply acceleration before the position step. |
| `07:E1A0` | `65 E2` | `07` | `07:E265` | `07:E19F` | Request a body slot at the top. |
| `07:E1A5` | `9E E2` | `07` | `07:E29E` | `07:E1A4` | Consider the moving visual effect. |
| `07:E1A8` | `F1 E1` | `07` | `07:E1F1` | `07:E1A7` | Check whether the close-range slowdown can apply. |
| `07:E1BA` | `A9 DF 08` | encoded | `08:DFA9` | `07:E1B9` | Alternate periodic preset. |
| `07:E1EE` | `4B DB 00` | encoded | `00:DB4B` | `07:E1ED` | Release the working row when the parent has a link. |
| `07:E259` | `E4 DB 08` | encoded | `08:DBE4` | `07:E258` | Resolve the player request with the equipment gate. |
| `80:FD50` | `F7 E2 07` | encoded | `07:E2F7` | `80:FD4F` | Select the child controller by subtype. |
| `07:E2FC` | `1F E4` | `07` | `07:E41F` | `07:E2FB` | Dispatch the sibling command consumer. |
| `07:E33B` | `C2 E4` | `07` | `07:E4C2` | `07:E33A` | Check the $31 parent link. |
| `07:E41C` | `5C DB 00` | encoded | `00:DB5C` | `07:E41B` | Clear the slot header. |
| `07:E446` | `C2 E4` | `07` | `07:E4C2` | `07:E445` | Check the $31 parent link. |
| `07:E464` | `5C DB 00` | encoded | `00:DB5C` | `07:E463` | Clear the slot header. |
| `80:F72C` | `C3 EA 03` | encoded | `03:EAC3` | `80:F72B` | Initialize the effect using a four-byte definition. |
| `03:EC1A` | `5C DB 00` | encoded | `00:DB5C` | `03:EC19` | Clear the slot header. |
| `00:CF2A` | `28 D2` | `00` | `00:D228` | `00:CF29` | Apply the published origin and anchors. |
| `08:DC09` | `15 DA` | `08` | `08:DA15` | `08:DC08` | Reduce damage with a minimum of one. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D211

Type 3 body dispatch in bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Preserve prior integer X in +$22.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Preserve prior integer Y in +$24.
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
80:D221   8   8   LDA $0A           ; Double the byte ID to select a word.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; ID $2E indexes $FBEA. Dynamic ID $31 indexes $FBF0.
```

### 80:FD40

Type 3 ID $2E bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD40   8   8   JSL $07E0A1       ; Call the controller in bank $07.
80:FD44   8   8   RTS               ; Return to the body scanner.
```

### 07:E0A1

Select parent lifecycle by +$01.

```asm
; Source    M   X   Instruction       Interpretation
07:E0A1   8   8   LDX $01
07:E0A3   8   8   JMP ($E0A6,X)     ; Byte offsets 0, 2 and 4 select setup, active and teardown.
```

### 07:E0AC

Setup checks player X before every subphase.

```asm
; Source    M   X   Instruction       Interpretation
07:E0AC   8   8   REP #$20
07:E0AE  16   8   LDA $09DD
07:E0B1  16   8   CMP #$0290
07:E0B4  16   8   SEP #$20
07:E0B6   8   8   BCS $07:E0C5      ; X at least $0290 permits setup.
07:E0B8   8   8   LDA #$04
07:E0BA   8   8   STA $01           ; Otherwise select teardown immediately.
07:E0BC   8   8   STZ $02
07:E0BE   8   8   LDA #$40
07:E0C0   8   8   TSB $35           ; Set bit six so teardown skips the camera boundary write.
07:E0C2   8   8   JMP $E1BE         ; Enter teardown on this visit.
```

### 07:E0C5

Setup subphase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:E0C5   8   8   LDX $02
07:E0C7   8   8   JMP ($E0CA,X)     ; +$02 selects initialization, countdown or player wait.
```

### 07:E0D0

Repeat the lower X threshold on initialization.

```asm
; Source    M   X   Instruction       Interpretation
07:E0D0   8   8   REP #$20
07:E0D2  16   8   LDA $09DD
07:E0D5  16   8   CMP #$0290
07:E0D8  16   8   SEP #$20
07:E0DA   8   8   BCS $07:E0DD      ; Proceed when player X reaches 656.
07:E0DC   8   8   RTL               ; Return without changing the phase if this second check fails.
```

### 07:E0DD

Initialize the moving origin and attempt the first $31 child.

```asm
; Source    M   X   Instruction       Interpretation
07:E0DD   8   8   LDA #$02
07:E0DF   8   8   STA $02           ; Setup phase becomes 2.
07:E0E1   8   8   LDA #$0A
07:E0E3   8   8   STA $1E99         ; Write $0A to $1E99.
07:E0E6   8   8   STA $1EAA         ; Mirror the value in $1EAA.
07:E0E9   8   8   REP #$20
07:E0EB  16   8   LDA #$0380
07:E0EE  16   8   STA $05           ; Replace integer X with $0380.
07:E0F0  16   8   LDA #$0A90
07:E0F3  16   8   STA $08           ; Replace integer Y with $0A90.
07:E0F5  16   8   LDA #$0780
07:E0F8  16   8   STA $12           ; Horizontal scroll anchor $0780.
07:E0FA  16   8   LDA #$0500
07:E0FD  16   8   STA $14           ; Vertical scroll anchor $0500.
07:E0FF  16   8   STZ $1A           ; Clear both velocity words.
07:E101  16   8   STZ $1C
07:E103  16   8   LDA #$0001
07:E106  16   8   STA $1E           ; Seed the acceleration pair with $0001.
07:E108  16   8   SEP #$20
07:E10A   8   8   LDA #$21
07:E10C   8   8   STA $33           ; Countdown starts at 33.
07:E10E   8   8   LDA #$02
07:E110   8   8   TRB $00C1         ; Clear bit one of $00C1.
07:E113   8   8   STZ $34           ; Clear the local counter and flags.
07:E115   8   8   STZ $35
07:E117   8   8   JSR $E27F         ; Attempt a subtype-one child once.
07:E11A   8   8   RTL
```

### 07:E11B

Publish the scroll owner during the setup countdown.

```asm
; Source    M   X   Instruction       Interpretation
07:E11B   8   8   JSL $00E26D
07:E11F   8   8   DEC $33           ; Spend one visit.
07:E121   8   8   BNE $07:E12C      ; Return early while nonzero.
07:E123   8   8   LDA #$04
07:E125   8   8   STA $02           ; Select the player wait.
07:E127   8   8   LDA #$02
07:E129   8   8   TSB $00C1         ; Set bit one of $00C1.
07:E12C   8   8   RTL
```

### 07:E12D

Wait for player X at least 800.

```asm
; Source    M   X   Instruction       Interpretation
07:E12D   8   8   REP #$20
07:E12F  16   8   LDA $09DD
07:E132  16   8   CMP #$0320
07:E135  16   8   SEP #$20
07:E137   8   8   BCC $07:E13F      ; Lower X leaves the phase unchanged.
07:E139   8   8   LDA #$02
07:E13B   8   8   STA $01           ; Enter active lifecycle for the next visit.
07:E13D   8   8   STZ $02
07:E13F   8   8   JML $00E26D       ; Publish the owner on both paths.
```

### 07:E143

Check the active upper X boundary.

```asm
; Source    M   X   Instruction       Interpretation
07:E143   8   8   REP #$20
07:E145  16   8   LDA $09DD
07:E148  16   8   CMP #$0490
07:E14B  16   8   SEP #$20
07:E14D   8   8   BCC $07:E15A      ; X below $0490 continues the update.
07:E14F   8   8   LDA #$04
07:E151   8   8   STA $01           ; Otherwise select lifecycle 4.
07:E153   8   8   STZ $02
07:E155   8   8   LDA #$40
07:E157   8   8   TRB $35           ; Clear bit six for the camera boundary write.
07:E159   8   8   RTL               ; Defer teardown to the next visit and skip movement and contact.
```

### 07:E15A

Run the active step, then contact and scroll publication.

```asm
; Source    M   X   Instruction       Interpretation
07:E15A   8   8   LDX $02
07:E15C   8   8   JSR ($E166,X)     ; +$02 selects motion or hold.
07:E15F   8   8   JSR $E22A         ; Both steps test contact.
07:E162   8   8   JML $00E26D       ; Publish after the contact pass.
```

### 07:E16A

Move first, then cap speed and test the upper surface.

```asm
; Source    M   X   Instruction       Interpretation
07:E16A   8   8   LDA $09CC
07:E16D   8   8   AND #$3F
07:E16F   8   8   BNE $07:E181      ; Skip the periodic calls unless the low six clock bits are zero.
07:E171   8   8   LDA #$71
07:E173   8   8   JSL $00851E       ; Invoke the notification service.
07:E177   8   8   LDX #$01
07:E179   8   8   LDY #$02
07:E17B   8   8   LDA #$20
07:E17D   8   8   JSL $08DFB2       ; Submit A=$20, X=1 and Y=2.
07:E181   8   8   JSL $00D957       ; Integrate before the velocity cap.
07:E185   8   8   REP #$20
07:E187  16   8   LDA #$0140
07:E18A  16   8   CMP $1C
07:E18C  16   8   BCS $07:E190      ; Keep unsigned +$1C at most $0140.
07:E18E  16   8   STA $1C           ; Clamp larger velocities.
07:E190  16   8   LDA #$0660
07:E193  16   8   CMP $08
07:E195  16   8   BCC $07:E1A2      ; Y above $0660 numerically continues motion.
07:E197  16   8   STA $08           ; Otherwise set integer Y to 1632, retaining its fraction.
07:E199  16   8   SEP #$20
07:E19B   8   8   LDA #$02
07:E19D   8   8   STA $02           ; Select hold.
07:E19F   8   8   JMP $E265         ; Attempt the subtype-zero child once.
```

### 07:E1A2

Continue movement below the destination.

```asm
; Source    M   X   Instruction       Interpretation
07:E1A2  16   8   SEP #$20
07:E1A4   8   8   JSR $E29E         ; Consider a type 1 effect before testing distance.
07:E1A7   8   8   JMP $E1F1         ; Transfer to the speed adjustment with the capped velocity.
```

### 07:E1AA

Hold at the top.

```asm
; Source    M   X   Instruction       Interpretation
07:E1AA   8   8   LDA $09CC
07:E1AD   8   8   AND #$1F
07:E1AF   8   8   BNE $07:E1BD      ; Skip the periodic calls unless the low five clock bits are zero.
07:E1B1   8   8   LDA #$71
07:E1B3   8   8   JSL $00851E
07:E1B7   8   8   LDA #$20
07:E1B9   8   8   JSL $08DFA9       ; Request the alternate preset with A=$20.
07:E1BD   8   8   RTS
```

### 07:E1BE

Begin teardown and select the camera boundary policy.

```asm
; Source    M   X   Instruction       Interpretation
07:E1BE   8   8   LDX $02
07:E1C0   8   8   BNE $07:E1E4      ; Nonzero +$02 goes directly to the countdown.
07:E1C2   8   8   BIT $35
07:E1C4   8   8   BVS $07:E1D0      ; Bit six skips the camera write on the low-X exit.
07:E1C6   8   8   REP #$20
07:E1C8  16   8   LDA $1E5D
07:E1CB  16   8   STA $1E6E         ; Otherwise copy current camera X into $1E6E.
07:E1CE  16   8   SEP #$20
07:E1D0   8   8   LDA #$02
07:E1D2   8   8   STA $1E99         ; Set $1E99 to two.
07:E1D5   8   8   STZ $1EAA         ; Clear $1EAA.
07:E1D8   8   8   INC $02           ; +$02 becomes a nonzero latch, no longer a table index.
07:E1DA   8   8   LDA #$15
07:E1DC   8   8   STA $33           ; Seed 21 visits.
07:E1DE   8   8   LDA #$02
07:E1E0   8   8   TRB $00C1         ; Clear bit one of $00C1.
07:E1E3   8   8   RTL
```

### 07:E1E4

Count down, restore the bit and release the source-linked parent.

```asm
; Source    M   X   Instruction       Interpretation
07:E1E4   8   8   DEC $33
07:E1E6   8   8   BNE $07:E1E3      ; Return until the counter reaches zero.
07:E1E8   8   8   LDA #$02
07:E1EA   8   8   TSB $00C1         ; Restore bit one.
07:E1ED   8   8   JML $00DB4B       ; Release the linked event row and parent slot.
```

### 07:E1F1

Check whether the close-range slowdown can apply.

```asm
; Source    M   X   Instruction       Interpretation
07:E1F1   8   8   REP #$20
07:E1F3  16   8   LDA $1C
07:E1F5  16   8   CMP #$0180
07:E1F8  16   8   BCC $07:E217      ; +$1C below $0180 bypasses this entire arm. The usual preceding cap is $0140.
07:E1FA  16   8   LDA $08
07:E1FC  16   8   SEC
07:E1FD  16   8   SBC $09E0
07:E200  16   8   BMI $07:E217      ; Reject negative parent minus player Y.
07:E202  16   8   CMP #$0040
07:E205  16   8   BCS $07:E217      ; Reject differences of at least 64.
07:E207  16   8   LDX $34
07:E209  16   8   INX
07:E20A  16   8   STX $34           ; Count qualifying entries.
07:E20C  16   8   CPX #$03
07:E20E  16   8   BCS $07:E227      ; Only the first two counts after zero allow the write.
07:E210  16   8   LDA #$0080
07:E213  16   8   STA $1C           ; Set +$1C to $0080.
07:E215  16   8   BRA $07:E227
```

### 07:E217

Apply the unsigned separation override.

```asm
; Source    M   X   Instruction       Interpretation
07:E217  16   8   LDA $08
07:E219  16   8   SEC
07:E21A  16   8   SBC $09E0         ; Subtract player Y from integer control Y.
07:E21D  16   8   CMP #$00C0
07:E220  16   8   BCC $07:E227      ; Only unsigned results below 192 skip the write. Wrapped negatives qualify.
07:E222  16   8   LDA #$0180
07:E225  16   8   STA $1C           ; Set $0180 after the cap, affecting the next integration.
07:E227  16   8   SEP #$20
07:E229   8   8   RTS
```

### 07:E22A

Test contact against player Y and adjust the player before classifying depth.

```asm
; Source    M   X   Instruction       Interpretation
07:E22A   8   8   LDA $09FF
07:E22D   8   8   BEQ $07:E264      ; Zero $09FF exits immediately.
07:E22F   8   8   REP #$20
07:E231  16   8   LDX #$00
07:E233  16   8   LDA $09E0
07:E236  16   8   CMP $08
07:E238  16   8   BCC $07:E25E      ; Player above the surface skips the request with X zero.
07:E23A  16   8   SBC #$0001        ; Carry is set, so subtract exactly one.
07:E23D  16   8   STA $09E0         ; Commit integer player Y minus one.
07:E240  16   8   SEC
07:E241  16   8   SBC $08           ; Subtract the surface from this adjusted position.
07:E243  16   8   CMP #$0100
07:E246  16   8   SEP #$20
07:E248   8   8   BMI $07:E24E      ; Test the sign of adjusted depth minus $0100.
07:E24A   8   8   LDA #$7F          ; The nonnegative arm requests $7F regardless of $0A62.
07:E24C   8   8   BRA $07:E255
```

### 07:E24E

Select or suppress the ordinary damage request.

```asm
; Source    M   X   Instruction       Interpretation
07:E24E   8   8   LDA $0A62
07:E251   8   8   BNE $07:E25C      ; A nonzero gate skips the ordinary request.
07:E253   8   8   LDA #$08          ; Request eight.
07:E255   8   8   STA $09FE         ; Both request classes use $09FE.
07:E258   8   8   JSL $08DBE4       ; Resolve the request through the common player service.
07:E25C   8   8   LDX #$04          ; Even the suppressed contact selects mask four.
```

### 07:E25E

Merge contact bit two into the player flags.

```asm
; Source    M   X   Instruction       Interpretation
07:E25E  16   8   SEP #$20          ; SEP normalizes the two input widths. The branch from $E238 enters with M16.
07:E260   8   8   TXA
07:E261   8   8   TSB $0A04         ; X zero leaves flags unchanged. X four sets bit two.
07:E264   8   8   RTS
```

### 07:E265

Request a body slot at the top.

```asm
; Source    M   X   Instruction       Interpretation
07:E265   8   8   JSL $00DAE5       ; The allocator returns a 16-bit slot index.
```

### 07:E269

Initialize $31 subtype zero when allocation succeeds.

```asm
; Source    M   X   Instruction       Interpretation
07:E269   8  16   BNE $07:E27C      ; Failure does not retry because hold is already selected.
07:E26B   8  16   INC $0000,X
07:E26E   8  16   LDA #$31
07:E270   8  16   STA $000A,X       ; Set ID $31.
07:E273   8  16   STZ $000B,X       ; Select subtype zero.
07:E276   8  16   REP #$20
07:E278  16  16   TDC
07:E279  16  16   STA $000C,X       ; Save the parent direct page as the child link.
07:E27C  16  16   SEP #$30
07:E27E   8   8   RTS
```

### 07:E27F

Request a body slot at initialization.

```asm
; Source    M   X   Instruction       Interpretation
07:E27F   8   8   JSL $00DAE5       ; The allocator returns a 16-bit slot index.
```

### 07:E283

Initialize $31 subtype one and publish its address.

```asm
; Source    M   X   Instruction       Interpretation
07:E283   8  16   BNE $07:E29B      ; Failure skips publication.
07:E285   8  16   INC $0000,X
07:E288   8  16   LDA #$31
07:E28A   8  16   STA $000A,X       ; Set ID $31.
07:E28D   8  16   LDA #$01
07:E28F   8  16   STA $000B,X       ; Set subtype one.
07:E292   8  16   STX $1F53         ; Store this slot in $1F53.
07:E295   8  16   REP #$20
07:E297  16  16   TDC
07:E298  16  16   STA $000C,X       ; Save the parent direct page in the child.
07:E29B  16  16   SEP #$30
07:E29D   8   8   RTS
```

### 07:E29E

Consider the moving visual effect.

```asm
; Source    M   X   Instruction       Interpretation
07:E29E   8   8   LDA $09CC
07:E2A1   8   8   AND #$07
07:E2A3   8   8   BNE $07:E2F6      ; Only clock values divisible by eight attempt allocation.
07:E2A5   8   8   JSL $00DA97       ; Request a type 1 slot.
```

### 07:E2A9

Seed the attached type 1 ID $10 effect.

```asm
; Source    M   X   Instruction       Interpretation
07:E2A9   8  16   BNE $07:E2F4      ; Allocation failure consumes no random rolls.
07:E2AB   8  16   INC $0000,X
07:E2AE   8  16   LDA #$10
07:E2B0   8  16   STA $000A,X       ; Write ID $10.
07:E2B3   8  16   LDA #$14
07:E2B5   8  16   STA $0002,X       ; Select action offset $14.
07:E2B8   8  16   JSL $08CB42
07:E2BC   8  16   AND #$01
07:E2BE   8  16   CLC
07:E2BF   8  16   ADC #$19
07:E2C1   8  16   STA $000B,X       ; First roll chooses $19 or $1A.
07:E2C4   8  16   JSL $08CB42
07:E2C8   8  16   AND #$40
07:E2CA   8  16   ORA #$20
07:E2CC   8  16   STA $0011,X       ; Second roll selects flags $20 or $60.
07:E2CF   8  16   REP #$21
07:E2D1  16  16   LDA $08
07:E2D3  16  16   ADC #$0008
07:E2D6  16  16   STA $0008,X       ; Seed Y at parent Y plus eight.
07:E2D9  16  16   TDC
07:E2DA  16  16   STA $000C,X       ; Write the parent slot link.
07:E2DD  16  16   JSL $08CB42
07:E2E1  16  16   AND #$007F        ; Third roll gives an offset from zero to 127.
07:E2E4  16  16   STA $0000
07:E2E7  16  16   LDA $05
07:E2E9  16  16   CLC
07:E2EA  16  16   ADC #$FFC0
07:E2ED  16  16   CLC
07:E2EE  16  16   ADC $0000
07:E2F1  16  16   STA $0005,X       ; Seed X between parent X minus 64 and parent X plus 63.
07:E2F4  16  16   SEP #$30
07:E2F6   8   8   RTS
```

### 80:FD4F

Type 3 ID $31 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD4F   8   8   JSL $07E2F7       ; Enter the controller shared by both $31 subtypes.
80:FD53   8   8   RTS
```

### 07:E2F7

Select the child controller by subtype.

```asm
; Source    M   X   Instruction       Interpretation
07:E2F7   8   8   LDA $0B
07:E2F9   8   8   BEQ $07:E2FE      ; Zero runs the moving child.
07:E2FB   8   8   JMP $E41F         ; Nonzero selects the child that consumes commands.
```

### 07:E2FE

Dispatch the moving child.

```asm
; Source    M   X   Instruction       Interpretation
07:E2FE   8   8   LDX $01
07:E300   8   8   JMP ($E303,X)     ; +$01 selects setup, update or release.
```

### 07:E309

Initialize the moving child.

```asm
; Source    M   X   Instruction       Interpretation
07:E309   8   8   JSL $00DA22       ; Call common body setup.
07:E30D   8   8   LDA #$02
07:E30F   8   8   STA $12
07:E311   8   8   STA $27           ; Seed +$27 with two.
07:E313   8   8   LDA #$06
07:E315   8   8   STA $02           ; Start at action offset six.
07:E317   8   8   LDA #$14
07:E319   8   8   STA $33           ; First wait is 20 visits.
07:E31B   8   8   REP #$20
07:E31D  16   8   STZ $34
07:E31F  16   8   LDA #$0398
07:E322  16   8   STA $05           ; Set integer X to $0398.
07:E324  16   8   LDA #$0670
07:E327  16   8   STA $08           ; Set initial Y to $0670.
07:E329  16   8   LDA #$CDE2
07:E32C  16   8   STA $20
07:E32E  16   8   SEP #$20
07:E330   8   8   LDA #$08
07:E332   8   8   STA $26           ; Contact byte is eight.
07:E334   8   8   LDA #$08
07:E336   8   8   JML $08C690       ; Start sequence eight.
```

### 07:E33A

Require a live parent for movement.

```asm
; Source    M   X   Instruction       Interpretation
07:E33A   8   8   JSR $E4C2
07:E33D   8   8   BNE $07:E344      ; Continue when the parent passes the checks.
07:E33F   8   8   LDA #$04
07:E341   8   8   STA $01
07:E343   8   8   RTL               ; Otherwise defer release to the next visit.
```

### 07:E344

Dispatch one of five movement steps.

```asm
; Source    M   X   Instruction       Interpretation
07:E344   8   8   LDX $02
07:E346   8   8   JSR ($E357,X)     ; +$02 is a byte offset into the action words.
07:E349   8   8   INC $0E
07:E34B   8   8   JSL $08D752
07:E34F   8   8   JSL $08C673
07:E353   8   8   JML $00D859       ; Finish through the common position service.
```

### 07:E361

Rise to $0560.

```asm
; Source    M   X   Instruction       Interpretation
07:E361   8   8   JSL $00DA02       ; Subtract vertical velocity from Y.
07:E365   8   8   REP #$20
07:E367  16   8   LDA #$0560
07:E36A  16   8   CMP $08
07:E36C  16   8   BCC $07:E378      ; Continue rising while Y exceeds $0560.
07:E36E  16   8   STA $08           ; Clamp integer Y.
07:E370  16   8   LDX #$02
07:E372  16   8   STX $02           ; Select the upper wait.
07:E374  16   8   LDX #$B4
07:E376  16   8   STX $33           ; Seed 180 visits.
07:E378  16   8   SEP #$20
07:E37A   8   8   JSR $E4E1
07:E37D   8   8   JMP $E467
```

### 07:E380

Wait at the upper endpoint and command the sibling.

```asm
; Source    M   X   Instruction       Interpretation
07:E380   8   8   DEC $33
07:E382   8   8   BNE $07:E3A5      ; Retain the wait while nonzero.
07:E384   8   8   LDA #$04
07:E386   8   8   STA $02
07:E388   8   8   LDA #$00
07:E38A   8   8   JSL $08C690
07:E38E   8   8   REP #$20
07:E390  16   8   LDA #$FC00
07:E393  16   8   STA $1C           ; Set velocity to minus four pixels per update.
07:E395  16   8   STZ $34
07:E397  16   8   SEP #$20
07:E399   8   8   REP #$10
07:E39B   8  16   LDX $1F53         ; Load the slot published at parent setup.
07:E39E   8  16   LDA #$80
07:E3A0   8  16   STA $0033,X       ; Send command $80 directly through that address.
07:E3A3   8  16   SEP #$10
07:E3A5   8   8   JMP $E4E1
```

### 07:E3A8

Descend through $0668 before clamping.

```asm
; Source    M   X   Instruction       Interpretation
07:E3A8   8   8   JSL $00DA02
07:E3AC   8   8   REP #$20
07:E3AE  16   8   LDA #$0668
07:E3B1  16   8   CMP $08
07:E3B3  16   8   BCS $07:E3CC      ; Equality still takes the transit path.
07:E3B5  16   8   STA $08           ; Clamp integer Y on overshoot.
07:E3B7  16   8   SEP #$20
07:E3B9   8   8   LDA #$10
07:E3BB   8   8   TRB $11
07:E3BD   8   8   LDA #$06
07:E3BF   8   8   STA $02           ; Return to action six.
07:E3C1   8   8   LDA #$B4
07:E3C3   8   8   STA $33           ; Subsequent lower waits last 180 visits.
07:E3C5   8   8   LDA #$07
07:E3C7   8   8   JSL $2AA800
07:E3CB   8   8   RTS
```

### 07:E3CC

Continue descent.

```asm
; Source    M   X   Instruction       Interpretation
07:E3CC  16   8   SEP #$20
07:E3CE   8   8   JMP $E493         ; Transfer to the in-transit helper.
```

### 07:E3D1

Wait low and start the short lead-in.

```asm
; Source    M   X   Instruction       Interpretation
07:E3D1   8   8   DEC $33
07:E3D3   8   8   BNE $07:E3E8
07:E3D5   8   8   LDA #$08
07:E3D7   8   8   STA $02           ; Select action eight.
07:E3D9   8   8   LDA #$09
07:E3DB   8   8   STA $33           ; Seed nine visits.
07:E3DD   8   8   REP #$20
07:E3DF  16   8   LDA #$0100
07:E3E2  16   8   STA $1C           ; Set velocity $0100.
07:E3E4  16   8   STZ $34
07:E3E6  16   8   SEP #$20
07:E3E8   8   8   RTS
```

### 07:E3E9

Count the lead-in and start a new ascent.

```asm
; Source    M   X   Instruction       Interpretation
07:E3E9   8   8   DEC $33
07:E3EB   8   8   BNE $07:E416      ; Eight nonzero countdowns take the one-pixel movement branch.
07:E3ED   8   8   STZ $02           ; On expiry return to action zero.
07:E3EF   8   8   LDA #$08
07:E3F1   8   8   JSL $08C690
07:E3F5   8   8   LDA #$08
07:E3F7   8   8   STA $1D           ; Set velocity high byte to eight.
07:E3F9   8   8   LDA #$10
07:E3FB   8   8   TSB $11           ; Set bit four in +$11.
07:E3FD   8   8   LDA #$03
07:E3FF   8   8   JSL $2AA800
07:E403   8   8   LDA #$72
07:E405   8   8   JSL $00851E
07:E409   8   8   REP #$10
07:E40B   8  16   LDX $1F53         ; Load the published sibling slot directly.
07:E40E   8  16   LDA #$81
07:E410   8  16   STA $0033,X       ; Send command $81.
07:E413   8  16   SEP #$10
07:E415   8   8   RTS
```

### 07:E416

Lead-in movement.

```asm
; Source    M   X   Instruction       Interpretation
07:E416   8   8   JSL $00DA02       ; Apply the initial low speed.
07:E41A   8   8   RTS
```

### 07:E41B

Release the moving child.

```asm
; Source    M   X   Instruction       Interpretation
07:E41B   8   8   JML $00DB5C       ; Use the slot-only release because +$0C holds a parent link.
```

### 07:E41F

Dispatch the sibling command consumer.

```asm
; Source    M   X   Instruction       Interpretation
07:E41F   8   8   LDX $01
07:E421   8   8   JMP ($E424,X)     ; +$01 selects setup, update or release.
```

### 07:E42A

Initialize the command consumer.

```asm
; Source    M   X   Instruction       Interpretation
07:E42A   8   8   LDA #$02
07:E42C   8   8   STA $01           ; Select lifecycle two.
07:E42E   8   8   LDA #$80
07:E430   8   8   STA $33           ; First pending command is $80.
07:E432   8   8   LDA #$B3
07:E434   8   8   STA $16
07:E436   8   8   LDA #$FF
07:E438   8   8   STA $10
07:E43A   8   8   STZ $18
07:E43C   8   8   REP #$20
07:E43E  16   8   LDA #$85B9
07:E441  16   8   STA $31           ; Set +$31 to $85B9 and fall into the update.
07:E443  16   8   SEP #$20
```

### 07:E445

Check parent before consuming the command.

```asm
; Source    M   X   Instruction       Interpretation
07:E445   8   8   JSR $E4C2
07:E448   8   8   BNE $07:E44F      ; If the parent is valid, process the command.
07:E44A   8   8   LDA #$04
07:E44C   8   8   STA $01           ; Invalid parent selects release.
07:E44E   8   8   RTL
```

### 07:E44F

Consume a pending animation change.

```asm
; Source    M   X   Instruction       Interpretation
07:E44F   8   8   LDA $33
07:E451   8   8   BPL $07:E45B      ; Only commands with bit seven set request a restart.
07:E453   8   8   AND #$7F
07:E455   8   8   STA $33           ; Clear that bit in the mailbox.
07:E457   8   8   JSL $08C690       ; Start sequence zero or one from the low bits.
07:E45B   8   8   JSL $08C673       ; Continue the sequence.
07:E45F   8   8   JML $08C9B8
```

### 07:E463

Release the sibling.

```asm
; Source    M   X   Instruction       Interpretation
07:E463   8   8   JML $00DB5C       ; Clear only its own slot.
```

### 07:E4C2

Check the $31 parent link.

```asm
; Source    M   X   Instruction       Interpretation
07:E4C2   8   8   REP #$10
07:E4C4   8  16   LDX $0C
07:E4C6   8  16   LDA $0000,X
07:E4C9   8  16   BEQ $07:E4DE      ; Reject an inactive slot.
07:E4CB   8  16   LDA $000A,X
07:E4CE   8  16   CMP #$2E
07:E4D0   8  16   BNE $07:E4DE      ; Reject an ID other than $2E.
07:E4D2   8  16   LDA $0001,X
07:E4D5   8  16   CMP #$04
07:E4D7   8  16   BEQ $07:E4DE      ; Reject lifecycle four even while the parent is allocated.
07:E4D9   8  16   SEP #$10          ; Restore byte indexes and return nonzero.
07:E4DB   8   8   LDA #$01
07:E4DD   8   8   RTS
```

### 07:E4DE

Signal an invalid parent.

```asm
; Source    M   X   Instruction       Interpretation
07:E4DE   8  16   SEP #$12          ; SEP sets the zero flag and restores byte indexes.
07:E4E0   8   8   RTS
```

### 80:D018

Type 1 object dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; ID $10 selects the word at $F673.
```

### 80:F72B

Type 1 ID $10 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F72B   8   8   JSL $03EAC3       ; Call the effect handler in bank $03.
80:F72F   8   8   RTS
```

### 03:EAC3

Initialize the effect using a four-byte definition.

```asm
; Source    M   X   Instruction       Interpretation
03:EAC3   8   8   LDA $01
03:EAC5   8   8   BNE $03:EB03      ; Initialized effects dispatch the retained action.
03:EAC7   8   8   INC $01
03:EAC9   8   8   LDA $0B
03:EACB   8   8   STZ $0B           ; Consume and clear the subtype.
03:EACD   8   8   ASL A
03:EACE   8   8   ASL A
03:EACF   8   8   TAY
03:EAD0   8   8   LDA $E7EF,Y       ; Read the first definition byte at four times the saved subtype.
03:EAD3   8   8   TAX
03:EAD4   8   8   LDA #$02
03:EAD6   8   8   STA $7F82FE
03:EADA   8   8   LDA $7F8200,X
03:EADE   8   8   STA $18
03:EAE0   8   8   LDA $11
03:EAE2   8   8   BIT #$0E
03:EAE4   8   8   BNE $03:EAF2
03:EAE6   8   8   AND #$70
03:EAE8   8   8   STA $11
03:EAEA   8   8   LDA $7F8300,X
03:EAEE   8   8   AND #$0F
03:EAF0   8   8   TSB $11
03:EAF2   8   8   LDA $E7F2,Y
03:EAF5   8   8   STA $12           ; Set +$12 from byte three.
03:EAF7   8   8   LDA $E7F0,Y
03:EAFA   8   8   STA $16           ; Set +$16 from byte one.
03:EAFC   8   8   LDA $E7F1,Y
03:EAFF   8   8   JML $08C690       ; Start the sequence from byte two.
```

### 03:EB03

Select the effect action.

```asm
; Source    M   X   Instruction       Interpretation
03:EB03   8   8   LDX $02
03:EB05   8   8   JMP ($EB08,X)     ; +$02 equal to $14 selects the parent-following handler.
```

### 03:EBF7

Follow the linked body using its saved integer position.

```asm
; Source    M   X   Instruction       Interpretation
03:EBF7   8   8   REP #$30
03:EBF9  16  16   LDX $0C           ; Use +$0C as a slot index.
03:EBFB  16  16   LDA $0005,X
03:EBFE  16  16   SEC
03:EBFF  16  16   SBC $0022,X       ; Parent X minus prior X.
03:EC02  16  16   CLC
03:EC03  16  16   ADC $05
03:EC05  16  16   STA $05           ; Add that difference to effect X.
03:EC07  16  16   LDA $0008,X
03:EC0A  16  16   SEC
03:EC0B  16  16   SBC $0024,X       ; Parent Y minus prior Y.
03:EC0E  16  16   CLC
03:EC0F  16  16   ADC $08
03:EC11  16  16   STA $08           ; Add that difference to effect Y.
03:EC13  16  16   SEP #$30
03:EC15   8   8   LDA $0F
03:EC17   8   8   BPL $03:EC1D      ; A negative +$0F selects release.
03:EC19   8   8   JML $00DB5C       ; Slot-only release leaves the linked parent intact.
```

### 03:EC1D

Continue the linked effect.

```asm
; Source    M   X   Instruction       Interpretation
03:EC1D   8   8   JSL $00D859       ; Call the position service then advance the sequence.
03:EC21   8   8   JML $08C673
```

### 00:DB8B

Locate the native event stream.

```asm
; Source    M   X   Instruction       Interpretation
00:DB8B   8   8   PHB
00:DB8C   8   8   PHD
00:DB8D   8   8   PHP
00:DB8E   8   8   REP #$20
00:DB90  16   8   LDA #$0000
00:DB93  16   8   TCD
00:DB94  16   8   SEP #$30
00:DB96   8   8   LDA #$29          ; Select bank $29.
00:DB98   8   8   PHA
00:DB99   8   8   PLB
00:DB9A   8   8   LDA $1FAD         ; Double the stage ID.
00:DB9D   8   8   ASL A
00:DB9E   8   8   TAX
00:DB9F   8   8   REP #$20
00:DBA1  16   8   LDA $D3D1,X       ; Stage $04 reads the word $E28E at $29:D3D9.
00:DBA4  16   8   STA $10
```

### 00:DD66

Copy selected event properties into the slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DD66   8  16   LDA ($18),Y
00:DD68   8  16   INY
00:DD69   8  16   STA $0008,X       ; Copy little-endian Y to +$08.
00:DD6C   8  16   LDA ($18),Y
00:DD6E   8  16   INY
00:DD6F   8  16   STA $0009,X
00:DD72   8  16   LDA ($18),Y
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; Copy ID to +$0A.
00:DD78   8  16   LDA ($18),Y
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; Copy subtype to +$0B.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Use thirteen bits of X.
00:DD88   8  16   STA $0006,X
00:DD8B   8  16   INC $0000,X
00:DD8E   8  16   REP #$20
00:DD90  16  16   LDA $14
00:DD92  16  16   STA $000C,X       ; Save a word pointing to the working event row.
```

### 00:D957

Apply acceleration before the position step.

```asm
; Source    M   X   Instruction       Interpretation
00:D957   8   8   PHP
00:D958   8   8   REP #$20
00:D95A  16   8   CLC
00:D95B  16   8   LDA $1E
00:D95D  16   8   AND #$00FF
00:D960  16   8   ADC $1C
00:D962  16   8   STA $1C           ; Add the unsigned +$1E byte to vertical velocity.
00:D964  16   8   SEC
00:D965  16   8   LDA $1F
00:D967  16   8   AND #$00FF
00:D96A  16   8   SBC $1A
00:D96C  16   8   EOR #$FFFF
00:D96F  16   8   INC A
00:D970  16   8   STA $1A           ; Subtract the +$1F byte from horizontal velocity.
00:D972  16   8   BRA $00:D9B0      ; Continue with M16.
```

### 00:D9B0

Integrate the two fixed-point coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Add horizontal velocity to the low two position bytes.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Propagate the signed carry into the high X byte.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C
00:D9CC  16   8   STA $07           ; Subtract vertical velocity, including the Y fraction.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Propagate the signed borrow into the high Y byte.
00:D9E1   8   8   PLP               ; Restore caller flags before RTL.
```

### 00:E26D

Publish the transform owner unless $1F3A is set.

```asm
; Source    M   X   Instruction       Interpretation
00:E26D   8   8   PHP
00:E26E   8   8   SEP #$30
00:E270   8   8   LDA $1F3A
00:E273   8   8   BNE $00:E289      ; A nonzero gate skips all writes.
00:E275   8   8   REP #$20
00:E277  16   8   LDA $1E9D
00:E27A  16   8   STA $1EBA         ; Save the previous horizontal scroll.
00:E27D  16   8   LDA $1EA0
00:E280  16   8   STA $1EBC         ; Save the previous vertical scroll.
00:E283  16   8   TDC
00:E284  16   8   STA $1F42         ; Store the current direct page in $1F42.
00:E287  16   8   SEP #$20
00:E289   8   8   PLP
```

### 00:CF21

Guard the transform consumer.

```asm
; Source    M   X   Instruction       Interpretation
00:CF21   8   8   LDX $1F2B
00:CF24   8   8   BNE $00:CF2F      ; A nonzero $1F2B bypasses this call group.
00:CF26   8   8   JSR $DDDC
00:CF29   8   8   JSR $D228         ; Consume the published owner.
00:CF2C   8   8   JSR $DEDC
```

### 00:D228

Apply the published origin and anchors.

```asm
; Source    M   X   Instruction       Interpretation
00:D228   8   8   REP #$31
00:D22A  16  16   LDX $1F42
00:D22D  16  16   BEQ $00:D24D      ; Skip an empty link.
00:D22F  16  16   LDA $0012,X
00:D232  16  16   ADC $1E5D
00:D235  16  16   SEC
00:D236  16  16   SBC $0005,X
00:D239  16  16   STA $1E9D         ; Horizontal scroll equals camera X plus anchor X minus parent X.
00:D23C  16  16   LDA $0014,X
00:D23F  16  16   CLC
00:D240  16  16   ADC $1E60
00:D243  16  16   SEC
00:D244  16  16   SBC $0008,X
00:D247  16  16   STA $1EA0         ; Vertical scroll equals camera Y plus anchor Y minus parent Y.
00:D24A  16  16   STZ $1F42         ; Consume the owner link.
00:D24D  16  16   SEP #$30
00:D24F   8   8   RTS
```

### 08:DFA9

Alternate periodic preset.

```asm
; Source    M   X   Instruction       Interpretation
08:DFA9   8   8   PHP
08:DFAA   8   8   SEP #$30
08:DFAC   8   8   LDX #$03          ; Select X three and Y one before entering the common writer.
08:DFAE   8   8   LDY #$01
08:DFB0   8   8   BRA $08:DFB5
```

### 08:DFB2

Store the periodic request.

```asm
; Source    M   X   Instruction       Interpretation
08:DFB2   8   8   PHP
08:DFB3   8   8   SEP #$30
08:DFB5   8   8   STA $1E8A         ; Save A in $1E8A.
08:DFB8   8   8   STX $1E93         ; Save X in $1E93.
08:DFBB   8   8   STY $1E8F         ; Copy Y to $1E8F and $1E91.
08:DFBE   8   8   STY $1E91
08:DFC1   8   8   STZ $1E95
08:DFC4   8   8   LDA #$02
08:DFC6   8   8   TSB $1E88         ; Set bit one of $1E88.
08:DFC9   8   8   PLP
```

### 08:DBE4

Resolve the player request with the equipment gate.

```asm
; Source    M   X   Instruction       Interpretation
08:DBE4   8   8   PHP
08:DBE5   8   8   SEP #$30
08:DBE7   8   8   INC $0A08         ; Increment the response count.
08:DBEA   8   8   LDA #$08
08:DBEC   8   8   STA $0A07
08:DBEF   8   8   LDA #$8E
08:DBF1   8   8   STA $0A7B
08:DBF4   8   8   LDA #$80
08:DBF6   8   8   TRB $0A7D
08:DBF9   8   8   LDA $09FE         ; Read the requested amount.
08:DBFC   8   8   BEQ $08:DC2F
08:DBFE   8   8   STA $0000
08:DC01   8   8   LDA $1FD0
08:DC04   8   8   BIT #$04          ; Test bit two of $1FD0.
08:DC06   8   8   BEQ $08:DC0B
08:DC08   8   8   JSR $DA15         ; Reduce the request when set.
08:DC0B   8   8   LDA $09FF
08:DC0E   8   8   AND #$7F
08:DC10   8   8   SEC
08:DC11   8   8   SBC $0000         ; Subtract from the low seven HP bits.
08:DC14   8   8   STA $09FF
08:DC17   8   8   BEQ $08:DC1B
08:DC19   8   8   BPL $08:DC2F
08:DC1B   8   8   STZ $09FF         ; Clear HP on a zero or negative result.
08:DC1E   8   8   LDA #$8C
08:DC20   8   8   STA $0A7B
08:DC23   8   8   LDA #$80
08:DC25   8   8   TRB $0A7D
08:DC28   8   8   LDA #$80
08:DC2A   8   8   TSB $09FF         ; Set bit seven again.
08:DC2D   8   8   PLP
```

### 08:DC2F

Return from nonlethal damage.

```asm
; Source    M   X   Instruction       Interpretation
08:DC2F   8   8   LDA #$80
08:DC31   8   8   TSB $09FF         ; Set bit seven of the HP byte on this branch too.
08:DC34   8   8   LDA #$0D
08:DC36   8   8   JSL $008549
08:DC3A   8   8   PLP
```

### 08:DA15

Reduce damage with a minimum of one.

```asm
; Source    M   X   Instruction       Interpretation
08:DA15   8   8   LDA $0000
08:DA18   8   8   DEC A             ; Subtract one.
08:DA19   8   8   CMP #$01
08:DA1B   8   8   BCS $08:DA1F
08:DA1D   8   8   LDA #$01          ; Enforce a minimum amount of one.
08:DA1F   8   8   CMP #$05
08:DA21   8   8   BCC $08:DA24
08:DA23   8   8   DEC A             ; Subtract a second point if the first result was at least five. Requests 8 and $7F become 6 and $7D.
08:DA24   8   8   STA $0000
08:DA27   8   8   RTS
```

### 00:DB4B

Release the working row when the parent has a link.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10
00:DB4F   8  16   LDX $0C
00:DB51   8  16   BEQ $00:DB5C      ; Skip the row write for a zero pointer.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB
00:DB58   8  16   STZ $0000,X       ; Clear a byte in bank $7E.
00:DB5B   8  16   PLB
```

### 00:DB5C

Clear the slot header.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8  16   REP #$20          ; The parent falls through with X16. Children can enter directly with X8. Only the accumulator width matters here.
00:DB5E  16  16   STZ $00
00:DB60  16  16   STZ $02
00:DB62  16  16   STZ $0E           ; Clear the word at +$0E.
00:DB64  16  16   SEP #$20
00:DB66   8  16   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-actor-gas-pipe.md`
- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-code/x2/x2-wheel-gator.md`
- `docs/bosses/X2.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/04.xlevel`

## Open questions

- Rising hazard is a functional label. No canonical object name or equivalent managed controller was established. The packed row and level archive confirm placement only. Slot admission, entry timing, sound, visual appearance and final player outcomes require runtime evidence.
- Compare +$1C and the 24-bit Y coordinate around the clamp with post-move parent minus player Y equal to 191, 192 and -1. Expect the override for 192 and wrapped -1. On the next moving visit a stored $0180 gives $0181 before the cap. Trace alternate callers or external writes before treating the slowdown as unreachable in every context.
- Compare x=$028F and $0290 on setup, $031F and $0320 on the final wait, $048F and $0490 while active. At contact trace initial player minus parent Y of 0, 256 and 257 with $0A62 clear and set. On allocation pressure check the unchecked child writes through $1F53. No emulation or live parity test was run.
