# X3 — Volt Catfish projectile variants and owner links

Static X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. ID $27 belongs to the $F8D8 projectile table, outside the stage placement families. The Volt Catfish controller requests one of six even variant offsets. Initialization, live behavior and cleanup dispatch independently through the primary state. The volleys report side contact on the first hit, then use different signals to coordinate the pull and finisher. A full pool stops the current request without undoing earlier children or synthesizing a signal. The pulse executes its own service sequence and then returns to the common one. Entry widths are byte A and byte indexes from the projectile scan. Slot addresses use word indexes.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile | +$00 | 1 | Activity. Variants 2, 4 and $0A also set bit 6. Only bit 7 permits restricted updates. | `13:F1C1`, `08:AEA9`, `08:AEBA`, `08:AF8F`, `80:DC87` |
| Projectile | +$01 | 1 | Primary even offset. Init 0 becomes 2. Removal 4 releases on its own visit. | `13:F1C9`, `08:AE6A`, `08:AE7D`, `08:AFDF`, `02:D935` |
| Projectile | +$02 | 1 | Volley or finisher substep in twos. For columns it is a one-shot latch. | `08:AE7F`, `08:B060`, `08:B087`, `08:B0E8`, `08:B135` |
| Projectile | +$03 | 1 | Cleared on entry and set to 2 by the shared launch. Its subsequent use is unresolved. | `08:AE81`, `08:AF0A` |
| Projectile | +$04 | 3 | X fraction then little-endian pixel word. Only the integer word is copied from the owner. | `13:F1EA`, `02:D795`, `02:D7A2`, `08:B11B` |
| Projectile | +$07 | 3 | Y fraction then integer word. Return correction writes only the low integer byte. | `13:F1EF`, `02:D7AB`, `08:B185`, `08:B189` |
| Projectile | +$0A | 1 | Projectile ID $27. | `13:F1C6`, `80:DCB9` |
| Projectile | +$0B | 1 | Byte offsets 0, 2, 4, 6, 8, $0A for single, first volley, second volley, finisher, pulse and column. | `08:AE83`, `08:AFE2`, `13:F17B`, `13:F14C` |
| Projectile | +$0E | 1 | Submission writes $81 in range or zero outside. The dispatcher clears only bit 7. | `80:DCB7`, `02:D658`, `02:D65F`, `08:B0FD`, `08:B165` |
| Projectile | +$0F | 1 | Script flag bit 7 enables column script 9. | `08:B131`, `08:B133` |
| Projectile | +$11 | 1 | Facing is bit 6 on launch. Attached columns force $2B. | `13:F1E3`, `08:AEC4`, `08:B126` |
| Projectile | +$12 | 1 | Presentation list offset 4 or 6. | `08:AF0E`, `08:AF42`, `02:D663` |
| Projectile | +$16 | 1 | Script family equals owner family plus one. | `13:F1D9` |
| Projectile | +$18 | 1 | Copied owner byte without transformation. | `13:F1D3` |
| Projectile | +$1A | 2 | Signed horizontal 8.8 velocity. Volley return negates the entire word. | `08:AED0`, `08:B07D`, `02:D793` |
| Projectile | +$1C | 2 | Signed upward 8.8 velocity. Positive speed is subtracted from Y. | `08:AEE4`, `08:AF77`, `02:D7A9` |
| Projectile | +$1E | 2 | Separate unsigned vertical and horizontal acceleration bytes. Pulse writes $40 vertically. | `08:AF7B`, `02:D6FC`, `02:D70A` |
| Projectile | +$20 | 2 | Descriptor in data bank $06. $EFF7 has centered radii 6,6. $F001 has 6,24. | `08:AF00`, `08:AF36`, `08:AF5F`, `08:AF9B`, `08:AF9F` |
| Projectile | +$22 | 4 | Pre-update integer X and Y snapshots during normal dispatch. | `80:DCAD`, `80:DCB1` |
| Projectile | +$26 | 1 | Contact damage 2 normally, 6 for finishers, 4 for columns. | `08:AF06`, `08:AF3C`, `08:AF93` |
| Projectile | +$27 | 1 | Initial health normally matches contact damage. Columns start with 32. | `08:AF08`, `08:AF3E`, `08:AF97` |
| Projectile | +$28 | 1 | Receiver selector changes from 3 at reservation to $16 during ownership transfer. | `02:D8FC`, `13:F1CE` |
| Projectile | +$2B | 1 | Terrain contact. Bits 0 and 1 indicate sides, bit 2 floor and bit 3 ceiling. | `08:B00D`, `08:B027`, `08:B045`, `08:B049` |
| Projectile | +$30 | 1 | Countdown in primary 6. Column initialization clears it. | `08:AFA5`, `08:AFB1` |
| Projectile | +$38 | 1 | Countdown starts at 40 and reloads to ten for delayed return. | `08:AF12`, `08:B067`, `08:B083`, `08:B096` |
| Projectile | +$3A | 1 | Volley index 2 to 0, finisher 1 to 0, column 0 to 1. Selects vertical speed or offset. | `13:F197`, `13:F167`, `13:F127`, `13:F13A`, `08:AEDA` |
| Projectile | +$3B | 1 | Single-shot wall latch. | `08:AED8`, `08:AFFF`, `08:B013` |
| Projectile | +$3E | 2 | Owner slot address from TDC. Used for signal writes, tracking and return checks. | `13:F1F3`, `08:B052`, `08:B09F`, `08:B106` |
| Owner | +$03 | 1 | Volley substep. Value $0A enables the first volley return. | `13:EE69`, `08:B06E` |
| Owner | +$0F | 1 | Owner script bit 6 releases the finisher pair. | `08:B0DD`, `08:B0E2` |
| Owner | +$39 | 1 | Descending group index while allocating a volley or finishers. | `13:F155`, `13:F185`, `13:F1A4` |
| Owner | +$3C | 1 | Accumulated signals. Mask 1 is a wall, 2 the second volley acknowledgement and 4 a returned first shot. | `13:EDF4`, `08:B059`, `08:B0C8`, `08:B0AC`, `13:EE2C`, `13:EE63`, `13:EE74` |
| WRAM | $1F26 | 1 | Nonzero restricts the projectile scan. | `80:D9B4`, `80:DC6B`, `80:DC99` |
| WRAM | $1F54 | 3 | Encounter primary, action and substep gates read as separate bytes. Distinct from the link at +$3E. | `08:AFC3`, `08:AFCA`, `08:B06E`, `08:B128` |
| ROM $06 | $F00D | 12 | Three signed X pairs of -24 and +24. Facing selects the second word when set. | `08:AEF0` |
| ROM $06 | $F019 | 6 | Signed launch Y words +16, -24, -24. | `08:AEF8` |
| ROM $06 | $F01F | 8 | Finisher index 0 uses +8 and -8, index 1 uses -8 and +8. | `08:AF26` |
| ROM $06 | $F027 | 16 | Eight signed X and upward Y integer byte pairs from (-5,4) through (-2,7), then (2,7) through (5,4). Fractions come from independent draws. | `08:AF63`, `08:AF68`, `08:AF6D`, `08:AF73` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F926` | `FC F9` | `80` | `80:F9FC` | `80:DCBD` | Entry $27 at $F8D8 + $4E in the projectile directory. |
| `80:F9FD` | `6A AE 08` | encoded | `08:AE6A` | `80:F9FC` | The three-byte JSL operand selects bank $08. |
| `08:AE6F` | `7B AE` | `08` | `08:AE7B` | `08:AE6C` | Primary offset 0. |
| `08:AE71` | `C3 AF` | `08` | `08:AFC3` | `08:AE6C` | Primary offset 2. |
| `08:AE73` | `6C B1` | `08` | `08:B16C` | `08:AE6C` | Primary offset 4. |
| `08:AE75` | `AD AF` | `08` | `08:AFAD` | `08:AE6C` | Primary offset 6. |
| `08:AE77` | `B9 AF` | `08` | `08:AFB9` | `08:AE6C` | Primary offset 8. |
| `08:AE79` | `BF AF` | `08` | `08:AFBF` | `08:AE6C` | Primary offset 10. |
| `08:AE88` | `94 AE` | `08` | `08:AE94` | `08:AE85` | Initializer at variant offset 0. |
| `08:AE8A` | `A0 AE` | `08` | `08:AEA0` | `08:AE85` | Initializer at variant offset 2. |
| `08:AE8C` | `B1 AE` | `08` | `08:AEB1` | `08:AE85` | Initializer at variant offset 4. |
| `08:AE8E` | `15 AF` | `08` | `08:AF15` | `08:AE85` | Initializer at variant offset 6. |
| `08:AE90` | `4A AF` | `08` | `08:AF4A` | `08:AE85` | Initializer at variant offset 8. |
| `08:AE92` | `8D AF` | `08` | `08:AF8D` | `08:AE85` | Initializer at variant offset 10. |
| `08:AE98` | `C2 AE` | `08` | `08:AEC2` | `08:AE97` | Variant 0 launch. |
| `08:AEA5` | `C2 AE` | `08` | `08:AEC2` | `08:AEA4` | Variant 2 launch. |
| `08:AEB6` | `C2 AE` | `08` | `08:AEC2` | `08:AEB5` | Variant 4 launch. |
| `08:B16D` | `33 D9 02` | encoded | `02:D933` | `08:B16C` | Projectile release. |
| `08:AF4B` | `35 BE 04` | encoded | `04:BE35` | `08:AF4A` | First of three draws in a successful pulse initialization. |
| `08:AFF3` | `FF AF` | `08` | `08:AFFF` | `08:AFE4` | Active variant 0. |
| `08:AFF5` | `30 B0` | `08` | `08:B030` | `08:AFE4` | Active variant 2. |
| `08:AFF7` | `B6 B0` | `08` | `08:B0B6` | `08:AFE4` | Active variant 4. |
| `08:AFF9` | `D0 B0` | `08` | `08:B0D0` | `08:AFE4` | Active variant 6. |
| `08:AFFB` | `49 B1` | `08` | `08:B149` | `08:AFE4` | Active variant 8. |
| `08:AFFD` | `04 B1` | `08` | `08:B104` | `08:AFE4` | Active variant 10. |
| `08:B035` | `3B B0` | `08` | `08:B03B` | `08:B032` | First volley step 0. |
| `08:B037` | `6E B0` | `08` | `08:B06E` | `08:B032` | First volley step 2. |
| `08:B039` | `92 B0` | `08` | `08:B092` | `08:B032` | First volley step 4. |
| `08:B0BB` | `3B B0` | `08` | `08:B03B` | `08:B0B8` | Second volley step 0. |
| `08:B0BD` | `BF B0` | `08` | `08:B0BF` | `08:B0B8` | Second volley step 2. |
| `08:B0D5` | `D9 B0` | `08` | `08:B0D9` | `08:B0D2` | Finisher step 0. |
| `08:B0D7` | `F7 B0` | `08` | `08:B0F7` | `08:B0D2` | Finisher step 2. |
| `08:B0A2` | `70 B1 08` | encoded | `08:B170` | `08:B0A1` | Return-range helper with byte A and word X. |
| `13:F120` | `BF F1` | `13` | `13:F1BF` | `13:F11F` | Left column. |
| `13:F131` | `BF F1` | `13` | `13:F1BF` | `13:F130` | Right column. |
| `13:F148` | `BF F1` | `13` | `13:F1BF` | `13:F147` | Pulse. |
| `13:F15E` | `BF F1` | `13` | `13:F1BF` | `13:F15D` | Finisher. |
| `13:F179` | `BF F1` | `13` | `13:F1BF` | `13:F178` | Single shot. |
| `13:F18E` | `BF F1` | `13` | `13:F1BF` | `13:F18D` | First volley. |
| `13:F1AD` | `BF F1` | `13` | `13:F1BF` | `13:F1AC` | Second volley. |
| `13:F11A` | `DE D8 02` | encoded | `02:D8DE` | `13:F119` | Common projectile allocator. |
| `08:AEFE` | `F7 EF` | `06` | `06:EFF7` | `08:AEFD` | Immediate descriptor address for single and volleys, interpreted in DBR $06. |
| `08:AF34` | `01 F0` | `06` | `06:F001` | `08:AF33` | Taller descriptor for finishers in DBR $06. |
| `08:AF5D` | `F7 EF` | `06` | `06:EFF7` | `08:AF5C` | Pulse descriptor in DBR $06. |
| `08:AEF1` | `0D F0` | `06` | `06:F00D` | `08:AEF0` | X offsets by variant pair and facing. |
| `08:AEF9` | `19 F0` | `06` | `06:F019` | `08:AEF8` | Y offsets by variant. |
| `08:AF27` | `1F F0` | `06` | `06:F01F` | `08:AF26` | Finisher X offsets by index and facing. |
| `08:AF64` | `27 F0` | `06` | `06:F027` | `08:AF63` | Pulse speed pair base. Y uses the following byte. |
| `13:EDB1` | `70 F1` | `13` | `13:F170` | `13:EDB0` | Body request for variant 0. |
| `13:EE17` | `81 F1` | `13` | `13:F181` | `13:EE16` | Body request for variant 2. |
| `13:EE4E` | `A0 F1` | `13` | `13:F1A0` | `13:EE4D` | Body request for variant 4. |
| `13:EE83` | `51 F1` | `13` | `13:F151` | `13:EE82` | Body request for variant 6. |
| `13:EFA6` | `17 F1` | `13` | `13:F117` | `13:EFA5` | Body request for variant 10. |
| `13:EFF9` | `3F F1` | `13` | `13:F13F` | `13:EFF8` | Body request for variant 8. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DCA9

Normal projectile dispatch also shared by negative activity during the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Snapshot integer X before normal motion.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Snapshot integer Y.
80:DCB3  16   8   SEP #$20          ; Restricted negative slots enter here and skip both snapshots.
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear presentation bit 7.
80:DCB9   8   8   LDA $0A           ; Read projectile ID $27.
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Index the projectile word table by twice the ID.
```

