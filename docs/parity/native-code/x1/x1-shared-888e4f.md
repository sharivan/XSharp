# X1 — Sting Chameleon aerial tongue aim, 32-visit retest and attack markers

X1 USA v1.0, $88:8E4F at headerless file offset $040E4F. Four ordered inclusive overlap probes return the first direction. On pursuit success $88:8AB1 loads $0C, going straight to the 32-visit hold. It bypasses the separate $0A brighten entry in x1-sting-chameleon. A miss at the final retest preserves the previous direction while refreshing facing. Actual tongue contact uses different boxes. The managed pursuit success path waits 64 visits before retesting. A separate consumer test enters $88:8BCF (file $040BCF) with both orientations, an explicit direction and an off-target player. Counting selection as call one, ground script seven reads $86:C77B on calls 18 through 21. Air scripts 12 through 15 use the odd marker on calls 9 and 10 and the next even marker on 11 through 14. The descriptor is $86:C77F plus four times the decremented marker. Both orientations reach all four bytes at each of the nine addresses through the actual rectangle comparator. The attack-only counts exclude the selection call in the earlier timing convention.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 2 | Action and nested byte offset. | `88:870E`, `88:8959`, `88:8AB3`, `88:8AD3`, `88:8BCF` |
| Actor direct page | +$0F | 1 | Current contact marker. | `88:8C0D`, `88:8C5B` |
| Actor direct page | +$11 | 1 | Facing bit six. | `84:ACA0`, `84:ACB0` |
| Actor direct page | +$20 | 2 | Terrain, aim or contact descriptor in bank $86. | `88:8A80`, `88:8E58`, `88:8E6B`, `88:8E7E`, `88:8E91`, `88:8C4E`, `88:8C86` |
| Actor direct page | +$2F | 1 | Airborne flag. | `88:8BDC` |
| Actor direct page | +$34 | 1 | Countdown. | `88:8A0B`, `88:8A74`, `88:8AB7`, `88:8AC6` |
| Actor direct page | +$37 | 1 | Hidden flag. | `88:8ADA` |
| Actor direct page | +$38 | 1 | Failed pursuits, then completed attacks. | `88:8A95`, `88:8BDA`, `88:8C16`, `88:8C64` |
| Actor direct page | +$39 | 1 | First successful direction, optionally replaced by final retest. | `88:8AAF`, `88:8ACF`, `88:8BF5` |
| Low WRAM | $0BAD | 2 | Player X. | `84:ACA4`, `88:89E5` |
| Low WRAM | $0BC8 | 2 | Player +$20 supplies the partner descriptor to the shared overlap test. | `88:8E5D`, `88:8E70`, `88:8E83`, `88:8E96` |
| Aerial contact $86:C77F | +$00 | 4 | Marker 1. Signed center (-21, 15) facing left, radii (8, 20). | `88:8C4B`, `88:8C52` |
| Aerial contact $86:C77F | +$04 | 4 | Marker 2. Signed center (-38, 49) facing left, radii (8, 20). | `88:8C4B`, `88:8C52` |
| Aerial contact $86:C77F | +$08 | 4 | Marker 3. Signed center (-31, 10) facing left, radii (15, 14). | `88:8C4B`, `88:8C52` |
| Aerial contact $86:C77F | +$0C | 4 | Marker 4. Signed center (-60, 37) facing left, radii (15, 10). | `88:8C4B`, `88:8C52` |
| Aerial contact $86:C77F | +$10 | 4 | Marker 5. Signed center (-39, 2) facing left, radii (19, 10). | `88:8C4B`, `88:8C52` |
| Aerial contact $86:C77F | +$14 | 4 | Marker 6. Signed center (-74, 26) facing left, radii (19, 10). | `88:8C4B`, `88:8C52` |
| Aerial contact $86:C77F | +$18 | 4 | Marker 7. Signed center (-41, -12) facing left, radii (23, 4). | `88:8C4B`, `88:8C52` |
| Aerial contact $86:C77F | +$1C | 4 | Marker 8. Signed center (-80, -12) facing left, radii (23, 4). | `88:8C4B`, `88:8C52` |
| Group $23 at $AF:B44B | +$000E | 2 | Selector $07. Add the word to the group base for $AF:B527. Initial duration 4, marker $00 and image $16. | `88:8BE2`, `88:8C71` |
| Group $23 at $AF:B44B | +$0018 | 2 | Selector $0C. Add the word to the group base for $AF:B576. Initial duration 2, marker $00 and image $21. | `88:8BFA`, `88:8C24` |
| Group $23 at $AF:B44B | +$001A | 2 | Selector $0D. Add the word to the group base for $AF:B599. Initial duration 2, marker $00 and image $21. | `88:8BFA`, `88:8C24` |
| Group $23 at $AF:B44B | +$001C | 2 | Selector $0E. Add the word to the group base for $AF:B5BC. Initial duration 2, marker $00 and image $21. | `88:8BFA`, `88:8C24` |
| Group $23 at $AF:B44B | +$001E | 2 | Selector $0F. Add the word to the group base for $AF:B5DF. Initial duration 2, marker $00 and image $21. | `88:8BFA`, `88:8C24` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:87C1` | `59 89` | `88` | `88:8959` | `88:8710` | Hidden movement. |
| `88:87C7` | `CF 8B` | `88` | `88:8BCF` | `88:8710` | Tongue action. |
| `88:8966` | `77 8A` | `88` | `88:8A77` | `88:895B` | Pursuit. |
| `88:8968` | `44 8A` | `88` | `88:8A44` | `88:895B` | Separate brighten. |
| `88:896A` | `C0 8A` | `88` | `88:8AC0` | `88:895B` | Retest hold. |
| `88:896C` | `44 8A` | `88` | `88:8A44` | `88:895B` | Unsuccessful reveal. |
| `88:896E` | `DD 8A` | `88` | `88:8ADD` | `88:895B` | End cloak. |
| `88:8970` | `6A 8A` | `88` | `88:8A6A` | `88:895B` | Pursuit wait. |
| `88:8BD4` | `DA 8B` | `88` | `88:8BDA` | `88:8BD1` | Offset $00. Start. |
| `88:8BD6` | `09 8C` | `88` | `88:8C09` | `88:8BD1` | Offset $02. Air. |
| `88:8BD8` | `57 8C` | `88` | `88:8C57` | `88:8BD1` | Offset $04. Ground. |
| `88:8A7E` | `71 C7` | `86` | `86:C771` | `88:8A7D` | Terrain descriptor. |
| `88:8E56` | `9F C7` | `86` | `86:C79F` | `88:8E55` | Direction 1. Signed center (-29, 32) facing left, radii (10, 22). Mirror X for bit six. Compare integers inclusively. |
| `88:8E69` | `A3 C7` | `86` | `86:C7A3` | `88:8E68` | Direction 2. Signed center (-43, 24) facing left, radii (18, 14). Mirror X for bit six. Compare integers inclusively. |
| `88:8E7C` | `A7 C7` | `86` | `86:C7A7` | `88:8E7B` | Direction 3. Signed center (-52, 11) facing left, radii (30, 10). Mirror X for bit six. Compare integers inclusively. |
| `88:8E8F` | `AB C7` | `86` | `86:C7AB` | `88:8E8E` | Direction 4. Signed center (-52, -12) facing left, radii (30, 8). Mirror X for bit six. Compare integers inclusively. |
| `88:8C84` | `7B C7` | `86` | `86:C77B` | `88:8C83` | Ground contact. |
| `88:8C4C` | `7F C7` | `86` | `86:C77F` | `88:8C4B` | Eight aerial contact descriptors, four bytes each. |
| `88:8A78` | `0A 82 82` | encoded | `82:820A` | `88:8A77` | Move before aiming. |
| `88:8A85` | `BE 91 84` | encoded | `84:91BE` | `88:8A84` | Resolve terrain. |
| `88:8A89` | `4F 8E` | `88` | `88:8E4F` | `88:8A88` | First aim. |
| `88:8A8E` | `EA 8E 84` | encoded | `84:8EEA` | `88:8A8D` | Miss only, advance pose. |
| `88:8AA8` | `A2 88 80` | encoded | `80:88A2` | `88:8AA7` | CPU request $76. |
| `88:8AAD` | `E1 89` | `88` | `88:89E1` | `88:8AAC` | Compute another pursuit. |
| `88:8ABC` | `A2 88 80` | encoded | `80:88A2` | `88:8ABB` | CPU request $76. |
| `88:8A45` | `2F 8D` | `88` | `88:8D2F` | `88:8A44` | Update effect. |
| `88:8A48` | `AB 8D` | `88` | `88:8DAB` | `88:8A47` | Recover colors. |
| `88:8AC1` | `2F 8D` | `88` | `88:8D2F` | `88:8AC0` | Update effect. |
| `88:8AC4` | `AB 8D` | `88` | `88:8DAB` | `88:8AC3` | Recover colors. |
| `88:8ACB` | `4F 8E` | `88` | `88:8E4F` | `88:8ACA` | Refresh facing and aim. |
| `88:8E50` | `9B AC 84` | encoded | `84:AC9B` | `88:8E4F` | Refresh bit six using unsigned player X, equality faces right. |
| `88:8E5E` | `0E 9C 84` | encoded | `84:9C0E` | `88:8E5D` | Shared inclusive box test, as in x1-actor-lift-cannon. |
| `88:8E71` | `0E 9C 84` | encoded | `84:9C0E` | `88:8E70` | Test player overlap. |
| `88:8E84` | `0E 9C 84` | encoded | `84:9C0E` | `88:8E83` | Test player overlap. |
| `88:8E97` | `0E 9C 84` | encoded | `84:9C0E` | `88:8E96` | Last inclusive overlap. |
| `88:8BE3` | `07 8F 84` | encoded | `84:8F07` | `88:8BE2` | Ground selector seven. |
| `88:8BE9` | `A2 88 80` | encoded | `80:88A2` | `88:8BE8` | CPU request $7C. |
| `88:8BED` | `9B AC 84` | encoded | `84:AC9B` | `88:8BEC` | Face player. |
| `88:8BFB` | `07 8F 84` | encoded | `84:8F07` | `88:8BFA` | Start attack. |
| `88:8C01` | `A2 88 80` | encoded | `80:88A2` | `88:8C00` | CPU request $7C. |
| `88:8C0A` | `EA 8E 84` | encoded | `84:8EEA` | `88:8C09` | Advance before reading marker. |
| `88:8C1D` | `4F 8E` | `88` | `88:8E4F` | `88:8C1C` | Retry immediately. |
| `88:8C25` | `07 8F 84` | encoded | `84:8F07` | `88:8C24` | Restart sequence. |
| `88:8C2B` | `A2 88 80` | encoded | `80:88A2` | `88:8C2A` | CPU request $7C. |
| `88:8C32` | `86 90 84` | encoded | `84:9086` | `88:8C31` | Draw once. |
| `88:8C53` | `03 9B 84` | encoded | `84:9B03` | `88:8C52` | Contact service, separate from aim. |
| `88:8C58` | `EA 8E 84` | encoded | `84:8EEA` | `88:8C57` | Advance. |
| `88:8C6B` | `A4 8E` | `88` | `88:8EA4` | `88:8C6A` | Ground aim uses carry and one rectangle in x1-shared-888ea4. |
| `88:8C72` | `07 8F 84` | encoded | `84:8F07` | `88:8C71` | Restart selector seven. |
| `88:8C78` | `A2 88 80` | encoded | `80:88A2` | `88:8C77` | CPU request $7C. |
| `88:8C8B` | `03 9B 84` | encoded | `84:9B03` | `88:8C8A` | Contact service. |
| `AF:A069` | `4B B4 AF` | encoded | `AF:B44B` | `88:8BFA` | Group $23. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:870E

Actor $0A D, DBR $86, M8/X8, binary mode.

```asm
; Source    M   X   Instruction       Interpretation
88:870E   8   8   LDX $02
88:8710   8   8   JSR ($87BD,X)     ; Action four is hidden movement. Action ten is the tongue.
```

### 88:8959

Hidden movement.

```asm
; Source    M   X   Instruction       Interpretation
88:8959   8   8   LDX $03
88:895B   8   8   JMP ($895E,X)     ; Byte offsets. A pursuit hit writes twelve directly.
```

### 88:89E1

Set pursuit motion.

```asm
; Source    M   X   Instruction       Interpretation
88:89E1   8   8   REP #$20
88:89E3  16   8   LDA $05
88:89E5  16   8   CMP $0BAD
88:89E8  16   8   LDA #$FE00
88:89EB  16   8   BCS $88:89F2      ; Player X less than or equal to boss X chooses minus two, unlike the later aim tie.
88:89ED  16   8   LDA #$0200
88:89F0  16   8   LDX #$40
88:89F2  16   8   STA $1A           ; Horizontal 8.8 speed.
88:89F4  16   8   LDA $08
88:89F6  16   8   SEC
88:89F7  16   8   SBC $1E50
88:89FA  16   8   SEC
88:89FB  16   8   SBC #$0080
88:89FE  16   8   ASL A
88:89FF  16   8   ASL A
88:8A00  16   8   ASL A
88:8A01  16   8   STA $1C           ; Upward = (Y - camera top - 128) times eight.
88:8A03  16   8   SEP #$20
88:8A05   8   8   LDA #$12
88:8A07   8   8   STA $03           ; Offset $12.
88:8A09   8   8   LDA #$20
88:8A0B   8   8   STA $34           ; Delay 32.
88:8A0D   8   8   LDA #$40
88:8A0F   8   8   TRB $11
88:8A11   8   8   LDX $1B
88:8A13   8   8   BMI $88:8A17
88:8A15   8   8   TSB $11           ; Set facing bit only for positive speed.
88:8A17   8   8   RTS
```

### 88:8A6A

Offset $12.

```asm
; Source    M   X   Instruction       Interpretation
88:8A6A   8   8   DEC $34
88:8A6C   8   8   BNE $88:8A76
88:8A6E   8   8   LDA #$08
88:8A70   8   8   STA $03           ; At expiry enter eight.
88:8A72   8   8   LDA #$20
88:8A74   8   8   STA $34           ; Seed 32 pursuit visits.
88:8A76   8   8   RTS
```

### 88:8A77

Offset eight.

```asm
; Source    M   X   Instruction       Interpretation
88:8A77   8   8   JSL $82820A       ; Move before aiming.
88:8A7B   8   8   REP #$20
88:8A7D  16   8   LDA #$C771
88:8A80  16   8   STA $20           ; Body descriptor for terrain.
88:8A82  16   8   SEP #$20
88:8A84   8   8   JSL $8491BE       ; Resolve terrain.
88:8A88   8   8   JSR $8E4F         ; First aim.
88:8A8B   8   8   BNE $88:8AAF      ; Branch on low A nonzero.
88:8A8D   8   8   JSL $848EEA       ; Miss only, advance pose.
88:8A91   8   8   DEC $34           ; Miss consumes pursuit time.
88:8A93   8   8   BNE $88:8ABF
88:8A95   8   8   INC $38           ; Count completed unsuccessful pursuits.
88:8A97   8   8   LDA $38
88:8A99   8   8   CMP #$03
88:8A9B   8   8   BCC $88:8AAC      ; Retry before three.
88:8A9D   8   8   LDA #$0E
88:8A9F   8   8   STA $03           ; At three, enter $0E instead.
88:8AA1   8   8   LDA #$20
88:8AA3   8   8   STA $34
88:8AA5   8   8   LDA #$76
88:8AA7   8   8   JSL $8088A2       ; CPU request $76.
88:8AAB   8   8   RTS
```

### 88:8AAC

Retry.

```asm
; Source    M   X   Instruction       Interpretation
88:8AAC   8   8   JMP $89E1         ; Compute another pursuit.
```

### 88:8AAF

Successful pursuit.

```asm
; Source    M   X   Instruction       Interpretation
88:8AAF   8   8   STA $39           ; Remember direction one through four.
88:8AB1   8   8   LDA #$0C          ; Immediate $0C, skipping the separate brighten offset $0A.
88:8AB3   8   8   STA $03
88:8AB5   8   8   LDA #$20
88:8AB7   8   8   STA $34           ; Exactly one 32-visit hold.
88:8AB9   8   8   LDA #$76
88:8ABB   8   8   JSL $8088A2       ; CPU request $76.
88:8ABF   8   8   RTS
```

### 88:8A44

Separate brighten handler in x1-sting-chameleon. Entry at $0A would add another wait.

```asm
; Source    M   X   Instruction       Interpretation
88:8A44   8   8   JSR $8D2F         ; Update effect.
88:8A47   8   8   JSR $8DAB         ; Recover colors.
88:8A4A   8   8   DEC $34
88:8A4C   8   8   BNE $88:8A56
88:8A4E   8   8   INC $03           ; Advance by two on timeout.
88:8A50   8   8   INC $03
88:8A52   8   8   LDA #$20
88:8A54   8   8   STA $34           ; Reload 32.
88:8A56   8   8   RTS
```

### 88:8AC0

Offset twelve.

```asm
; Source    M   X   Instruction       Interpretation
88:8AC0   8   8   JSR $8D2F         ; Update effect.
88:8AC3   8   8   JSR $8DAB         ; Recover colors.
88:8AC6   8   8   DEC $34           ; Predecrement, retest at zero.
88:8AC8   8   8   BNE $88:8ADC
88:8ACA   8   8   JSR $8E4F         ; Refresh facing and aim.
88:8ACD   8   8   BEQ $88:8AD1      ; Miss keeps +$39.
88:8ACF   8   8   STA $39
88:8AD1   8   8   LDA #$0A
88:8AD3   8   8   STA $02           ; Commit action ten even on miss.
88:8AD5   8   8   STZ $03
88:8AD7   8   8   STZ $00C1         ; Clear effect and hidden flags.
88:8ADA   8   8   STZ $37
88:8ADC   8   8   RTS
```

### 88:8ADD

Unsuccessful route at offset sixteen.

```asm
; Source    M   X   Instruction       Interpretation
88:8ADD   8   8   STZ $02           ; Return to action zero.
88:8ADF   8   8   STZ $03
88:8AE1   8   8   STZ $00C1
88:8AE4   8   8   STZ $37
88:8AE6   8   8   RTS
```

### 88:8E4F

Aerial aim.

```asm
; Source    M   X   Instruction       Interpretation
88:8E4F   8   8   JSL $84AC9B       ; Refresh bit six using unsigned player X, equality faces right.
88:8E53   8   8   REP #$10
88:8E55   8  16   LDX #$C79F
88:8E58   8  16   STX $20           ; Direction one.
88:8E5A   8  16   LDX #$0BA8        ; X16 = player direct page.
88:8E5D   8  16   JSL $849C0E       ; Shared inclusive box test, as in x1-actor-lift-cannon.
88:8E61   8  16   BCC $88:8E68      ; Carry clear, try the next.
88:8E63   8  16   SEP #$10
88:8E65   8   8   LDA #$01          ; Return low A one and Z clear.
88:8E67   8   8   RTS
```

### 88:8E68

Direction 2.

```asm
; Source    M   X   Instruction       Interpretation
88:8E68   8  16   LDX #$C7A3
88:8E6B   8  16   STX $20           ; Replace actor descriptor.
88:8E6D   8  16   LDX #$0BA8
88:8E70   8  16   JSL $849C0E       ; Test player overlap.
88:8E74   8  16   BCC $88:8E7B      ; Fall through to the return only on carry set.
88:8E76   8  16   SEP #$10
88:8E78   8   8   LDA #$02
88:8E7A   8   8   RTS
```

### 88:8E7B

Direction 3.

```asm
; Source    M   X   Instruction       Interpretation
88:8E7B   8  16   LDX #$C7A7
88:8E7E   8  16   STX $20           ; Replace actor descriptor.
88:8E80   8  16   LDX #$0BA8
88:8E83   8  16   JSL $849C0E       ; Test player overlap.
88:8E87   8  16   BCC $88:8E8E      ; Fall through to the return only on carry set.
88:8E89   8  16   SEP #$10
88:8E8B   8   8   LDA #$03
88:8E8D   8   8   RTS
```

### 88:8E8E

Final direction or miss.

```asm
; Source    M   X   Instruction       Interpretation
88:8E8E   8  16   LDX #$C7AB
88:8E91   8  16   STX $20           ; Keep this descriptor even on a miss.
88:8E93   8  16   LDX #$0BA8
88:8E96   8  16   JSL $849C0E       ; Last inclusive overlap.
88:8E9A   8  16   SEP #$10          ; Restore byte indexes.
88:8E9C   8   8   BCC $88:8EA1
88:8E9E   8   8   LDA #$04
88:8EA0   8   8   RTS               ; All hits return M8/X8, X = $A8, low A one through four, C set, N and Z clear.
```

### 88:8EA1

No direction.

```asm
; Source    M   X   Instruction       Interpretation
88:8EA1   8   8   LDA #$00
88:8EA3   8   8   RTS               ; Miss returns low A zero, Z set, N and C clear. Y, D and DBR preserved throughout. V is scratch.
```

### 84:AC9B

Aim facing.

```asm
; Source    M   X   Instruction       Interpretation
84:AC9B   8   8   PHP
84:AC9C   8   8   SEP #$20
84:AC9E   8   8   LDA #$40
84:ACA0   8   8   TRB $11           ; Clear bit six.
84:ACA2   8   8   REP #$20
84:ACA4  16   8   LDA $0BAD
84:ACA7  16   8   SEC
84:ACA8  16   8   SBC $05           ; C = player X >= actor X.
84:ACAA  16   8   SEP #$20
84:ACAC   8   8   LDA #$00
84:ACAE   8   8   ROR A             ; Rotate carry into bit seven.
84:ACAF   8   8   LSR A
84:ACB0   8   8   TSB $11           ; Merge bit six.
84:ACB2   8   8   PLP               ; Restore caller P.
```

### 84:ACB3

Facing exit.

```asm
; Source    M   X   Instruction       Interpretation
84:ACB3   8   8   RTL               ; Return.
```

### 88:8BCF

Tongue action.

```asm
; Source    M   X   Instruction       Interpretation
88:8BCF   8   8   LDX $03
88:8BD1   8   8   JMP ($8BD4,X)     ; Ground and air share the same entry.
```

### 88:8BDA

Start.

```asm
; Source    M   X   Instruction       Interpretation
88:8BDA   8   8   STZ $38           ; Reset repeat count.
88:8BDC   8   8   LDA $2F
88:8BDE   8   8   BNE $88:8BF5      ; Nonzero airborne flag branches to $8BF5.
88:8BE0   8   8   LDA #$07
88:8BE2   8   8   JSL $848F07       ; Ground selector seven.
88:8BE6   8   8   LDA #$7C
88:8BE8   8   8   JSL $8088A2       ; CPU request $7C.
88:8BEC   8   8   JSL $84AC9B       ; Face player.
88:8BF0   8   8   LDA #$04
88:8BF2   8   8   STA $03           ; Ground active at offset four.
88:8BF4   8   8   RTS
```

### 88:8BF5

Aerial start.

```asm
; Source    M   X   Instruction       Interpretation
88:8BF5   8   8   LDA $39
88:8BF7   8   8   CLC
88:8BF8   8   8   ADC #$0B          ; Selector = saved direction plus eleven.
88:8BFA   8   8   JSL $848F07       ; Start attack.
88:8BFE   8   8   LDA #$7C
88:8C00   8   8   JSL $8088A2       ; CPU request $7C.
88:8C04   8   8   LDA #$02
88:8C06   8   8   STA $03           ; Offset two.
88:8C08   8   8   RTS
```

### 88:8C09

Airborne.

```asm
; Source    M   X   Instruction       Interpretation
88:8C09   8   8   JSL $848EEA       ; Advance before reading marker.
88:8C0D   8   8   LDA $0F
88:8C0F   8   8   BEQ $88:8C56      ; Zero skips.
88:8C11   8   8   BPL $88:8C43      ; Positive gives the contact box index.
88:8C13   8   8   LDA $38
88:8C15   8   8   INC A
88:8C16   8   8   STA $38           ; Negative means completion. Count one action.
88:8C18   8   8   CMP #$03
88:8C1A   8   8   BCS $88:8C2F      ; No further aim on the third.
88:8C1C   8   8   JSR $8E4F         ; Retry immediately.
88:8C1F   8   8   BEQ $88:8C2F
88:8C21   8   8   CLC
88:8C22   8   8   ADC #$0B          ; Use returned direction directly without rewriting +$39.
88:8C24   8   8   JSL $848F07       ; Restart sequence.
88:8C28   8   8   LDA #$7C
88:8C2A   8   8   JSL $8088A2       ; CPU request $7C.
88:8C2E   8   8   RTS
```

### 88:8C2F

Miss or third completion.

```asm
; Source    M   X   Instruction       Interpretation
88:8C2F   8   8   STZ $03
88:8C31   8   8   JSL $849086       ; Draw once.
88:8C35   8   8   AND #$0F
88:8C37   8   8   CMP #$08
88:8C39   8   8   BCS $88:8C3E      ; High half of low nibble starts cloak.
88:8C3B   8   8   STZ $02           ; Low half returns to zero.
88:8C3D   8   8   RTS
```

### 88:8C3E

High draw.

```asm
; Source    M   X   Instruction       Interpretation
88:8C3E   8   8   LDA #$02
88:8C40   8   8   STA $02           ; Enter cloak.
88:8C42   8   8   RTS
```

### 88:8C43

Positive marker.

```asm
; Source    M   X   Instruction       Interpretation
88:8C43   8   8   DEC A             ; Convert one-based marker to zero-based.
88:8C44   8   8   ASL A
88:8C45   8   8   ASL A
88:8C46   8   8   REP #$21
88:8C48  16   8   AND #$00FF
88:8C4B  16   8   ADC #$C77F        ; Add four times index to $C77F.
88:8C4E  16   8   STA $20
88:8C50  16   8   SEP #$20
88:8C52   8   8   JSL $849B03       ; Contact service, separate from aim.
88:8C56   8   8   RTS
```

### 88:8C57

Ground active.

```asm
; Source    M   X   Instruction       Interpretation
88:8C57   8   8   JSL $848EEA       ; Advance.
88:8C5B   8   8   LDA $0F
88:8C5D   8   8   BEQ $88:8C8E
88:8C5F   8   8   BPL $88:8C81      ; Positive marker selects fixed ground contact.
88:8C61   8   8   LDA $38
88:8C63   8   8   INC A
88:8C64   8   8   STA $38
88:8C66   8   8   CMP #$03
88:8C68   8   8   BCS $88:8C7C      ; At most three completions.
88:8C6A   8   8   JSR $8EA4         ; Ground aim uses carry and one rectangle in x1-shared-888ea4.
88:8C6D   8   8   BCC $88:8C7C
88:8C6F   8   8   LDA #$07
88:8C71   8   8   JSL $848F07       ; Restart selector seven.
88:8C75   8   8   LDA #$7C
88:8C77   8   8   JSL $8088A2       ; CPU request $7C.
88:8C7B   8   8   RTS
```

### 88:8C7C

Ground end.

```asm
; Source    M   X   Instruction       Interpretation
88:8C7C   8   8   STZ $02           ; Clear action and substep without a draw.
88:8C7E   8   8   STZ $03
88:8C80   8   8   RTS
```

### 88:8C81

Positive ground marker.

```asm
; Source    M   X   Instruction       Interpretation
88:8C81   8   8   REP #$20
88:8C83  16   8   LDA #$C77B
88:8C86  16   8   STA $20           ; Ground descriptor.
88:8C88  16   8   SEP #$20
88:8C8A   8   8   JSL $849B03       ; Contact service.
88:8C8E   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-sting-chameleon.md`
- `docs/parity/native-code/x1/x1-actor-lift-cannon.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-pool-f793-11.md`
- `XSharp.Bosses.X1/Controllers/StingChameleonControl.cs`
- `XSharp.Bosses.X1/Controllers/ChameleonContact.cs`
- `XSharp.Bosses.X1/Chameleon.cs`
- `XSharp.Tests/X1StingChameleonControlTests.cs`
- `tools/parity/test_x1_banks07_08.py`
- `tools/parity/test_x1_chameleon_tables.py`
- `tools/parity/native_x1_chameleon_tables.py`

## Open questions

- Regression case. With player descriptor $A552, relative (+29, +32) passes multiple aim boxes. Direction one wins. Move to (-90, +90) before the retest. After 32 more visits the action is ten, facing left with direction one retained. Visit 33 selects twelve. Each aerial run lasts 22 ticks after selection, offering contact on 8..9 and 10..13 with successive markers. Ground lasts 56 with contact 17..20. Both stop after three completions.
- StingChameleonControl.AimTongue and ChameleonContact use the same first-match order and separate contact shapes. In the historical XSharp source pursuit success enters RevealForTongue for 32 and then TongueWait for 32. X1StingChameleonControlTests.PursuitKeepsFirstMatchingTongueDirectionAcrossAnEmptyRetarget advances 64 + 1 before checking selector twelve. The traced native path takes 32 + 1. Review this transition separately from the volley reveal and the unsuccessful pursuit exit. Revision cd6a24c2 removes the extra 32-call wait. The address and marker probes do not measure the revised controller in a running encounter.
- Probes run the action dispatcher with terrain and damage services substituted. The retest includes both native effect routines. Verify complete frame scheduling and actual hit eligibility in gameplay. The managed adapter can use a mounted vehicle hurtbox. Native aim here indexes $0BA8 directly. This evidence is specific to X1.