### 80:F9FC

Bridge from the bank $80 update pass to the projectile in bank $08.

```asm
; Source    M   X   Instruction       Interpretation
80:F9FC   8   8   JSL $08AE6A       ; The long return lands at the RTS.
80:FA00   8   8   RTS               ; Return to the caller in bank $80.
```

### 08:AE6A

Primary phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:AE6A   8   8   LDX $01           ; Read an even byte offset in the current projectile.
08:AE6C   8   8   JMP ($AE6F,X)     ; Use the program-bank word at $AE6F + offset.
```

### 08:AE7B

Start a new projectile.

```asm
; Source    M   X   Instruction       Interpretation
08:AE7B   8   8   LDA #$02
08:AE7D   8   8   STA $01           ; Switch to active phase 2 for the next visit.
08:AE7F   8   8   STZ $02           ; Reset both substeps.
08:AE81   8   8   STZ $03
08:AE83   8   8   LDX $0B           ; The parent supplied the byte offset. No doubling here.
08:AE85   8   8   JMP ($AE88,X)     ; Select among six initializers.
```

### 08:AE94

Variant 0.

```asm
; Source    M   X   Instruction       Interpretation
08:AE94   8   8   LDY #$00
08:AE96   8   8   TYX
08:AE97   8   8   JSR $AEC2         ; Use offset zero for both position tables.
08:AE9A   8   8   LDA #$00
08:AE9C   8   8   JML $04B967       ; Initialize script 0.
```

### 08:AEA0

Variant 2.

```asm
; Source    M   X   Instruction       Interpretation
08:AEA0   8   8   LDY #$04
08:AEA2   8   8   LDX #$02
08:AEA4   8   8   JSR $AEC2         ; Use the second pair of X offsets and second Y word.
08:AEA7   8   8   LDA #$40
08:AEA9   8   8   TSB $00           ; Set activity bit 6.
08:AEAB   8   8   LDA #$01
08:AEAD   8   8   JML $04B967       ; Initialize script 1.
```

### 08:AEB1

Variant 4.

```asm
; Source    M   X   Instruction       Interpretation
08:AEB1   8   8   LDY #$08
08:AEB3   8   8   LDX #$04
08:AEB5   8   8   JSR $AEC2         ; Use the third X pair and third Y word.
08:AEB8   8   8   LDA #$40
08:AEBA   8   8   TSB $00           ; Set activity bit 6.
08:AEBC   8   8   LDA #$03
08:AEBE   8   8   JML $04B967       ; Initialize script 3.
```

### 08:AEC2

First three variants share directional launch.

```asm
; Source    M   X   Instruction       Interpretation
08:AEC2   8   8   LDA $11
08:AEC4   8   8   BIT #$40
08:AEC6   8   8   BEQ $08:AECE      ; Facing bit clear uses the first X word and negative speed.
08:AEC8   8   8   INY               ; Otherwise advance to the second word.
08:AEC9   8   8   INY
08:AECA   8   8   LDA #$03
08:AECC   8   8   BRA $08:AED0      ; Carry +3 into the speed store.
```

### 08:AECE

Seed signed 8.8 velocity.

```asm
; Source    M   X   Instruction       Interpretation
08:AECE   8   8   LDA #$FD          ; Negative horizontal speed is -3.
08:AED0   8   8   STA $1B           ; Write the integer speed byte.
08:AED2   8   8   STZ $1A
08:AED4   8   8   STZ $1D
08:AED6   8   8   STZ $1C
08:AED8   8   8   STZ $3B           ; Clear the variant 0 wall latch.
08:AEDA   8   8   LDA $3A
08:AEDC   8   8   BEQ $08:AEEC      ; Index zero keeps zero vertical velocity.
08:AEDE   8   8   BIT #$01
08:AEE0   8   8   BEQ $08:AEE8      ; Nonzero even index 2 moves down.
08:AEE2   8   8   LDA #$01
08:AEE4   8   8   STA $1D           ; Odd index 1 starts with upward speed +1. The integrator subtracts Y velocity.
08:AEE6   8   8   BRA $08:AEEC
```

### 08:AEE8

Set offsets and common properties.

```asm
; Source    M   X   Instruction       Interpretation
08:AEE8   8   8   LDA #$FF
08:AEEA   8   8   STA $1D           ; The lower outer shot starts at -1.
08:AEEC   8   8   REP #$21
08:AEEE  16   8   LDA $05
08:AEF0  16   8   ADC $F00D,Y       ; Read a signed X displacement using the variant pair and facing.
08:AEF3  16   8   STA $05
08:AEF5  16   8   LDA $08
08:AEF7  16   8   CLC
08:AEF8  16   8   ADC $F019,X       ; Read a signed Y displacement by variant.
08:AEFB  16   8   STA $08
08:AEFD  16   8   LDA #$EFF7
08:AF00  16   8   STA $20           ; Install the $EFF7 descriptor.
08:AF02  16   8   SEP #$20
08:AF04   8   8   LDA #$02
08:AF06   8   8   STA $26           ; Set +$26 and +$27 to 2.
08:AF08   8   8   STA $27
08:AF0A   8   8   STA $03           ; Initialize +$03 to 2 independently of substep +$02.
08:AF0C   8   8   LDA #$04
08:AF0E   8   8   STA $12           ; Write presentation byte 4.
08:AF10   8   8   LDA #$28
08:AF12   8   8   STA $38           ; Set the initial vertical-motion countdown to 40.
08:AF14   8   8   RTS
```

### 08:AF15

Variant 6.

```asm
; Source    M   X   Instruction       Interpretation
08:AF15   8   8   LDA $3A
08:AF17   8   8   ASL A
08:AF18   8   8   ASL A
08:AF19   8   8   TAY               ; Use four bytes per child index.
08:AF1A   8   8   LDA $11
08:AF1C   8   8   BIT #$40
08:AF1E   8   8   BEQ $08:AF22      ; Facing bit 6 selects which word of the pair.
08:AF20   8   8   INY
08:AF21   8   8   INY
08:AF22   8   8   REP #$21
08:AF24  16   8   LDA $05
08:AF26  16   8   ADC $F01F,Y       ; Add that signed displacement to the inherited X.
08:AF29  16   8   STA $05
08:AF2B  16   8   LDA $08
08:AF2D  16   8   SEC
08:AF2E  16   8   SBC #$0010        ; Start 16 pixels above the body.
08:AF31  16   8   STA $08
08:AF33  16   8   LDA #$F001
08:AF36  16   8   STA $20           ; Install the $F001 descriptor.
08:AF38  16   8   SEP #$20
08:AF3A   8   8   LDA #$06
08:AF3C   8   8   STA $26           ; Set +$26 and +$27 to 6.
08:AF3E   8   8   STA $27
08:AF40   8   8   LDA #$06
08:AF42   8   8   STA $12
08:AF44   8   8   LDA #$04
08:AF46   8   8   JML $04B967       ; Initialize script 4.
```

### 08:AF4A

Variant 8 consumes three random values at initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:AF4A   8   8   JSL $04BE35       ; First draw chooses one of eight velocity pairs.
08:AF4E   8   8   AND #$07
08:AF50   8   8   ASL A             ; Each pair occupies two bytes.
08:AF51   8   8   TAX
08:AF52   8   8   REP #$21
08:AF54  16   8   LDA $08
08:AF56  16   8   SEC
08:AF57  16   8   SBC #$0018        ; Start 24 pixels above the body.
08:AF5A  16   8   STA $08
08:AF5C  16   8   LDA #$EFF7
08:AF5F  16   8   STA $20           ; Install the $EFF7 descriptor.
08:AF61  16   8   SEP #$20
08:AF63   8   8   LDA $F027,X       ; Read horizontal and vertical integer velocity bytes.
08:AF66   8   8   STA $1B
08:AF68   8   8   LDA $F028,X
08:AF6B   8   8   STA $1D
08:AF6D   8   8   JSL $04BE35       ; Second draw sets the horizontal fraction.
08:AF71   8   8   STA $1A
08:AF73   8   8   JSL $04BE35       ; Third draw sets the vertical fraction.
08:AF77   8   8   STA $1C
08:AF79   8   8   LDA #$40
08:AF7B   8   8   STA $1E           ; Store acceleration $40.
08:AF7D   8   8   LDA #$02
08:AF7F   8   8   STA $26           ; Set +$26 and +$27 to 2.
08:AF81   8   8   STA $27
08:AF83   8   8   LDA #$06
08:AF85   8   8   STA $12
08:AF87   8   8   LDA #$0B
08:AF89   8   8   JML $04B967       ; Initialize script $0B.
```

### 08:AF8D

Variant $0A.

```asm
; Source    M   X   Instruction       Interpretation
08:AF8D   8   8   LDA #$40
08:AF8F   8   8   TSB $00           ; Set activity bit 6.
08:AF91   8   8   LDA #$04
08:AF93   8   8   STA $26           ; Write 4 to +$26.
08:AF95   8   8   LDA #$20
08:AF97   8   8   STA $27           ; Write 32 to +$27.
08:AF99   8   8   LDA #$01
08:AF9B   8   8   STA $20           ; Install $F001 one byte at a time.
08:AF9D   8   8   LDA #$F0
08:AF9F   8   8   STA $21
08:AFA1   8   8   LDA #$06
08:AFA3   8   8   STA $12
08:AFA5   8   8   STZ $30           ; Clear +$30.
08:AFA7   8   8   LDA #$08
08:AFA9   8   8   JML $04B967       ; Initialize script 8.
```

### 08:AFAD

Alternate primary state 6.

```asm
; Source    M   X   Instruction       Interpretation
08:AFAD   8   8   LDA $33
08:AFAF   8   8   BMI $08:AFB5      ; Negative +$33 goes straight to the service.
08:AFB1   8   8   DEC $30           ; Otherwise decrement the byte, including wrap from zero to $FF.
08:AFB3   8   8   BNE $08:AFC3      ; Continue active behavior while nonzero.
08:AFB5   8   8   JML $02DB3F       ; Transfer to the common service.
```

### 08:AFB9

Alternate primary state 8.

```asm
; Source    M   X   Instruction       Interpretation
08:AFB9   8   8   LDA #$02
08:AFBB   8   8   STA $01           ; Restore the active primary phase.
08:AFBD   8   8   BRA $08:AFC3      ; Run it immediately.
```

### 08:AFBF

Alternate primary state $0A.

```asm
; Source    M   X   Instruction       Interpretation
08:AFBF   8   8   JSL $02DDFE       ; Invoke the common helper, then fall through to the active gate.
```

### 08:AFC3

Active phase checks the encounter before variant updates.

```asm
; Source    M   X   Instruction       Interpretation
08:AFC3   8   8   LDA $1F54
08:AFC6   8   8   CMP #$04
08:AFC8   8   8   BEQ $08:AFDD      ; Owner phase 4 requests removal for all variants.
08:AFCA   8   8   LDA $1F55
08:AFCD   8   8   CMP #$0A
08:AFCF   8   8   BNE $08:AFE2      ; Otherwise continue normally unless $1F55 is $0A.
08:AFD1   8   8   LDA $0B
08:AFD3   8   8   BEQ $08:AFE2      ; Variant 0 is exempt from this second removal test.
08:AFD5   8   8   CMP #$02
08:AFD7   8   8   BNE $08:AFDD      ; Only variant 2 calls the additional service below.
08:AFD9   8   8   JSL $04D6E0       ; Invoke $04:D6E0 before marking for removal.
08:AFDD   8   8   LDA #$04
08:AFDF   8   8   STA $01           ; Set primary offset 4. Cleanup happens on another dispatch.
08:AFE1   8   8   RTL
```

### 08:B16C

Removal phase.

```asm
; Source    M   X   Instruction       Interpretation
08:B16C   8   8   JML $02D933       ; Release the current projectile through $02:D933.
```

### 08:AFE2

Every ordinary variant return continues through the common tail.

```asm
; Source    M   X   Instruction       Interpretation
08:AFE2   8   8   LDX $0B
08:AFE4   8   8   JSR ($AFF3,X)     ; Use the same byte offset as at initialization. Some handlers return with word indexes.
08:AFE7   8   8   JSL $02D636       ; Submit the projectile even if the handler just set phase 4.
08:AFEB   8   8   JSL $04CB31       ; Check contact.
08:AFEF   8   8   JML $04B94A       ; Advance the script, returning to the bridge.
```

### 08:AFFF

Single shot moves horizontally until a wall.

```asm
; Source    M   X   Instruction       Interpretation
08:AFFF   8   8   LDA $3B
08:B001   8   8   BNE $08:B01D      ; The latch redirects later calls to vertical motion.
08:B003   8   8   JSL $02D7F3       ; Integrate X only.
08:B007   8   8   JSL $04C0F7       ; Probe and correct terrain.
08:B00B   8   8   LDA $2B
08:B00D   8   8   BIT #$03
08:B00F   8   8   BEQ $08:B02F      ; Ignore contacts outside bits 0 and 1.
08:B011   8   8   LDA #$01
08:B013   8   8   STA $3B           ; Latch vertical movement.
08:B015   8   8   LDA #$03
08:B017   8   8   STA $1D           ; Set rise speed to +3 for subtraction from Y.
08:B019   8   8   STZ $1C
08:B01B   8   8   BRA $08:B02F
```

### 08:B01D

Single shot rises.

```asm
; Source    M   X   Instruction       Interpretation
08:B01D   8   8   JSL $02D812       ; Integrate Y only.
08:B021   8   8   JSL $04C0F7
08:B025   8   8   LDA $2B
08:B027   8   8   BIT #$08
08:B029   8   8   BEQ $08:B02F      ; Keep rising until contact bit 3.
08:B02B   8   8   LDA #$04
08:B02D   8   8   STA $01           ; Schedule removal.
08:B02F   8   8   RTS
```

### 08:B030

First volley.

```asm
; Source    M   X   Instruction       Interpretation
08:B030   8   8   LDX $02
08:B032   8   8   JMP ($B035,X)     ; Three offsets select flight, wait and delayed return.
```

### 08:B03B

Both volleys use the same outbound motion.

```asm
; Source    M   X   Instruction       Interpretation
08:B03B   8   8   JSL $02D78E       ; Add X velocity and subtract Y velocity.
08:B03F   8   8   JSL $04C0F7       ; Resolve the terrain sample.
08:B043   8   8   LDA $2B
08:B045   8   8   BIT #$07
08:B047   8   8   BEQ $08:B063      ; If bits 0 through 2 are clear, run the timer.
08:B049   8   8   BIT #$03
08:B04B   8   8   BNE $08:B050      ; A side wins over simultaneous bit 2.
08:B04D   8   8   STZ $1D           ; Bit 2 alone clears vertical speed high without decrementing the timer.
08:B04F   8   8   RTS
```

### 08:B050

A side hit signals the owner.

```asm
; Source    M   X   Instruction       Interpretation
08:B050   8   8   REP #$10
08:B052   8  16   LDX $3E           ; Fetch the word owner pointer.
08:B054   8  16   LDA $003C,X
08:B057   8  16   ORA #$01
08:B059   8  16   STA $003C,X       ; OR bit 0 into its existing signal byte.
08:B05C   8  16   SEP #$10
08:B05E   8   8   LDA #$02
08:B060   8   8   STA $02           ; Both volleys switch to substep 2. Their next dispatch differs.
08:B062   8   8   RTS
```

### 08:B063

Bound vertical motion.

```asm
; Source    M   X   Instruction       Interpretation
08:B063   8   8   LDA $38
08:B065   8   8   BEQ $08:B06D      ; A zero timer stays zero.
08:B067   8   8   DEC $38           ; Count only eligible movement passes.
08:B069   8   8   BNE $08:B06D
08:B06B   8   8   STZ $1D           ; On the fortieth such pass zero the high byte after motion.
08:B06D   8   8   RTS
```

### 08:B06E

First volley waits against the wall.

```asm
; Source    M   X   Instruction       Interpretation
08:B06E   8   8   LDA $1F56
08:B071   8   8   CMP #$0A
08:B073   8   8   BNE $08:B08F      ; Remain stationary until $1F56 reaches $0A.
08:B075   8   8   REP #$20
08:B077  16   8   LDA $1A
08:B079  16   8   EOR #$FFFF
08:B07C  16   8   INC A
08:B07D  16   8   STA $1A           ; Negate both velocity bytes as one word.
08:B07F  16   8   SEP #$20
08:B081   8   8   LDA #$0A
08:B083   8   8   STA $38           ; Load ten waits.
08:B085   8   8   LDA #$04
08:B087   8   8   STA $02           ; Select return substep 4.
08:B089   8   8   LDA #$02
08:B08B   8   8   JSL $04B967       ; Restart script 2.
08:B08F   8   8   SEP #$10
08:B091   8   8   RTS
```

### 08:B092

First volley return delay.

```asm
; Source    M   X   Instruction       Interpretation
08:B092   8   8   LDA $38
08:B094   8   8   BEQ $08:B099      ; Only a count already zero permits movement.
08:B096   8   8   DEC $38           ; Consume all ten visits, including 1 to 0.
08:B098   8   8   RTS
```

### 08:B099

Return and acknowledge.

```asm
; Source    M   X   Instruction       Interpretation
08:B099   8   8   JSL $02D7F3       ; Move along X before testing range.
08:B09D   8   8   REP #$10
08:B09F   8  16   LDX $3E
08:B0A1   8  16   JSL $08B170       ; Correct low-byte Y and compare low-byte X.
08:B0A5   8  16   BCS $08:B0B3      ; Carry set means at least eight units apart along X.
08:B0A7   8  16   LDA $003C,X
08:B0AA   8  16   ORA #$04
08:B0AC   8  16   STA $003C,X       ; OR bit 2 into owner signals.
08:B0AF   8  16   LDA #$04
08:B0B1   8  16   STA $01           ; Retire on the next dispatch.
08:B0B3   8  16   SEP #$10
08:B0B5   8   8   RTS
```

### 08:B0B6

Second volley.

```asm
; Source    M   X   Instruction       Interpretation
08:B0B6   8   8   LDX $02
08:B0B8   8   8   JMP ($B0BB,X)     ; Same outbound entry, distinct acknowledgement.
```

### 08:B0BF

Second volley adds its acknowledgement one visit after wall contact.

```asm
; Source    M   X   Instruction       Interpretation
08:B0BF   8   8   REP #$10
08:B0C1   8  16   LDX $3E
08:B0C3   8  16   LDA $003C,X
08:B0C6   8  16   ORA #$02
08:B0C8   8  16   STA $003C,X       ; OR bit 1 into the owner signals.
08:B0CB   8  16   LDA #$04
08:B0CD   8  16   STA $01           ; Schedule removal.
08:B0CF   8  16   RTS               ; Return with word indexes. The common tail starts with a long call.
```

### 08:B0D0

Finisher pair.

```asm
; Source    M   X   Instruction       Interpretation
08:B0D0   8   8   LDX $02
08:B0D2   8   8   JMP ($B0D5,X)     ; Select wait or ascent.
```

### 08:B0D9

Finisher waits for an owner script marker.

```asm
; Source    M   X   Instruction       Interpretation
08:B0D9   8   8   REP #$10
08:B0DB   8  16   LDX $3E
08:B0DD   8  16   LDA $000F,X       ; Read the linked owner's +$0F.
08:B0E0   8  16   SEP #$20
08:B0E2   8  16   BIT #$40
08:B0E4   8  16   BEQ $08:B0F6      ; Require bit 6.
08:B0E6   8  16   LDA #$02
08:B0E8   8  16   STA $02           ; Select ascent for the next call.
08:B0EA   8  16   LDA #$03
08:B0EC   8  16   STA $1D           ; Set +3 in the high velocity byte.
08:B0EE   8  16   STZ $1C
08:B0F0   8  16   LDA #$05
08:B0F2   8  16   JSL $04B967       ; Select script 5.
08:B0F6   8  16   RTS
```

### 08:B0F7

Finisher ascent.

```asm
; Source    M   X   Instruction       Interpretation
08:B0F7   8   8   JSL $02D812       ; Subtract Y velocity.
08:B0FB   8   8   LDA $0E
08:B0FD   8   8   BNE $08:B103      ; Test +$0E before the common presentation pass.
08:B0FF   8   8   LDA #$04
08:B101   8   8   STA $01           ; A zero byte schedules removal.
08:B103   8   8   RTS
```

### 08:B104

Charge columns follow the owner.

```asm
; Source    M   X   Instruction       Interpretation
08:B104   8   8   REP #$30
08:B106  16  16   LDX $3E           ; Load the owner's address.
08:B108  16  16   LDA $3A
08:B10A  16  16   AND #$0001
08:B10D  16  16   BEQ $08:B114      ; Use only index parity.
08:B10F  16  16   LDA #$0028
08:B112  16  16   BRA $08:B117      ; Odd selects +40.
```

### 08:B114

Track and service the attached column.

```asm
; Source    M   X   Instruction       Interpretation
08:B114  16  16   LDA #$FFD8        ; Even selects -40.
08:B117  16  16   CLC
08:B118  16  16   ADC $0005,X
08:B11B  16  16   STA $05           ; Store owner X plus the displacement.
08:B11D  16  16   LDA $0008,X
08:B120  16  16   STA $08           ; Track owner Y.
08:B122  16  16   SEP #$30
08:B124   8   8   LDA #$2B
08:B126   8   8   STA $11           ; Force flags $2B regardless of facing.
08:B128   8   8   LDA $1F55
08:B12B   8   8   BEQ $08:B144      ; Zero owner action schedules removal immediately.
08:B12D   8   8   LDA $02
08:B12F   8   8   BNE $08:B13D      ; Skip selection if already latched.
08:B131   8   8   LDA $0F
08:B133   8   8   BPL $08:B13D      ; Wait for script bit 7.
08:B135   8   8   INC $02           ; Latch the transition.
08:B137   8   8   LDA #$09
08:B139   8   8   JSL $04B967       ; Choose script 9.
08:B13D   8   8   JSL $04CB74       ; Check for incoming weapon hits.
08:B141   8   8   BMI $08:B144      ; A negative result schedules removal.
08:B143   8   8   RTS
```

### 08:B144

End an attached column.

```asm
; Source    M   X   Instruction       Interpretation
08:B144   8   8   LDA #$04
08:B146   8   8   STA $01           ; Schedule removal before returning to the common tail.
08:B148   8   8   RTS
```

### 08:B149

Pulse repeats the primary removal check.

```asm
; Source    M   X   Instruction       Interpretation
08:B149   8   8   LDA $1F54
08:B14C   8   8   CMP #$04
08:B14E   8   8   BNE $08:B153      ; The enclosing gate already excluded 4 under normal flow.
08:B150   8   8   STA $01
08:B152   8   8   RTL               ; This exceptional path uses RTL despite entry through an indexed JSR. Reachability is unresolved.
```

### 08:B153

Pulse performs a second set of services.

```asm
; Source    M   X   Instruction       Interpretation
08:B153   8   8   JSL $02D6F8       ; Apply acceleration before movement.
08:B157   8   8   JSL $04CB31       ; Check contact before submission.
08:B15B   8   8   JSL $02D636       ; Submit the pulse.
08:B15F   8   8   JSL $04B94A       ; Advance the script once here.
08:B163   8   8   LDA $0E
08:B165   8   8   BNE $08:B16B      ; Use the just-updated +$0E.
08:B167   8   8   LDA #$04
08:B169   8   8   STA $01           ; Schedule removal on zero.
08:B16B   8   8   RTS               ; Return to $08:AFE7 for another submission, contact check and script advance.
```

### 08:B170

Bytewise vertical correction.

```asm
; Source    M   X   Instruction       Interpretation
08:B170   8  16   REP #$10
08:B172   8  16   LDA $08
08:B174   8  16   SEC
08:B175   8  16   SBC $0008,X       ; Subtract only the low integer Y bytes.
08:B178   8  16   TAY               ; Keep the wrapped difference for the sign test.
08:B179   8  16   BCS $08:B17E      ; Carry indicates unsigned ordering. Negate on borrow to measure distance.
08:B17B   8  16   EOR #$FF
08:B17D   8  16   INC A
08:B17E   8  16   CMP #$04
08:B180   8  16   BCC $08:B18B      ; Skip correction below four.
08:B182   8  16   TYA
08:B183   8  16   BPL $08:B189      ; Use bit 7 of the wrapped difference for direction.
08:B185   8  16   INC $08           ; Increment the low byte alone.
08:B187   8  16   BRA $08:B18B
```

### 08:B189

Horizontal distance alone controls the acknowledgement.

```asm
; Source    M   X   Instruction       Interpretation
08:B189   8  16   DEC $08           ; For a nonnegative wrapped Y difference decrement the low byte alone.
08:B18B   8  16   LDA $05
08:B18D   8  16   SEC
08:B18E   8  16   SBC $0005,X       ; Subtract low integer X bytes.
08:B191   8  16   BCS $08:B196      ; Negate only on borrow.
08:B193   8  16   EOR #$FF
08:B195   8  16   INC A
08:B196   8  16   CMP #$08          ; Return carry clear for absolute low-byte distance 0 through 7.
08:B198   8  16   RTL
```

### 80:DC59

Ordinary update for eight projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318
80:DC5E  16   8   TCD               ; D addresses a $40-byte record.
80:DC5F  16   8   SEP #$30
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; Skip zero activity.
80:DC65   8   8   JSR $DCA9         ; Snapshot then dispatch.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; A change in $1F26 can switch to the restricted pass mid-scan.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040
80:DC73  16   8   CMP #$1518
80:DC76  16   8   BCC $80:DC5E      ; Continue to the exclusive end $1518.
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DC7B

Restricted update.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96      ; Skip zero activity.
80:DC87   8   8   BPL $80:DC8E      ; Positive slots only redraw. Bit 6 alone does not permit AI.
80:DC89   8   8   JSR $DCB3         ; Negative slots still dispatch.
80:DC8C   8   8   BRA $80:DC96
```

### 80:DC8E

Restricted redraw and advance.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; Require the prior presentation flag.
80:DC92   8   8   JSL $02D636       ; Submit without running the script.
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; Rejoin the normal pass when the selector clears.
80:DC9B   8   8   REP #$21
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040
80:DCA1  16   8   CMP #$1518
80:DCA4  16   8   BCC $80:DC80      ; Loop over the same pool.
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 02:D8DE

First-fit projectile reservation.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318        ; Scan $1318 to $1517 in $40-byte records.
02:D8E3  16  16   LDA $0000,X
02:D8E6  16  16   BEQ $02:D8F8      ; The whole activity and phase word must be zero.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; After eight failures X equals $1518.
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Report nonzero A with word indexes.
02:D8F7   8  16   RTL
```

### 02:D8F8

Successful reservation returns a word slot base in X.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Write default receiver 3 before the owner replaces it.
02:D8FF   8  16   SEP #$22          ; Set Z explicitly and leave indexes wide.
02:D901   8  16   RTL
```

### 02:D933

Release only the header and selected state words.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear activity and phase.
02:D937  16   8   STZ $02           ; Clear both substeps.
02:D939  16   8   STZ $0E           ; Clear presentation and script flags.
02:D93B  16   8   STZ $2C           ; The index and velocity bytes are outside this clear.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 13:F117

Request a pair of charge columns in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
13:F117   8   8   REP #$10
13:F119   8  16   JSL $02D8DE
13:F11D   8  16   BNE $13:F17E      ; A failed request skips the rest of the group.
13:F11F   8  16   JSR $F1BF
13:F122   8  16   LDA #$0A
13:F124   8  16   STA $000B,X
13:F127   8  16   STZ $003A,X       ; Column 0 is allocated first.
13:F12A   8  16   JSL $02D8DE
13:F12E   8  16   BNE $13:F17E      ; Keep column 0 on failure of the second attempt.
13:F130   8  16   JSR $F1BF
13:F133   8  16   LDA #$0A
13:F135   8  16   STA $000B,X
13:F138   8  16   LDA #$01
13:F13A   8  16   STA $003A,X       ; Column 1 completes the pair.
13:F13D   8  16   BRA $13:F17E
```

### 13:F13F

Request one pulse.

```asm
; Source    M   X   Instruction       Interpretation
13:F13F   8   8   REP #$10
13:F141   8  16   JSL $02D8DE
13:F145   8  16   BNE $13:F17E      ; Failure creates no child and cannot reach its RNG calls.
13:F147   8  16   JSR $F1BF
13:F14A   8  16   LDA #$08
13:F14C   8  16   STA $000B,X       ; Variant 8 needs no index write.
13:F14F   8  16   BRA $13:F17E
```

### 13:F151

Request the two finishers.

```asm
; Source    M   X   Instruction       Interpretation
13:F151   8   8   REP #$10
13:F153   8  16   LDA #$01
13:F155   8  16   STA $39           ; Start at index 1.
13:F157   8  16   JSL $02D8DE
13:F15B   8  16   BNE $13:F17E      ; Keep preceding successes on failure.
13:F15D   8  16   JSR $F1BF
13:F160   8  16   LDA #$06
13:F162   8  16   STA $000B,X       ; Select variant 6.
13:F165   8  16   LDA $39
13:F167   8  16   STA $003A,X
13:F16A   8  16   DEC $39
13:F16C   8  16   BPL $13:F157      ; Request index 0 last.
13:F16E   8  16   BRA $13:F17E
```

### 13:F170

Request a single shot and share the common exit.

```asm
; Source    M   X   Instruction       Interpretation
13:F170   8   8   REP #$10
13:F172   8  16   JSL $02D8DE
13:F176   8  16   BNE $13:F17E      ; A full pool returns without an acknowledgement.
13:F178   8  16   JSR $F1BF
13:F17B   8  16   STZ $000B,X       ; Set variant 0. No index is supplied.
13:F17E   8  16   SEP #$30          ; Restore byte registers for all six request routines.
13:F180   8   8   RTS
```

### 13:F181

Request first volley.

```asm
; Source    M   X   Instruction       Interpretation
13:F181   8   8   REP #$10
13:F183   8  16   LDA #$02
13:F185   8  16   STA $39           ; Begin at index 2.
13:F187   8  16   JSL $02D8DE
13:F18B   8  16   BNE $13:F17E      ; Stop on first allocation failure.
13:F18D   8  16   JSR $F1BF
13:F190   8  16   LDA #$02
13:F192   8  16   STA $000B,X       ; Set variant 2.
13:F195   8  16   LDA $39
13:F197   8  16   STA $003A,X       ; Assign descending indices 2, 1, 0.
13:F19A   8  16   DEC $39
13:F19C   8  16   BMI $13:F17E      ; Stop on underflow.
13:F19E   8  16   BRA $13:F187
```

### 13:F1A0

Request second volley.

```asm
; Source    M   X   Instruction       Interpretation
13:F1A0   8   8   REP #$10
13:F1A2   8  16   LDA #$02
13:F1A4   8  16   STA $39
13:F1A6   8  16   JSL $02D8DE
13:F1AA   8  16   BNE $13:F17E      ; Any partial volley remains allocated.
13:F1AC   8  16   JSR $F1BF
13:F1AF   8  16   LDA #$04
13:F1B1   8  16   STA $000B,X       ; Set variant 4.
13:F1B4   8  16   LDA $39
13:F1B6   8  16   STA $003A,X       ; Again assign 2, 1, 0.
13:F1B9   8  16   DEC $39
13:F1BB   8  16   BMI $13:F17E      ; Exit after index zero.
13:F1BD   8  16   BRA $13:F1A6
```

### 13:F1BF

Common owner-to-projectile transfer.

```asm
; Source    M   X   Instruction       Interpretation
13:F1BF   8  16   REP #$10
13:F1C1   8  16   INC $0000,X       ; Activate the newly acquired slot.
13:F1C4   8  16   LDA #$27
13:F1C6   8  16   STA $000A,X       ; Use ID $27 in the projectile pool.
13:F1C9   8  16   STZ $0001,X       ; Select initialization on first dispatch.
13:F1CC   8  16   LDA #$16
13:F1CE   8  16   STA $0028,X       ; Replace the default receiver with $16.
13:F1D1   8  16   LDA $18
13:F1D3   8  16   STA $0018,X       ; Copy the owner's shared byte.
13:F1D6   8  16   LDA $16
13:F1D8   8  16   INC A
13:F1D9   8  16   STA $0016,X       ; Use the next script family after the owner.
13:F1DC   8  16   LDA $11
13:F1DE   8  16   ORA $38
13:F1E0   8  16   CLC
13:F1E1   8  16   ADC #$02
13:F1E3   8  16   STA $0011,X       ; Flags equal (owner +$11 OR owner +$38) plus two.
13:F1E6   8  16   REP #$20
13:F1E8  16  16   LDA $05
13:F1EA  16  16   STA $0005,X       ; Copy integer X.
13:F1ED  16  16   LDA $08
13:F1EF  16  16   STA $0008,X       ; Copy integer Y.
13:F1F2  16  16   TDC
13:F1F3  16  16   STA $003E,X       ; Store owner D as a word back-reference.
13:F1F6  16  16   SEP #$20
13:F1F8   8  16   RTS
```

### 02:D6F8

Pulse acceleration precedes integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8   8   8   PHP
02:D6F9   8   8   REP #$20
02:D6FB  16   8   SEC
02:D6FC  16   8   LDA $1E
02:D6FE  16   8   AND #$00FF
02:D701  16   8   SBC $1C           ; Subtract old vertical velocity from unsigned +$1E.
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A
02:D707  16   8   STA $1C           ; Negate that result to get old velocity minus acceleration.
02:D709  16   8   SEC
02:D70A  16   8   LDA $1F
02:D70C  16   8   AND #$00FF
02:D70F  16   8   SBC $1A
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A           ; Horizontal velocity likewise loses unsigned +$1F.
02:D717  16   8   BRA $02:D78F      ; Continue at the shared integrator after its PHP.
```

### 02:D78E

Shared signed 8.8 integrator for volleys and pulses.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP               ; Direct calls save P. The pulse acceleration path already did so.
02:D78F   8   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A
02:D795  16   8   STA $04           ; Add velocity to X fraction and integer low byte.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Extend the sign and carry to the high byte.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C
02:D7AB  16   8   STA $07           ; Subtract velocity from Y fraction and integer low byte. Positive Y speed means ascent.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000
02:D7BE   8   8   STA $09           ; Extend the sign and borrow.
02:D7C0   8   8   PLP               ; Restore the caller's widths.
```

### 80:8038

Base data bank setup.

```asm
; Source    M   X   Instruction       Interpretation
80:8038   8   8   LDA #$06
80:803A   8   8   PHA
80:803B   8   8   PLB               ; PLB installs $06. Descriptor and launch table references below assume this normal DBR.
```

### 80:D9B1

Choose the projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D9B1   8   8   LDA $1F26
80:D9B4   8   8   BEQ $80:D9BB      ; Zero selects normal updates.
80:D9B6   8   8   JSR $DC7B         ; Nonzero selects the restricted pass.
80:D9B9   8   8   BRA $80:D9BE
```

### 80:D9BB

Normal pass entry.

```asm
; Source    M   X   Instruction       Interpretation
80:D9BB   8   8   JSR $DC59         ; Scan projectile records in ascending order.
```

### 13:EDB0

Single request from the body.

```asm
; Source    M   X   Instruction       Interpretation
13:EDB0   8   8   JSR $F170         ; Issue variant 0.
13:EDB3   8   8   LDA #$04
13:EDB5   8   8   STA $03           ; Continue irrespective of capacity.
13:EDB7   8   8   RTS
```

### 13:EDF4

Reset the volley signals.

```asm
; Source    M   X   Instruction       Interpretation
13:EDF4   8   8   STZ $3C           ; Discard all old acknowledgements before starting the first volley.
13:EDF6   8   8   LDA #$09
13:EDF8   8   8   JSL $04B967
13:EDFC   8   8   RTS
```

### 13:EE04

First volley request and transition to wait.

```asm
; Source    M   X   Instruction       Interpretation
13:EE04   8   8   LDA $3D
13:EE06   8   8   BNE $13:EE19      ; Skip the request if already latched.
13:EE08   8   8   LDA $0F
13:EE0A   8   8   BIT #$40
13:EE0C   8   8   BEQ $13:EE29      ; Wait for script bit 6.
13:EE0E   8   8   LDA #$3C
13:EE10   8   8   JSL $018000
13:EE14   8   8   INC $3D           ; Latch before trying the projectile pool.
13:EE16   8   8   JSR $F181         ; Request three variant 2 slots.
13:EE19   8   8   LDA $0F
13:EE1B   8   8   BPL $13:EE29      ; Stay in this substep until bit 7.
13:EE1D   8   8   LDA #$04
13:EE1F   8   8   STA $03           ; Now wait for the side hit.
13:EE21   8   8   STZ $3D
13:EE23   8   8   LDA #$00
13:EE25   8   8   JSL $04B967
13:EE29   8   8   RTS
```

### 13:EE2A

First owner acknowledgement.

```asm
; Source    M   X   Instruction       Interpretation
13:EE2A   8   8   LDA $3C
13:EE2C   8   8   AND #$01          ; Test signal bit 0 without consuming the remaining bits.
13:EE2E   8   8   BEQ $13:EE3A
13:EE30   8   8   LDA #$06
13:EE32   8   8   STA $03           ; Begin the second volley windup.
13:EE34   8   8   LDA #$08
13:EE36   8   8   JSL $04B967
13:EE3A   8   8   RTS
```

### 13:EE3B

Second volley request and transition to wait.

```asm
; Source    M   X   Instruction       Interpretation
13:EE3B   8   8   LDA $3D
13:EE3D   8   8   BNE $13:EE50      ; The latch also blocks repeated allocation on shortage.
13:EE3F   8   8   LDA $0F
13:EE41   8   8   BIT #$40
13:EE43   8   8   BEQ $13:EE60
13:EE45   8   8   LDA #$3D
13:EE47   8   8   JSL $018000
13:EE4B   8   8   INC $3D
13:EE4D   8   8   JSR $F1A0         ; Request three variant 4 slots.
13:EE50   8   8   LDA $0F
13:EE52   8   8   BPL $13:EE60
13:EE54   8   8   LDA #$08
13:EE56   8   8   STA $03           ; Substep 8 waits for bit 1.
13:EE58   8   8   STZ $3D
13:EE5A   8   8   LDA #$00
13:EE5C   8   8   JSL $04B967
13:EE60   8   8   RTS
```

### 13:EE61

Second owner acknowledgement.

```asm
; Source    M   X   Instruction       Interpretation
13:EE61   8   8   LDA $3C
13:EE63   8   8   BIT #$02          ; Require signal bit 1.
13:EE65   8   8   BEQ $13:EE71
13:EE67   8   8   LDA #$0A
13:EE69   8   8   STA $03           ; Set substep $0A, observed by the returning first volley.
13:EE6B   8   8   LDA #$0A
13:EE6D   8   8   JSL $04B967
13:EE71   8   8   RTS
```

### 13:EE72

Return acknowledgement.

```asm
; Source    M   X   Instruction       Interpretation
13:EE72   8   8   LDA $3C
13:EE74   8   8   BIT #$04          ; Test signal bit 2.
13:EE76   8   8   BEQ $13:EE8C      ; Without it continue the pull path.
13:EE78   8   8   LDA #$0C
13:EE7A   8   8   STA $03           ; Advance even if no slots remain.
13:EE7C   8   8   LDA #$3E
13:EE7E   8   8   JSL $018000
13:EE82   8   8   JSR $F151         ; Request the variant 6 pair.
13:EE85   8   8   LDA #$0C
13:EE87   8   8   JSL $04B967       ; Select script $0C, whose marker can release the pair.
13:EE8B   8   8   RTS
```

### 13:EFA5

Owner charge pair request.

```asm
; Source    M   X   Instruction       Interpretation
13:EFA5   8   8   JSR $F117         ; Request two variant $0A columns.
13:EFA8   8   8   RTS
```

### 13:EFF8

Owner pulse request.

```asm
; Source    M   X   Instruction       Interpretation
13:EFF8   8   8   JSR $F13F         ; Request a single variant 8 pulse.
13:EFFB   8   8   RTS
```

### 02:D636

Presentation window.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Reject unsigned X relative to camera plus 32 at or above 320.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Accept unsigned Y relative to camera plus 32 below 288.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; A rejected projectile clears the full presentation byte.
02:D65A   8   8   RTL
```

### 02:D65B

In-window submission.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Set bits 7 and 0. Clearing bit 7 on the next dispatch preserves the low bit.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Choose the submission list by +$12.
```

## Sources

- `docs/bosses/encounters/X3-VoltCatfish.md`
- `docs/parity/native-code/x3/x3-volt-catfish.md`
- `XSharp.Bosses.X3/Controllers/VoltCatfishControl.cs`
- `XSharp.Bosses.X3/Controllers/VoltCatfishProjectileControl.cs`
- `XSharp.Bosses.X3/VoltCatfishShot.cs`
- `XSharp.Bosses.X3/VoltCatfish.cs`
- `XSharp.Tests/X3VoltCatfishProjectileControlTests.cs`

## Open questions

- VoltCatfishShot.Launch constructs the controller immediately after allocation and its first OnThink skips Advance. The ROM defers initialization and pulse RNG to projectile dispatch. The exact ordering of concurrent RNG consumers and native slots has not been traced. The control tests cover representative timing boundaries in source only.
- Return correction INC/DEC only changes +$08 in the ROM. VoltCatfishProjectileControl.ReturnTo adjusts the full coordinate by one pixel. A low-byte wrap could separate them by a page. The return acknowledgement itself uses only the two X low bytes in both implementations. Reachability of that Y wrap is unknown.
- The release helper does not clear +$3A or +$1F. The single can read an old index while using X-only movement, and the pulse integrator reads horizontal acceleration even though its initializer only writes vertical acceleration. Other cleanup paths might establish zero. No stale-slot effect is claimed.
- The handler matches global $1F54..56 to owner phases by the body transitions and source mapping. The owner back-reference itself is explicit. Exact transitions into primary 6, 8 and $0A, exceptional pulse RTL, simultaneous weapon contacts and script marker timing have not been established dynamically.
