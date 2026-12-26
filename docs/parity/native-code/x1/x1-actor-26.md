# X1 — Sigma summons enemy $26 before his first battle

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No direct type 3 placement selects $26. Stage 12 decimal, index 1, places Sigma ($65) with parameter zero at (128,176). That controller allocates $26 through the 15-slot enemy allocator, retains its address at parent +$20, positions it and sets $1F3F. Sigma waits for that byte to clear. The spawned enemy initializes on its sixteenth eligible visit, fills a 32-point health counter, chooses attacks by distance and a random nibble, then clears $1F3F at the end of its defeat sequence. This is a concrete candidate for the missing Velguarder encounter in docs/bosses/X1.md. The code proves the parent and child relationship independently of the proposed visual identity. Byte widths follow the enemy dispatcher. Within each phase the explicit REP and SEP instructions govern word fields and long calls to allocation services return byte A and word indexes.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy $26 in D, $0E68 + $40 * i, i=0..14 | +$01 | 1 | Even byte offset for main dispatch. | `82:C833`, `82:C8F2`, `82:C938` |
| Enemy $26 in D, $0E68 + $40 * i, i=0..14 | +$02 | 1 | Intro step, battle action or defeat step. Reused as a latch in phase zero. | `82:C840`, `82:C88B`, `82:C90C`, `82:D036` |
| Enemy $26 in D, $0E68 + $40 * i, i=0..14 | +$03 | 1 | Action-specific even step. The reaction launch tests the two bytes together. | `82:C9B4`, `82:CB90`, `82:CC71`, `82:D192` |
| Enemy $26 in D, $0E68 + $40 * i, i=0..14 | +$05 | 2 | Integer X. The parent sets 192. | `88:C4AB`, `82:C9E5` |
| Enemy $26 in D, $0E68 + $40 * i, i=0..14 | +$08 | 2 | Integer Y. During staging follows parent Y plus 17. | `88:C4B1`, `88:C4F4`, `88:C532` |
| Enemy $26 in D, $0E68 + $40 * i, i=0..14 | +$1A | 4 | Signed VX then upward VY words in 1/256 pixel units. | `82:CA32`, `82:CA41`, `82:D1D0` |
| Enemy $26 in D, $0E68 + $40 * i, i=0..14 | +$20 | 2 | DB-relative descriptor. The three ten-byte records start at $86:CD11, $CD1B and $CD25. | `82:C874`, `82:CA46`, `82:CBAF` |
| Enemy $26 in D, $0E68 + $40 * i, i=0..14 | +$27 | 1 | Health with low seven-bit value and high flag. Filling sets bit seven. | `82:C863`, `82:C8C7`, `82:C8E5`, `82:C929` |
| Enemy $26 in D, $0E68 + $40 * i, i=0..14 | +$28 | 1 | Combat response byte. | `82:C921`, `82:C964` |
| Enemy $26 in D, $0E68 + $40 * i, i=0..14 | +$34 | 1 | Saved mask of +$11 bits one through three. | `82:C857`, `82:C995` |
| Enemy $26 in D, $0E68 + $40 * i, i=0..14 | +$35 | 1 | Reused counter for initialization, attacks, delays and the 80-visit end. | `82:C848`, `82:CBCB`, `82:D04F`, `82:D0AD` |
| Enemy $26 in D, $0E68 + $40 * i, i=0..14 | +$36 | 2 | Action scratch. Byte holds random nibble or repeat flag. The running path uses a signed word. | `82:D14E`, `82:CCE1`, `82:CE57` |
| Enemy $26 in D, $0E68 + $40 * i, i=0..14 | +$38 | 1 | Response countdown with modulo-256 decrement. | `82:C918`, `82:C960`, `82:C99B` |
| Enemy $26 in D, $0E68 + $40 * i, i=0..14 | +$39 | 2 | Two bytes. Launch count and variant, projectile latches or horizontal and vertical distance classes. | `82:CA25`, `82:CD25`, `82:CEE9`, `82:CF09` |
| Enemy $26 in D, $0E68 + $40 * i, i=0..14 | +$3B | 1 | Suppress visibility during terminal effects. | `82:D03B`, `82:D0A9` |
| Enemy $26 in D, $0E68 + $40 * i, i=0..14 | +$3C | 1 | Reaction latch reset in decision cleanup. | `82:C979`, `82:C98B`, `82:CFB8` |
| Sigma enemy $65, separate record in the same bank | +$20 | 2 | Child slot address during introduction, distinct from the child descriptor. | `88:C4B4`, `88:C4EE`, `88:C52A` |
| Low WRAM | $1F3F | 1 | Parent writes one and waits. Child consumes it and later writes zero. | `88:C565`, `88:C570`, `82:C89A`, `82:D0DF` |
| Low WRAM | $1F0E | 2 | Published current child address. | `82:C8C2` |
| Projectile record in X | +$0A | 2 | ID $29 and parameter $13 or $08. | `82:CBEC`, `82:CBF1`, `82:CD2C`, `82:CD31` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F93F` | `85 FA` | `80` | `80:FA85` | `80:D55A` | Word at byte offset $4C. Child enemy $26. |
| `80:F9BD` | `C0 FB` | `80` | `80:FBC0` | `80:D55A` | Word at byte offset $CA. Stage 12 parent $65. |
| `80:FA86` | `33 C8 82` | encoded | `82:C833` | `80:FA85` | Enemy $26 long-call bridge. |
| `80:FBC1` | `B2 C3 88` | encoded | `88:C3B2` | `80:FBC0` | Sigma long-call bridge. |
| `88:C3B7` | `CB C3` | `88` | `88:C3CB` | `88:C3B4` | Word at byte offset $00. Parent setup. |
| `88:C3B9` | `F7 C3` | `88` | `88:C3F7` | `88:C3B4` | Word at byte offset $02. Preliminary sequence. |
| `88:C3BB` | `8B C4` | `88` | `88:C48B` | `88:C3B4` | Word at byte offset $04. Stage the child. |
| `88:C3BD` | `70 C5` | `88` | `88:C570` | `88:C3B4` | Word at byte offset $06. Wait for release. |
| `88:C3FC` | `04 C4` | `88` | `88:C404` | `88:C3F9` | Word at byte offset $00. Camera gate. |
| `88:C3FE` | `19 C4` | `88` | `88:C419` | `88:C3F9` | Word at byte offset $02. First timer. |
| `88:C400` | `2C C4` | `88` | `88:C42C` | `88:C3F9` | Word at byte offset $04. Second timer. |
| `88:C402` | `47 C4` | `88` | `88:C447` | `88:C3F9` | Word at byte offset $06. Small record. |
| `88:C490` | `98 C4` | `88` | `88:C498` | `88:C48D` | Word at byte offset $00. Allocate enemy. |
| `88:C492` | `CF C4` | `88` | `88:C4CF` | `88:C48D` | Word at byte offset $02. Follow vertical movement. |
| `88:C494` | `3B C5` | `88` | `88:C53B` | `88:C48D` | Word at byte offset $04. Wait. |
| `88:C496` | `55 C5` | `88` | `88:C555` | `88:C48D` | Word at byte offset $06. Signal. |
| `82:C838` | `40 C8` | `82` | `82:C840` | `82:C835` | Word at byte offset $00. Delay. |
| `82:C83A` | `8B C8` | `82` | `82:C88B` | `82:C835` | Word at byte offset $02. Introduction. |
| `82:C83C` | `0C C9` | `82` | `82:C90C` | `82:C835` | Word at byte offset $04. Battle. |
| `82:C83E` | `36 D0` | `82` | `82:D036` | `82:C835` | Word at byte offset $06. Defeat. |
| `82:C894` | `9A C8` | `82` | `82:C89A` | `82:C88D` | Word at byte offset $00. Wait. |
| `82:C896` | `B4 C8` | `82` | `82:C8B4` | `82:C88D` | Word at byte offset $02. Publish slot. |
| `82:C898` | `D4 C8` | `82` | `82:C8D4` | `82:C88D` | Word at byte offset $04. Fill. |
| `82:C9A6` | `B4 C9` | `82` | `82:C9B4` | `82:C90E` | Word at byte offset $00. Leap. |
| `82:C9A8` | `90 CB` | `82` | `82:CB90` | `82:C90E` | Word at byte offset $02. First volley. |
| `82:C9AA` | `71 CC` | `82` | `82:CC71` | `82:C90E` | Word at byte offset $04. Second volley. |
| `82:C9AC` | `D5 CD` | `82` | `82:CDD5` | `82:C90E` | Word at byte offset $06. Run. |
| `82:C9AE` | `84 CE` | `82` | `82:CE84` | `82:C90E` | Word at byte offset $08. Alternate leap. |
| `82:C9B0` | `C1 CE` | `82` | `82:CEC1` | `82:C90E` | Word at byte offset $0A. Decision. |
| `82:C9B2` | `CB CF` | `82` | `82:CFCB` | `82:C90E` | Word at byte offset $0C. Reaction. |
| `82:C9BA` | `CA C9` | `82` | `82:C9CA` | `82:C9B6` | Word at byte offset $00. Launch. |
| `82:C9BC` | `4F CA` | `82` | `82:CA4F` | `82:C9B6` | Word at byte offset $02. Movement. |
| `82:C9BE` | `AE CA` | `82` | `82:CAAE` | `82:C9B6` | Word at byte offset $04. Turn. |
| `82:C9C0` | `D4 CA` | `82` | `82:CAD4` | `82:C9B6` | Word at byte offset $06. Crossing. |
| `82:C9C2` | `29 CB` | `82` | `82:CB29` | `82:C9B6` | Word at byte offset $08. Land. |
| `82:C9C4` | `38 CB` | `82` | `82:CB38` | `82:C9B6` | Word at byte offset $0A. Rebound. |
| `82:C9C6` | `65 CB` | `82` | `82:CB65` | `82:C9B6` | Word at byte offset $0C. Recover. |
| `82:C9C8` | `74 CB` | `82` | `82:CB74` | `82:C9B6` | Word at byte offset $0E. Exit. |
| `82:CB96` | `9A CB` | `82` | `82:CB9A` | `82:CB92` | Word at byte offset $00. Prepare. |
| `82:CB98` | `B4 CB` | `82` | `82:CBB4` | `82:CB92` | Word at byte offset $02. Emit. |
| `82:CC77` | `7D CC` | `82` | `82:CC7D` | `82:CC73` | Word at byte offset $00. Aim. |
| `82:CC79` | `E4 CC` | `82` | `82:CCE4` | `82:CC73` | Word at byte offset $02. Emit. |
| `82:CC7B` | `B5 CD` | `82` | `82:CDB5` | `82:CC73` | Word at byte offset $04. Repeat delay. |
| `82:CDDB` | `E1 CD` | `82` | `82:CDE1` | `82:CDD7` | Word at byte offset $00. Initialize. |
| `82:CDDD` | `0B CE` | `82` | `82:CE0B` | `82:CDD7` | Word at byte offset $02. Wait. |
| `82:CDDF` | `1B CE` | `82` | `82:CE1B` | `82:CDD7` | Word at byte offset $04. Travel. |
| `82:CFD1` | `D7 CF` | `82` | `82:CFD7` | `82:CFCD` | Word at byte offset $00. Launch. |
| `82:CFD3` | `DF CF` | `82` | `82:CFDF` | `82:CFCD` | Word at byte offset $02. Move. |
| `82:CFD5` | `1D D0` | `82` | `82:D01D` | `82:CFCD` | Word at byte offset $04. Finish. |
| `82:D043` | `47 D0` | `82` | `82:D047` | `82:D038` | Word at byte offset $00. Delay. |
| `82:D045` | `6D D0` | `82` | `82:D06D` | `82:D038` | Word at byte offset $02. Launch and finish. |
| `88:C499` | `21 83 82` | encoded | `82:8321` | `88:C498` | Allocate the child in the enemy bank. |
| `88:C44C` | `D3 82 82` | encoded | `82:82D3` | `88:C44B` | Separate small allocation. |
| `82:C850` | `7D 82 82` | encoded | `82:827D` | `82:C84F` | Initialize the enemy. |
| `82:CBDB` | `58 83 82` | encoded | `82:8358` | `82:CBDA` | First projectile allocation. |
| `82:CD20` | `58 83 82` | encoded | `82:8358` | `82:CD1F` | Second projectile allocation. |
| `82:D157` | `D3 82 82` | encoded | `82:82D3` | `82:D156` | Terminal burst allocation. |
| `82:D0E3` | `98 83 82` | encoded | `82:8398` | `82:D0E2` | Release after signal. |
| `82:CF13` | `48 D1` | `82` | `82:D148` | `82:CF12` | Random action selection. |
| `82:CFD8` | `88 D1` | `82` | `82:D188` | `82:CFD7` | Reaction launch. |
| `82:D064` | `88 D1` | `82` | `82:D188` | `82:D063` | Defeat launch. |
| `82:D0A5` | `51 D1` | `82` | `82:D151` | `82:D0A4` | Terminal burst. |
| `82:C872` | `11 CD` | `86` | `86:CD11` | `82:C871` | DB-relative base under the $86 data bank convention. |
| `82:CA44` | `1B CD` | `86` | `86:CD1B` | `82:CA43` | DB-relative base under the $86 data bank convention. |
| `82:CBAD` | `25 CD` | `86` | `86:CD25` | `82:CBAC` | DB-relative base under the $86 data bank convention. |
| `82:CC0E` | `2F CD` | `86` | `86:CD2F` | `82:CC0D` | DB-relative base under the $86 data bank convention. |
| `82:D176` | `37 CD` | `86` | `86:CD37` | `82:D175` | DB-relative base under the $86 data bank convention. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Install the normal data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; PLB consumes the pushed $86. DB-relative data reads below assume this bank.
```

### 80:D500

Normal enemy pool scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 80:D502

Normal enemy pool scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D502  16   8   LDA #$0E68        ; First direct page is $0E68.
80:D505  16   8   TCD
80:D506  16   8   SEP #$30          ; Force byte A and indexes per visit.
```

### 80:D508

Normal enemy pool scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip inactive records.
80:D50C   8   8   JSR $D546         ; Dispatch through the common enemy routine.
80:D50F   8   8   REP #$21
```

### 80:D511

Normal enemy pool scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Step by $40.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop before $1228 after 15 candidates.
80:D51A  16   8   SEP #$30
```

### 80:D51C

Normal enemy pool scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D51C   8   8   RTS               ; Return to the local caller.
```

### 80:D546

Resolve the enemy ID in the program bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 80:D548

Resolve the enemy ID in the program bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save previous X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save previous Y.
80:D550  16   8   SEP #$20
```

### 80:D552

Resolve the enemy ID in the program bank.

```asm
; Source    M   X   Instruction       Interpretation
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of the activity flags.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double the ID into a byte offset.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; ID $65 selects $80:F9BD and ID $26 selects $80:F93F.
```

### 80:FA85

Enemy $26 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA85   8   8   JSL $82C833       ; Long call into bank $82 with D bound to the child.
80:FA89   8   8   RTS               ; Return to the enemy scan.
```

### 80:FBC0

Stage 12 enemy $65 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBC0   8   8   JSL $88C3B2       ; The stage record reaches Sigma through this long call.
80:FBC4   8   8   RTS               ; Return widths can vary. RTS is width independent.
```

### 88:C3B2

Sigma outer dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
88:C3B2   8   8   LDX $01
88:C3B4   8   8   JMP ($C3B7,X)     ; The first four even phases lead to setup, preliminary staging, child creation and waiting. Phase eight starts the continuation.
```

### 88:C3CB

Sigma setup gate.

```asm
; Source    M   X   Instruction       Interpretation
88:C3CB   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 88:C3CD

Sigma setup gate.

```asm
; Source    M   X   Instruction       Interpretation
88:C3CD  16   8   LDA $0BB0
88:C3D0  16   8   CMP #$00C0        ; Compare unsigned player Y with 192.
88:C3D3  16   8   SEP #$20
```

### 88:C3D5

Sigma setup gate.

```asm
; Source    M   X   Instruction       Interpretation
88:C3D5   8   8   BCS $88:C3F4      ; At or below that height in screen direction, skip setup.
88:C3D7   8   8   LDA #$02
88:C3D9   8   8   STA $01           ; Otherwise select phase two.
88:C3DB   8   8   JSL $849F85
88:C3DF   8   8   REP #$20
```

### 88:C3E1

Sigma setup gate.

```asm
; Source    M   X   Instruction       Interpretation
88:C3E1  16   8   STZ $1E6E         ; Clear the two camera Y request words.
88:C3E4  16   8   STZ $1E68
88:C3E7  16   8   SEP #$20
```

### 88:C3E9

Sigma setup gate.

```asm
; Source    M   X   Instruction       Interpretation
88:C3E9   8   8   LDA #$F6
88:C3EB   8   8   LDY #$03
88:C3ED   8   8   JSL $80887F
88:C3F1   8   8   INC $1F49         ; Increment the staging byte.
88:C3F4   8   8   STZ $27           ; Keep parent health zero here.
88:C3F6   8   8   RTL
```

### 88:C3F7

Dispatch the four setup substates.

```asm
; Source    M   X   Instruction       Interpretation
88:C3F7   8   8   LDX $02
88:C3F9   8   8   JMP ($C3FC,X)     ; Use +$02 as the even byte offset.
```

### 88:C404

Wait for camera Y zero, then delay the preliminary allocation.

```asm
; Source    M   X   Instruction       Interpretation
88:C404   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 88:C406

Wait for camera Y zero, then delay the preliminary allocation.

```asm
; Source    M   X   Instruction       Interpretation
88:C406  16   8   LDA $1E50
88:C409  16   8   SEP #$20          ; The following path uses 8-bit A and 8-bit indexes.
```

### 88:C40B

Wait for camera Y zero, then delay the preliminary allocation.

```asm
; Source    M   X   Instruction       Interpretation
88:C40B   8   8   BNE $88:C418      ; Nonzero camera Y returns.
88:C40D   8   8   LDA #$1E
88:C40F   8   8   STA $33           ; Seed 30 visits.
88:C411   8   8   LDA #$02
88:C413   8   8   STA $02           ; Select substate two.
88:C415   8   8   STZ $1F49
88:C418   8   8   RTL
```

### 88:C419

Wait for camera Y zero, then delay the preliminary allocation.

```asm
; Source    M   X   Instruction       Interpretation
88:C419   8   8   DEC $33
88:C41B   8   8   BNE $88:C42B      ; Wait until the predecrement reaches zero.
88:C41D   8   8   LDA #$00
88:C41F   8   8   JSL $848000
88:C423   8   8   LDA #$10
88:C425   8   8   STA $33           ; Seed 16 visits.
88:C427   8   8   LDA #$04
88:C429   8   8   STA $02           ; Advance to substate four.
88:C42B   8   8   RTL
```

### 88:C42C

Wait for camera Y zero, then delay the preliminary allocation.

```asm
; Source    M   X   Instruction       Interpretation
88:C42C   8   8   DEC $33
88:C42E   8   8   BNE $88:C446      ; Wait for that count.
88:C430   8   8   LDA #$01
88:C432   8   8   JSL $848000
88:C436   8   8   LDA #$3C
88:C438   8   8   STA $33           ; Seed 60 visits.
88:C43A   8   8   LDA #$06
88:C43C   8   8   STA $02           ; Select substate six.
88:C43E   8   8   JSL $849FAD
88:C442   8   8   JSL $84A041
88:C446   8   8   RTL
```

### 88:C447

Obtain an earlier small record before requesting enemy $26.

```asm
; Source    M   X   Instruction       Interpretation
88:C447   8   8   DEC $33
88:C449   8   8   BNE $88:C487      ; Wait while the timer is nonzero.
88:C44B   8   8   JSL $8282D3       ; The $1928 allocator is separate from the subsequent enemy allocation.
```

### 88:C44F

Obtain an earlier small record before requesting enemy $26.

```asm
; Source    M   X   Instruction       Interpretation
88:C44F   8  16   BNE $88:C488      ; Failure goes to the one-count retry.
88:C451   8  16   INC $0000,X
88:C454   8  16   LDA #$3E
88:C456   8  16   STA $000A,X       ; Small record ID $3E.
88:C459   8  16   STX $0C           ; Store its 16-bit address at parent +$0C.
88:C45B   8  16   REP #$20
```

### 88:C45D

Obtain an earlier small record before requesting enemy $26.

```asm
; Source    M   X   Instruction       Interpretation
88:C45D  16  16   TDC
88:C45E  16  16   STA $000C,X       ; Store the parent direct page in the small record at +$0C.
88:C461  16  16   LDA #$FFE0
88:C464  16  16   STA $08
88:C466  16  16   LDA #$00D0
88:C469  16  16   STA $05
88:C46B  16  16   SEP #$30          ; Narrow both registers before the initializer.
```

### 88:C46D

Obtain an earlier small record before requesting enemy $26.

```asm
; Source    M   X   Instruction       Interpretation
88:C46D   8   8   JSL $82827D
88:C471   8   8   LDA #$04
88:C473   8   8   STA $12
88:C475   8   8   LDA #$00
88:C477   8   8   JSL $848F07
88:C47B   8   8   LDA #$04
88:C47D   8   8   STA $01           ; Set parent main phase four.
88:C47F   8   8   STZ $02           ; Start at substate zero.
88:C481   8   8   LDA #$2E
88:C483   8   8   JSL $8087A2
88:C487   8   8   RTL
```

### 88:C488

Obtain an earlier small record before requesting enemy $26.

```asm
; Source    M   X   Instruction       Interpretation
88:C488   8  16   INC $33           ; Increment expired timer to one on failure.
88:C48A   8  16   RTL
```

### 88:C48B

Dispatch the child staging sequence.

```asm
; Source    M   X   Instruction       Interpretation
88:C48B   8   8   LDX $02
88:C48D   8   8   JMP ($C490,X)     ; Four words at $C490 control allocation, shared positioning, a wait and release.
```

### 88:C498

Create enemy $26 and retain a direct slot link.

```asm
; Source    M   X   Instruction       Interpretation
88:C498   8   8   JSL $828321       ; Request the first free enemy record.
```

### 88:C49C

Create enemy $26 and retain a direct slot link.

```asm
; Source    M   X   Instruction       Interpretation
88:C49C   8  16   BNE $88:C4CE      ; No vacancy returns before changing the substate, allowing retry.
88:C49E   8  16   INC $0000,X       ; Increment the leading byte of the selected free word.
88:C4A1   8  16   LDA #$26
88:C4A3   8  16   STA $000A,X       ; Store family 3 ID $26 in the allocated slot, not in the parent.
88:C4A6   8  16   REP #$20
```

### 88:C4A8

Create enemy $26 and retain a direct slot link.

```asm
; Source    M   X   Instruction       Interpretation
88:C4A8  16  16   LDA #$00C0
88:C4AB  16  16   STA $0005,X       ; Set child integer X to 192.
88:C4AE  16  16   LDA #$FFFF
88:C4B1  16  16   STA $0008,X       ; Set child integer Y to $FFFF.
88:C4B4  16  16   STX $20           ; Retain the word-sized slot address at parent +$20. No reciprocal pointer is installed here.
88:C4B6  16  16   LDA #$FFEE
88:C4B9  16  16   STA $08           ; Parent Y starts at -18, so the child is 17 pixels lower.
88:C4BB  16  16   STA $35
88:C4BD  16  16   LDA #$F000
88:C4C0  16  16   STA $1C           ; Set parent upward velocity to -4096 in 1/256 units.
88:C4C2  16  16   SEP #$20
```

### 88:C4C4

Create enemy $26 and retain a direct slot link.

```asm
; Source    M   X   Instruction       Interpretation
88:C4C4   8  16   LDA #$0C
88:C4C6   8  16   STA $37           ; Seed both staging counters with 12.
88:C4C8   8  16   STA $38
88:C4CA   8  16   LDA #$02
88:C4CC   8  16   STA $02           ; Advance parent substate to two.
88:C4CE   8  16   RTL
```

### 88:C4CF

Synchronize the two vertical coordinates during the staging motion.

```asm
; Source    M   X   Instruction       Interpretation
88:C4CF   8   8   LDA $38
88:C4D1   8   8   BNE $88:C522      ; A nonzero inner counter takes the movement branch.
88:C4D3   8   8   LDA $37
88:C4D5   8   8   DEC A
88:C4D6   8   8   BEQ $88:C4FD      ; When the decremented outer count reaches zero, enter the next stage.
88:C4D8   8   8   STA $38
88:C4DA   8   8   STA $37           ; Otherwise reload both counts from that value.
88:C4DC   8   8   REP #$30
```

### 88:C4DE

Synchronize the two vertical coordinates during the staging motion.

```asm
; Source    M   X   Instruction       Interpretation
88:C4DE  16  16   AND #$00FF
88:C4E1  16  16   ASL A
88:C4E2  16  16   ASL A
88:C4E3  16  16   ASL A
88:C4E4  16  16   ASL A
88:C4E5  16  16   EOR #$FFFF
88:C4E8  16  16   INC A
88:C4E9  16  16   CLC
88:C4EA  16  16   ADC $08
88:C4EC  16  16   STA $08           ; Subtract 16 times the new count from parent integer Y.
88:C4EE  16  16   LDX $20           ; Reload the child slot through +$20.
88:C4F0  16  16   CLC
88:C4F1  16  16   ADC #$0011
88:C4F4  16  16   STA $0008,X       ; Write parent Y plus 17 into child Y.
88:C4F7  16  16   SEP #$30
```

### 88:C4F9

Synchronize the two vertical coordinates during the staging motion.

```asm
; Source    M   X   Instruction       Interpretation
88:C4F9   8   8   JML $8280B4       ; Tail transfer to $8280B4.
```

### 88:C4FD

Synchronize the two vertical coordinates during the staging motion.

```asm
; Source    M   X   Instruction       Interpretation
88:C4FD   8   8   LDA #$04
88:C4FF   8   8   STA $02           ; Advance parent substate to four.
88:C501   8   8   LDA #$80
88:C503   8   8   STA $0000
88:C506   8   8   LDA #$50
88:C508   8   8   STA $0002
88:C50B   8   8   LDA #$58
88:C50D   8   8   STA $0004
88:C510   8   8   LDA #$30
88:C512   8   8   STA $0006
88:C515   8   8   LDA #$12
88:C517   8   8   STA $0008
88:C51A   8   8   JSL $83F74A       ; Call the staging helper before visibility processing.
88:C51E   8   8   JML $8280B4
```

### 88:C522

Synchronize the two vertical coordinates during the staging motion.

```asm
; Source    M   X   Instruction       Interpretation
88:C522   8   8   DEC $38           ; Consume an inner count.
88:C524   8   8   JSL $82825D       ; Integrate parent vertical speed.
88:C528   8   8   REP #$30
```

### 88:C52A

Synchronize the two vertical coordinates during the staging motion.

```asm
; Source    M   X   Instruction       Interpretation
88:C52A  16  16   LDX $20           ; Follow the saved slot link again.
88:C52C  16  16   LDA $08
88:C52E  16  16   CLC
88:C52F  16  16   ADC #$0011
88:C532  16  16   STA $0008,X       ; Maintain the same 17-pixel offset.
88:C535  16  16   SEP #$30
```

### 88:C537

Synchronize the two vertical coordinates during the staging motion.

```asm
; Source    M   X   Instruction       Interpretation
88:C537   8   8   JML $8280B4       ; Tail transfer to $8280B4.
```

### 88:C53B

Release the child and wait for its completion flag.

```asm
; Source    M   X   Instruction       Interpretation
88:C53B   8   8   LDA $1F2C
88:C53E   8   8   BMI $88:C551      ; Remain here while $1F2C is negative.
88:C540   8   8   LDA #$0E
88:C542   8   8   STA $33           ; Seed a 14-visit timer.
88:C544   8   8   REP #$20
```

### 88:C546

Release the child and wait for its completion flag.

```asm
; Source    M   X   Instruction       Interpretation
88:C546  16   8   LDA #$1000
88:C549  16   8   STA $1C           ; Set upward speed to 16 pixels per integration.
88:C54B  16   8   SEP #$20
```

### 88:C54D

Release the child and wait for its completion flag.

```asm
; Source    M   X   Instruction       Interpretation
88:C54D   8   8   LDA #$06
88:C54F   8   8   STA $02           ; Proceed to staging substate six.
88:C551   8   8   JML $8280B4
```

### 88:C555

Release the child and wait for its completion flag.

```asm
; Source    M   X   Instruction       Interpretation
88:C555   8   8   JSL $82825D
88:C559   8   8   DEC $33
88:C55B   8   8   BNE $88:C56C      ; Continue moving until the timer expires.
88:C55D   8   8   LDA #$06
88:C55F   8   8   STA $01           ; Enter parent wait phase six.
88:C561   8   8   STZ $02
88:C563   8   8   LDA #$01
88:C565   8   8   STA $1F3F         ; Publish one to $1F3F. This is the child start signal.
88:C568   8   8   JSL $849FFE
88:C56C   8   8   JML $8280B4
```

### 88:C570

Release the child and wait for its completion flag.

```asm
; Source    M   X   Instruction       Interpretation
88:C570   8   8   LDA $1F3F
88:C573   8   8   BNE $88:C58B      ; A nonzero handshake byte stalls Sigma.
88:C575   8   8   LDA #$F6
88:C577   8   8   LDY #$03
88:C579   8   8   JSL $80887F
88:C57D   8   8   JSL $84A041
88:C581   8   8   LDA #$78
88:C583   8   8   STA $33           ; On zero set the next timer to 120.
88:C585   8   8   LDA #$08
88:C587   8   8   STA $01           ; Advance Sigma to main phase eight.
88:C589   8   8   STZ $02           ; Reset his substate.
88:C58B   8   8   RTL
```

### 82:8321

Allocate a 64-byte enemy record.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30          ; The following path uses 16-bit A and 16-bit indexes.
```

### 82:8323

Allocate a 64-byte enemy record.

```asm
; Source    M   X   Instruction       Interpretation
82:8323  16  16   LDX #$0E68        ; Begin at $0E68.
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; A zero first word qualifies.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Step 64 bytes.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Stop before $1228.
82:8336  16  16   SEP #$20
```

### 82:8338

Allocate a 64-byte enemy record.

```asm
; Source    M   X   Instruction       Interpretation
82:8338   8  16   LDA #$01          ; Failure returns A=1 and Z clear.
82:833A   8  16   RTL
```

### 82:833B

Allocate a 64-byte enemy record.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Success forces Z set and narrows A but keeps X wide.
```

### 82:833D

Allocate a 64-byte enemy record.

```asm
; Source    M   X   Instruction       Interpretation
82:833D   8  16   RTL               ; Return to the long-call site.
```

### 82:C833

Enemy $26 main state table.

```asm
; Source    M   X   Instruction       Interpretation
82:C833   8   8   LDX $01
82:C835   8   8   JMP ($C838,X)     ; JMP through four words at $C838. The phase byte is an unscaled even offset.
```

### 82:C840

Delay initialization and configure the body.

```asm
; Source    M   X   Instruction       Interpretation
82:C840   8   8   LDA $02
82:C842   8   8   BNE $82:C84A      ; Skip reseeding when the one-time latch is nonzero.
82:C844   8   8   INC $02
82:C846   8   8   LDA #$10
82:C848   8   8   STA $35           ; Load 16.
82:C84A   8   8   DEC $35           ; Count the initial visit immediately.
82:C84C   8   8   BEQ $82:C84F      ; Zero proceeds to initialization.
82:C84E   8   8   RTL
```

### 82:C84F

Delay initialization and configure the body.

```asm
; Source    M   X   Instruction       Interpretation
82:C84F   8   8   JSL $82827D       ; The shared setup installs main phase two.
82:C853   8   8   LDA $11
82:C855   8   8   AND #$0E
82:C857   8   8   STA $34           ; Save flags masked with $0E.
82:C859   8   8   LDA #$02
82:C85B   8   8   STA $12
82:C85D   8   8   LDA #$06
82:C85F   8   8   STA $26           ; Contact damage six.
82:C861   8   8   LDA #$20
82:C863   8   8   STA $27           ; Initial health 32.
82:C865   8   8   STZ $02
82:C867   8   8   LDA #$40
82:C869   8   8   STA $1E           ; Acceleration $40.
82:C86B   8   8   LDA #$FF
82:C86D   8   8   STA $2F
82:C86F   8   8   REP #$20
```

### 82:C871

Delay initialization and configure the body.

```asm
; Source    M   X   Instruction       Interpretation
82:C871  16   8   LDA #$CD11
82:C874  16   8   STA $20           ; Set DB-relative descriptor $CD11.
82:C876  16   8   STZ $36           ; Clear both scratch bytes at +$36.
82:C878  16   8   SEP #$20
```

### 82:C87A

Delay initialization and configure the body.

```asm
; Source    M   X   Instruction       Interpretation
82:C87A   8   8   STZ $39
82:C87C   8   8   STZ $3A
82:C87E   8   8   STZ $3B
82:C880   8   8   STZ $3C           ; Clear reaction latch.
82:C882   8   8   STZ $3D
82:C884   8   8   LDA #$00
82:C886   8   8   JSL $848F07       ; Install initial selector.
82:C88A   8   8   RTL
```

### 82:C88B

Run one introductory substate and then update visibility.

```asm
; Source    M   X   Instruction       Interpretation
82:C88B   8   8   LDX $02
82:C88D   8   8   JSR ($C894,X)     ; Indirect JSR uses three bank-local words.
82:C890   8   8   JMP $80B4         ; Tail transfer to bank $82 visibility processing.
```

### 82:C89A

Wait for the parent and publish the health source.

```asm
; Source    M   X   Instruction       Interpretation
82:C89A   8   8   LDA $1F3F
82:C89D   8   8   BEQ $82:C8B3      ; Wait for nonzero $1F3F.
82:C89F   8   8   JSL $849FE6
82:C8A3   8   8   LDA #$02
82:C8A5   8   8   STA $02           ; Advance to substate two.
82:C8A7   8   8   LDA #$05
82:C8A9   8   8   JSL $848F07       ; Select the opening sequence.
82:C8AD   8   8   LDA #$7E
82:C8AF   8   8   JSL $8088A2
82:C8B3   8   8   RTS
```

### 82:C8B4

Wait for the parent and publish the health source.

```asm
; Source    M   X   Instruction       Interpretation
82:C8B4   8   8   LDA $0F
82:C8B6   8   8   BMI $82:C8BF      ; Bit 7 set skips further advances and starts health setup.
82:C8B8   8   8   JSL $848EEA       ; Otherwise advance once.
82:C8BC   8   8   JMP $C8D3
```

### 82:C8BF

Wait for the parent and publish the health source.

```asm
; Source    M   X   Instruction       Interpretation
82:C8BF   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:C8C1

Wait for the parent and publish the health source.

```asm
; Source    M   X   Instruction       Interpretation
82:C8C1  16   8   TDC
82:C8C2  16   8   STA $1F0E         ; Publish child direct page at $1F0E.
82:C8C5  16   8   SEP #$20
```

### 82:C8C7

Wait for the parent and publish the health source.

```asm
; Source    M   X   Instruction       Interpretation
82:C8C7   8   8   STZ $27           ; Reset current health for the fill.
82:C8C9   8   8   LDA #$04
82:C8CB   8   8   STA $02           ; Select filling substate four.
82:C8CD   8   8   LDA #$00
82:C8CF   8   8   JSL $848F07
82:C8D3   8   8   RTS
```

### 82:C8D4

Fill the 32-point counter only on odd clock values.

```asm
; Source    M   X   Instruction       Interpretation
82:C8D4   8   8   LDA $0B9C
82:C8D7   8   8   LSR A
82:C8D8   8   8   BCC $82:C907      ; Even clock skips health work.
82:C8DA   8   8   LDA $27
82:C8DC   8   8   AND #$7F
82:C8DE   8   8   CMP #$20
82:C8E0   8   8   BEQ $82:C8F0      ; A low-seven-bit value already equal to 32 enters combat. The visit reaching 32 is not sufficient.
82:C8E2   8   8   INC A
82:C8E3   8   8   ORA #$80
82:C8E5   8   8   STA $27           ; Increment the low value and set bit 7.
82:C8E7   8   8   LDA #$0C
82:C8E9   8   8   JSL $8088CD
82:C8ED   8   8   JMP $C907
```

### 82:C8F0

Fill the 32-point counter only on odd clock values.

```asm
; Source    M   X   Instruction       Interpretation
82:C8F0   8   8   LDA #$04
82:C8F2   8   8   STA $01           ; Set main phase four on the following eligible test.
82:C8F4   8   8   STZ $02           ; Reset action and inner step.
82:C8F6   8   8   STZ $03
82:C8F8   8   8   STZ $38           ; Zero the response timer.
82:C8FA   8   8   STZ $1F1D         ; Reset the global reaction code.
82:C8FD   8   8   LDA #$1E
82:C8FF   8   8   JSL $8087A2
82:C903   8   8   JSL $849FFE
82:C907   8   8   JSL $848EEA       ; Advance on each visit including the transition.
82:C90B   8   8   RTS
```

### 82:C90C

Process the selected action before the combat checks.

```asm
; Source    M   X   Instruction       Interpretation
82:C90C   8   8   LDX $02
82:C90E   8   8   JSR ($C9A6,X)     ; Index seven action words with +$02.
82:C911   8   8   LDA $27
82:C913   8   8   BNE $82:C918      ; A zero raw health byte bypasses checks.
82:C915   8   8   JMP $C9A1
```

### 82:C918

Process the selected action before the combat checks.

```asm
; Source    M   X   Instruction       Interpretation
82:C918   8   8   LDA $38
82:C91A   8   8   BEQ $82:C91F      ; A zero response timer reinstalls selector $0A.
82:C91C   8   8   JMP $C923
```

### 82:C91F

Process the selected action before the combat checks.

```asm
; Source    M   X   Instruction       Interpretation
82:C91F   8   8   LDA #$0A
82:C921   8   8   STA $28
82:C923   8   8   JSL $849B43       ; Check incoming weapons.
82:C927   8   8   BEQ $82:C96A      ; No hit still reaches the reaction-code test.
82:C929   8   8   LDA $27
82:C92B   8   8   AND #$7F
82:C92D   8   8   BNE $82:C95A      ; Surviving low health goes to hit feedback.
82:C92F   8   8   LDA $0BCF
82:C932   8   8   AND #$7F
82:C934   8   8   BEQ $82:C95E      ; If player low health is also zero, do not select defeat here.
82:C936   8   8   LDA #$06
82:C938   8   8   STA $01           ; Otherwise choose defeat phase six.
82:C93A   8   8   STZ $02
82:C93C   8   8   LDA #$20
82:C93E   8   8   STA $35           ; Seed 32.
82:C940   8   8   LDA #$01
82:C942   8   8   STA $0BD8
82:C945   8   8   STA $1F0C         ; Set both global control bytes.
82:C948   8   8   JSL $849FE6
82:C94C   8   8   LDA #$01
82:C94E   8   8   STA $1F13         ; Set $1F13, $1F14 and $1F17 to one for restricted update paths.
82:C951   8   8   STA $1F14
82:C954   8   8   STA $1F17
82:C957   8   8   JMP $C9A1
```

### 82:C95A

Process the selected action before the combat checks.

```asm
; Source    M   X   Instruction       Interpretation
82:C95A   8   8   LDA #$0E
82:C95C   8   8   TRB $11           ; Clear saved flag bits temporarily.
82:C95E   8   8   LDA #$18
82:C960   8   8   STA $38           ; Write 24 before the same-visit decrement.
82:C962   8   8   LDA #$05
82:C964   8   8   STA $28           ; Select response five.
82:C966   8   8   LDA #$01
82:C968   8   8   STA $3D           ; Suppress flag restoration once.
82:C96A   8   8   LDA $1F1D
82:C96D   8   8   CMP #$02
82:C96F   8   8   BEQ $82:C979
82:C971   8   8   CMP #$1D
82:C973   8   8   BEQ $82:C979
82:C975   8   8   CMP #$03
82:C977   8   8   BNE $82:C991      ; Only codes $02, $1D and $03 qualify.
82:C979   8   8   LDA $3C
82:C97B   8   8   BNE $82:C991      ; Ignore a repeat while +$3C is set.
82:C97D   8   8   LDA #$07
82:C97F   8   8   JSL $848F07
82:C983   8   8   LDA #$0C
82:C985   8   8   STA $02           ; Force action $0C.
82:C987   8   8   STZ $03
82:C989   8   8   LDA #$01
82:C98B   8   8   STA $3C           ; Set the one-shot latch.
82:C98D   8   8   LDA #$22
82:C98F   8   8   STA $38           ; Seed 34 before decrement.
82:C991   8   8   LDA $3D
82:C993   8   8   BNE $82:C999
82:C995   8   8   LDA $34
82:C997   8   8   TSB $11           ; Restore masked flags unless +$3D suppressed it.
82:C999   8   8   STZ $3D
82:C99B   8   8   DEC $38           ; Decrement even from zero, which wraps to $FF on this path.
82:C99D   8   8   JSL $849B03       ; Check player contact.
82:C9A1   8   8   JML $8280B4       ; Tail-call visibility processing.
```

### 82:C9B4

Dispatch action zero through eight movement steps.

```asm
; Source    M   X   Instruction       Interpretation
82:C9B4   8   8   LDX $03
82:C9B6   8   8   JSR ($C9BA,X)     ; +$03 selects one of eight words.
82:C9B9   8   8   RTS
```

### 82:C9CA

Choose the initial leap or the fast crossing.

```asm
; Source    M   X   Instruction       Interpretation
82:C9CA   8   8   LDA $39
82:C9CC   8   8   BNE $82:C9D7      ; On repeat, flip facing and shift 16 pixels in the new direction.
82:C9CE   8   8   LDA #$02
82:C9D0   8   8   JSL $848F07
82:C9D4   8   8   JMP $CA02
```

### 82:C9D7

Choose the initial leap or the fast crossing.

```asm
; Source    M   X   Instruction       Interpretation
82:C9D7   8   8   LDA $11
82:C9D9   8   8   EOR #$40
82:C9DB   8   8   STA $11           ; Toggle bit 6.
82:C9DD   8   8   LDA $11
82:C9DF   8   8   AND #$40
82:C9E1   8   8   BEQ $82:C9F0
82:C9E3   8   8   REP #$20
```

### 82:C9E5

Choose the initial leap or the fast crossing.

```asm
; Source    M   X   Instruction       Interpretation
82:C9E5  16   8   LDA $05
82:C9E7  16   8   CLC
82:C9E8  16   8   ADC #$0010
82:C9EB  16   8   STA $05           ; Add 16.
82:C9ED  16   8   JMP $C9FA
```

### 82:C9F0

Choose the initial leap or the fast crossing.

```asm
; Source    M   X   Instruction       Interpretation
82:C9F0   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:C9F2

Choose the initial leap or the fast crossing.

```asm
; Source    M   X   Instruction       Interpretation
82:C9F2  16   8   LDA $05
82:C9F4  16   8   SEC
82:C9F5  16   8   SBC #$0010
82:C9F8  16   8   STA $05           ; Subtract 16.
82:C9FA  16   8   SEP #$20
```

### 82:C9FC

Choose the initial leap or the fast crossing.

```asm
; Source    M   X   Instruction       Interpretation
82:C9FC   8   8   LDA #$03
82:C9FE   8   8   JSL $848F07
82:CA02   8   8   LDA $3A
82:CA04   8   8   BNE $82:CA0C      ; A pending variant or counter three selects the fast crossing.
82:CA06   8   8   LDA $39
82:CA08   8   8   CMP #$03
82:CA0A   8   8   BNE $82:CA21
82:CA0C   8   8   REP #$20
```

### 82:CA0E

Choose the initial leap or the fast crossing.

```asm
; Source    M   X   Instruction       Interpretation
82:CA0E  16   8   LDA #$CD11
82:CA11  16   8   STA $20
82:CA13  16   8   SEP #$20          ; The following path uses 8-bit A and 8-bit indexes.
```

### 82:CA15

Choose the initial leap or the fast crossing.

```asm
; Source    M   X   Instruction       Interpretation
82:CA15   8   8   LDA #$06
82:CA17   8   8   STA $03           ; Install step six.
82:CA19   8   8   JSR $D0E7         ; Initialize its speed and acceleration.
82:CA1C   8   8   STZ $39
82:CA1E   8   8   JMP $CA4E
```

### 82:CA21

Choose the initial leap or the fast crossing.

```asm
; Source    M   X   Instruction       Interpretation
82:CA21   8   8   LDA #$02
82:CA23   8   8   STA $03           ; Otherwise select step two.
82:CA25   8   8   INC $39           ; Count the launch.
82:CA27   8   8   LDA $11
82:CA29   8   8   AND #$40
82:CA2B   8   8   BEQ $82:CA37
82:CA2D   8   8   REP #$20
```

### 82:CA2F

Choose the initial leap or the fast crossing.

```asm
; Source    M   X   Instruction       Interpretation
82:CA2F  16   8   LDA #$0600
82:CA32  16   8   STA $1A           ; Set VX=$0600.
82:CA34  16   8   JMP $CA3E
```

### 82:CA37

Choose the initial leap or the fast crossing.

```asm
; Source    M   X   Instruction       Interpretation
82:CA37   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:CA39

Choose the initial leap or the fast crossing.

```asm
; Source    M   X   Instruction       Interpretation
82:CA39  16   8   LDA #$FA00
82:CA3C  16   8   STA $1A           ; Opposite VX=-$0600.
82:CA3E  16   8   LDA #$0550
82:CA41  16   8   STA $1C           ; Upward VY=$0550.
82:CA43  16   8   LDA #$CD1B
82:CA46  16   8   STA $20           ; Use descriptor $CD1B.
82:CA48  16   8   SEP #$20
```

### 82:CA4A

Choose the initial leap or the fast crossing.

```asm
; Source    M   X   Instruction       Interpretation
82:CA4A   8   8   LDA #$40
82:CA4C   8   8   STA $1E           ; Acceleration $40.
82:CA4E   8   8   RTS
```

### 82:CA4F

Advance the leap and respond to side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CA4F   8   8   LDA $0F
82:CA51   8   8   AND #$01
82:CA53   8   8   BEQ $82:CA59      ; Flag bit zero controls animation advancement.
82:CA55   8   8   JSL $848EEA
82:CA59   8   8   LDA $0F
82:CA5B   8   8   AND #$02
82:CA5D   8   8   BEQ $82:CA63      ; Bit one enables acceleration and integration.
82:CA5F   8   8   JSL $8281E8
82:CA63   8   8   JSL $8491BE       ; Resolve terrain.
82:CA67   8   8   LDA $2B
82:CA69   8   8   AND #$01
82:CA6B   8   8   BNE $82:CA73
82:CA6D   8   8   LDA $2B
82:CA6F   8   8   AND #$02
82:CA71   8   8   BEQ $82:CA86
82:CA73   8   8   LDA $2B
82:CA75   8   8   AND #$04
82:CA77   8   8   BNE $82:CA86      ; Ground suppresses the wall-only response.
82:CA79   8   8   LDA #$04
82:CA7B   8   8   STA $03           ; Select wall step four.
82:CA7D   8   8   LDA #$09
82:CA7F   8   8   JSL $848F07
82:CA83   8   8   JMP $CAAB
```

### 82:CA86

Advance the leap and respond to side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CA86   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:CA88

Advance the leap and respond to side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CA88  16   8   LDA $1C
82:CA8A  16   8   BPL $82:CAAB      ; Test upward speed sign.
82:CA8C  16   8   SEP #$20
```

### 82:CA8E

Advance the leap and respond to side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CA8E   8   8   LDA $3A
82:CA90   8   8   BEQ $82:CAA5
82:CA92   8   8   LDA $2B
82:CA94   8   8   AND #$04
82:CA96   8   8   BEQ $82:CAAB      ; With the special variant set, wait for ground.
82:CA98   8   8   LDA #$04
82:CA9A   8   8   JSL $848F07
82:CA9E   8   8   LDA #$0E
82:CAA0   8   8   STA $03           ; Request step $0E.
82:CAA2   8   8   JMP $CAAB
```

### 82:CAA5

Advance the leap and respond to side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CAA5   8   8   LDA #$11
82:CAA7   8   8   JSL $848F07
82:CAAB   8   8   SEP #$20
82:CAAD   8   8   RTS               ; Return to the local caller.
```

### 82:CAAE

Advance the leap and respond to side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CAAE   8   8   LDA $0F
82:CAB0   8   8   BMI $82:CAB9      ; Bit 7 ends the wall wait.
82:CAB2   8   8   JSL $848EEA
82:CAB6   8   8   JMP $CAD3
```

### 82:CAB9

Advance the leap and respond to side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CAB9   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:CABB

Advance the leap and respond to side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CABB  16   8   LDA $08
82:CABD  16   8   SEC
82:CABE  16   8   SBC $0BB0
82:CAC1  16   8   BMI $82:CAC9      ; Test actor Y minus player Y.
82:CAC3  16   8   SEP #$20
```

### 82:CAC5

Advance the leap and respond to side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CAC5   8   8   LDA $3A
82:CAC7   8   8   BEQ $82:CACF
82:CAC9   8   8   SEP #$20
82:CACB   8   8   LDA #$03
82:CACD   8   8   STA $39           ; Force launch counter three for the crossing branch.
82:CACF   8   8   LDA #$00
82:CAD1   8   8   STA $03           ; Restart step zero.
82:CAD3   8   8   RTS
```

### 82:CAD4

Cross the arena, rebound and return to decision.

```asm
; Source    M   X   Instruction       Interpretation
82:CAD4   8   8   JSL $8281E8       ; Integrate first.
82:CAD8   8   8   JSL $8491BE
82:CADC   8   8   LDA $2B
82:CADE   8   8   AND #$04
82:CAE0   8   8   BNE $82:CB1A      ; Ground selects step eight.
82:CAE2   8   8   LDA $2B
82:CAE4   8   8   AND #$01
82:CAE6   8   8   BNE $82:CAEE
82:CAE8   8   8   LDA $2B
82:CAEA   8   8   AND #$02
82:CAEC   8   8   BEQ $82:CB26      ; Otherwise either side contact can trigger the rebound.
82:CAEE   8   8   LDA #$0A
82:CAF0   8   8   JSL $848F07
82:CAF4   8   8   LDA #$0A
82:CAF6   8   8   STA $03           ; Select step $0A.
82:CAF8   8   8   LDA #$40
82:CAFA   8   8   STA $1E
82:CAFC   8   8   REP #$20
```

### 82:CAFE

Cross the arena, rebound and return to decision.

```asm
; Source    M   X   Instruction       Interpretation
82:CAFE  16   8   LDA #$03D5
82:CB01  16   8   STA $1C           ; Launch upward at $03D5.
82:CB03  16   8   LDA $11
82:CB05  16   8   AND #$0040
82:CB08  16   8   BEQ $82:CB12
82:CB0A  16   8   LDA #$FF00
82:CB0D  16   8   STA $1A           ; Right-facing actor rebounds with negative VX.
82:CB0F  16   8   JMP $CB26
```

### 82:CB12

Cross the arena, rebound and return to decision.

```asm
; Source    M   X   Instruction       Interpretation
82:CB12  16   8   LDA #$0100
82:CB15  16   8   STA $1A           ; Other side rebounds with positive VX.
82:CB17  16   8   JMP $CB26
```

### 82:CB1A

Cross the arena, rebound and return to decision.

```asm
; Source    M   X   Instruction       Interpretation
82:CB1A   8   8   SEP #$20
82:CB1C   8   8   LDA #$04
82:CB1E   8   8   JSL $848F07
82:CB22   8   8   LDA #$08
82:CB24   8   8   STA $03           ; Ground selected step eight.
82:CB26   8   8   SEP #$20
82:CB28   8   8   RTS
```

### 82:CB29

Cross the arena, rebound and return to decision.

```asm
; Source    M   X   Instruction       Interpretation
82:CB29   8   8   LDA $0F
82:CB2B   8   8   BMI $82:CB34
82:CB2D   8   8   JSL $848EEA
82:CB31   8   8   JMP $CB37         ; Transfer to $CB37 without another return address.
```

### 82:CB34

Cross the arena, rebound and return to decision.

```asm
; Source    M   X   Instruction       Interpretation
82:CB34   8   8   JSR $D137         ; Common decision reset.
82:CB37   8   8   RTS
```

### 82:CB38

Cross the arena, rebound and return to decision.

```asm
; Source    M   X   Instruction       Interpretation
82:CB38   8   8   JSL $848EEA
82:CB3C   8   8   JSL $8281E8
82:CB40   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:CB42

Cross the arena, rebound and return to decision.

```asm
; Source    M   X   Instruction       Interpretation
82:CB42  16   8   LDA $1C
82:CB44  16   8   CMP #$F700        ; Compare upward speed with -$0900 by sign of subtraction.
82:CB47  16   8   BPL $82:CB4E
82:CB49  16   8   LDA #$F700
82:CB4C  16   8   STA $1C           ; Clamp the falling velocity.
82:CB4E  16   8   SEP #$20
```

### 82:CB50

Cross the arena, rebound and return to decision.

```asm
; Source    M   X   Instruction       Interpretation
82:CB50   8   8   JSL $8491BE
82:CB54   8   8   LDA $2B
82:CB56   8   8   AND #$04
82:CB58   8   8   BEQ $82:CB64      ; Wait for floor contact.
82:CB5A   8   8   LDA #$0B
82:CB5C   8   8   JSL $848F07
82:CB60   8   8   LDA #$0C
82:CB62   8   8   STA $03           ; Set step $0C.
82:CB64   8   8   RTS
```

### 82:CB65

Cross the arena, rebound and return to decision.

```asm
; Source    M   X   Instruction       Interpretation
82:CB65   8   8   LDA $0F
82:CB67   8   8   BMI $82:CB70
82:CB69   8   8   JSL $848EEA
82:CB6D   8   8   JMP $CB73         ; Transfer to $CB73 without another return address.
```

### 82:CB70

Cross the arena, rebound and return to decision.

```asm
; Source    M   X   Instruction       Interpretation
82:CB70   8   8   JSR $D137         ; Return to decision after the animation event.
82:CB73   8   8   RTS
```

### 82:CB74

Cross the arena, rebound and return to decision.

```asm
; Source    M   X   Instruction       Interpretation
82:CB74   8   8   LDA $0F
82:CB76   8   8   BPL $82:CB8B
82:CB78   8   8   LDA #$01
82:CB7A   8   8   STA $35           ; Set one visit of delay.
82:CB7C   8   8   LDA #$00
82:CB7E   8   8   JSL $848F07
82:CB82   8   8   LDA #$0A
82:CB84   8   8   STA $02           ; Select decision action $0A.
82:CB86   8   8   STZ $03
82:CB88   8   8   JMP $CB8F
```

### 82:CB8B

Cross the arena, rebound and return to decision.

```asm
; Source    M   X   Instruction       Interpretation
82:CB8B   8   8   JSL $848EEA
82:CB8F   8   8   RTS               ; Return to the local caller.
```

### 82:CB90

Dispatch the first projectile action.

```asm
; Source    M   X   Instruction       Interpretation
82:CB90   8   8   LDX $03
82:CB92   8   8   JSR ($CB96,X)     ; Two steps selected by +$03.
82:CB95   8   8   RTS
```

### 82:CB9A

Emit projectile $29 with parameter $13.

```asm
; Source    M   X   Instruction       Interpretation
82:CB9A   8   8   LDA #$05
82:CB9C   8   8   JSL $848F07
82:CBA0   8   8   LDA #$08
82:CBA2   8   8   STA $35           ; Start the byte index at eight.
82:CBA4   8   8   LDA #$02
82:CBA6   8   8   STA $03           ; Select emission step two.
82:CBA8   8   8   STZ $39
82:CBAA   8   8   REP #$20
```

### 82:CBAC

Emit projectile $29 with parameter $13.

```asm
; Source    M   X   Instruction       Interpretation
82:CBAC  16   8   LDA #$CD25
82:CBAF  16   8   STA $20           ; Install descriptor $CD25.
82:CBB1  16   8   SEP #$20
```

### 82:CBB3

Emit projectile $29 with parameter $13.

```asm
; Source    M   X   Instruction       Interpretation
82:CBB3   8   8   RTS               ; Return to the local caller.
```

### 82:CBB4

Emit projectile $29 with parameter $13.

```asm
; Source    M   X   Instruction       Interpretation
82:CBB4   8   8   LDA $0F
82:CBB6   8   8   CMP #$80
82:CBB8   8   8   BNE $82:CBBD      ; Exact flag value $80 ends this action.
82:CBBA   8   8   JMP $CC5C
```

### 82:CBBD

Emit projectile $29 with parameter $13.

```asm
; Source    M   X   Instruction       Interpretation
82:CBBD   8   8   AND #$01
82:CBBF   8   8   BNE $82:CBC4      ; A clear low bit rearms emission.
82:CBC1   8   8   JMP $CC51
```

### 82:CBC4

Emit projectile $29 with parameter $13.

```asm
; Source    M   X   Instruction       Interpretation
82:CBC4   8   8   LDA $39
82:CBC6   8   8   BEQ $82:CBCB      ; A set latch skips further shots until rearmed.
82:CBC8   8   8   JMP $CC53
```

### 82:CBCB

Emit projectile $29 with parameter $13.

```asm
; Source    M   X   Instruction       Interpretation
82:CBCB   8   8   LDY $35
82:CBCD   8   8   DEY
82:CBCE   8   8   DEY
82:CBCF   8   8   STY $35           ; Subtract two from Y and retain it.
82:CBD1   8   8   CPY #$FF
82:CBD3   8   8   BNE $82:CBD8      ; Compare to $FF. An even starting value cannot reach this sentinel by twos alone.
82:CBD5   8   8   JMP $CC5C
```

### 82:CBD8

Emit projectile $29 with parameter $13.

```asm
; Source    M   X   Instruction       Interpretation
82:CBD8   8   8   REP #$10          ; The following path uses 8-bit A and 16-bit indexes.
```

### 82:CBDA

Emit projectile $29 with parameter $13.

```asm
; Source    M   X   Instruction       Interpretation
82:CBDA   8  16   JSL $828358       ; Try the eight-slot projectile pool.
82:CBDE   8  16   BEQ $82:CBE3
82:CBE0   8  16   JMP $CC5C         ; Failure ends the action.
```

### 82:CBE3

Emit projectile $29 with parameter $13.

```asm
; Source    M   X   Instruction       Interpretation
82:CBE3   8  16   LDA #$01
82:CBE5   8  16   STA $39           ; Set the one-shot latch.
82:CBE7   8  16   INC $0000,X
82:CBEA   8  16   LDA #$13
82:CBEC   8  16   STA $000B,X       ; Parameter $13.
82:CBEF   8  16   LDA #$29
82:CBF1   8  16   STA $000A,X       ; ID $29 belongs to the $1428 pool.
82:CBF4   8  16   LDA $11
82:CBF6   8  16   ORA $34
82:CBF8   8  16   STA $0011,X
82:CBFB   8  16   LDA $18
82:CBFD   8  16   STA $0018,X
82:CC00   8  16   LDA $16
82:CC02   8  16   STA $0016,X
82:CC05   8  16   LDA $11
82:CC07   8  16   AND #$40
82:CC09   8  16   BEQ $82:CC1C
82:CC0B   8  16   REP #$20
```

### 82:CC0D

Emit projectile $29 with parameter $13.

```asm
; Source    M   X   Instruction       Interpretation
82:CC0D  16  16   LDA $CD2F,Y       ; Read positive speed from DB:$CD2F plus Y.
82:CC10  16  16   STA $001A,X
82:CC13  16  16   LDA #$0017
82:CC16  16  16   STA $0000
82:CC19  16  16   JMP $CC2E
```

### 82:CC1C

Emit projectile $29 with parameter $13.

```asm
; Source    M   X   Instruction       Interpretation
82:CC1C   8  16   REP #$20          ; The following path uses 16-bit A and 16-bit indexes.
```

### 82:CC1E

Emit projectile $29 with parameter $13.

```asm
; Source    M   X   Instruction       Interpretation
82:CC1E  16  16   LDA $CD2F,Y       ; Negate the same entry for the other direction.
82:CC21  16  16   EOR #$FFFF
82:CC24  16  16   INC A
82:CC25  16  16   STA $001A,X
82:CC28  16  16   LDA #$FFE9
82:CC2B  16  16   STA $0000
82:CC2E  16  16   LDA #$0500
82:CC31  16  16   STA $001C,X       ; Set upward velocity $0500.
82:CC34  16  16   LDA #$FFF4
82:CC37  16  16   STA $0002
82:CC3A  16  16   LDA $05
82:CC3C  16  16   CLC
82:CC3D  16  16   ADC $0000
82:CC40  16  16   STA $0005,X       ; Muzzle X is actor X plus or minus 23.
82:CC43  16  16   LDA $08
82:CC45  16  16   CLC
82:CC46  16  16   ADC $0002
82:CC49  16  16   STA $0008,X       ; Muzzle Y is actor Y minus 12.
82:CC4C  16  16   SEP #$20
```

### 82:CC4E

Emit projectile $29 with parameter $13.

```asm
; Source    M   X   Instruction       Interpretation
82:CC4E   8  16   JMP $CC53         ; Transfer to $CC53 without another return address.
```

### 82:CC51

Emit projectile $29 with parameter $13.

```asm
; Source    M   X   Instruction       Interpretation
82:CC51   8   8   STZ $39           ; Rearm when the animation flag drops.
82:CC53   8   8   SEP #$10
82:CC55   8   8   JSL $848EEA
82:CC59   8   8   JMP $CC6E
```

### 82:CC5C

Emit projectile $29 with parameter $13.

```asm
; Source    M   X   Instruction       Interpretation
82:CC5C   8   8   SEP #$10
82:CC5E   8   8   LDA #$0F
82:CC60   8   8   STA $35           ; Load 15 before returning to decision.
82:CC62   8   8   LDA #$00
82:CC64   8   8   JSL $848F07
82:CC68   8   8   LDA #$0A
82:CC6A   8   8   STA $02           ; Set action $0A.
82:CC6C   8   8   STZ $03
82:CC6E   8   8   SEP #$10
82:CC70   8   8   RTS
```

### 82:CC71

Dispatch the second projectile action.

```asm
; Source    M   X   Instruction       Interpretation
82:CC71   8   8   LDX $03
82:CC73   8   8   JSR ($CC77,X)     ; Three steps control launch setup, individual attempts and a possible repeat.
82:CC76   8   8   RTS
```

### 82:CC7D

Prepare the second volley from relative player position.

```asm
; Source    M   X   Instruction       Interpretation
82:CC7D   8   8   LDA #$02
82:CC7F   8   8   STA $03           ; Select step two.
82:CC81   8   8   LDA #$06
82:CC83   8   8   JSL $848F07
82:CC87   8   8   LDA #$07
82:CC89   8   8   STA $35           ; Initialize seven attempts including the terminal decrement.
82:CC8B   8   8   STZ $39
82:CC8D   8   8   STZ $36
82:CC8F   8   8   STZ $3A
82:CC91   8   8   STZ $3E
82:CC93   8   8   REP #$20
```

### 82:CC95

Prepare the second volley from relative player position.

```asm
; Source    M   X   Instruction       Interpretation
82:CC95  16   8   LDA $08
82:CC97  16   8   SEC
82:CC98  16   8   SBC $0BB0
82:CC9B  16   8   CMP #$0050
82:CC9E  16   8   BMI $82:CCBF      ; Test vertical separation using N after subtracting 80.
82:CCA0  16   8   LDA $0BAD
82:CCA3  16   8   SEC
82:CCA4  16   8   SBC $05
82:CCA6  16   8   BPL $82:CCB4
82:CCA8  16   8   CMP #$FFE0
82:CCAB  16   8   BMI $82:CCBF      ; A sufficiently negative horizontal delta selects the times-eight branch.
82:CCAD  16   8   LSR A
82:CCAE  16   8   ORA #$F000
82:CCB1  16   8   JMP $CCBA         ; The negative half-delta path ORs $F000 after shifting.
```

### 82:CCB4

Prepare the second volley from relative player position.

```asm
; Source    M   X   Instruction       Interpretation
82:CCB4  16   8   CMP #$0020
82:CCB7  16   8   BPL $82:CCBF
82:CCB9  16   8   LSR A
82:CCBA  16   8   STA $1A
82:CCBC  16   8   JMP $CCCA         ; Transfer to $CCCA without another return address.
```

### 82:CCBF

Prepare the second volley from relative player position.

```asm
; Source    M   X   Instruction       Interpretation
82:CCBF  16   8   LDA $0BAD
82:CCC2  16   8   SEC
82:CCC3  16   8   SBC $05
82:CCC5  16   8   ASL A
82:CCC6  16   8   ASL A
82:CCC7  16   8   ASL A
82:CCC8  16   8   STA $1A           ; Otherwise store the horizontal delta multiplied by eight.
82:CCCA  16   8   LDA #$FCA0
82:CCCD  16   8   STA $1C           ; Upward velocity is negative $0360.
82:CCCF  16   8   LDA #$CD25
82:CCD2  16   8   STA $20           ; Use $CD25.
82:CCD4  16   8   SEP #$20
```

### 82:CCD6

Prepare the second volley from relative player position.

```asm
; Source    M   X   Instruction       Interpretation
82:CCD6   8   8   JSL $849086
82:CCDA   8   8   AND #$07
82:CCDC   8   8   LSR A
82:CCDD   8   8   BNE $82:CCE3      ; Only low-three-bit draws zero or one set +$36 to request a repeat.
82:CCDF   8   8   LDA #$01
82:CCE1   8   8   STA $36
82:CCE3   8   8   RTS
```

### 82:CCE4

Emit projectile $29 with parameter eight and optionally repeat.

```asm
; Source    M   X   Instruction       Interpretation
82:CCE4   8   8   LDA $3E
82:CCE6   8   8   BNE $82:CCED      ; The initial zero path decrements to $FF before the next visit.
82:CCE8   8   8   DEC $3E
82:CCEA   8   8   JMP $CCF7
```

### 82:CCED

Emit projectile $29 with parameter eight and optionally repeat.

```asm
; Source    M   X   Instruction       Interpretation
82:CCED   8   8   LDA #$20
82:CCEF   8   8   STA $3E           ; The nonzero path writes $20.
82:CCF1   8   8   LDA #$77
82:CCF3   8   8   JSL $8088CD
82:CCF7   8   8   LDA $0F
82:CCF9   8   8   BPL $82:CD02      ; A negative animation flag can terminate the volley.
82:CCFB   8   8   LDA $39
82:CCFD   8   8   BNE $82:CD02
82:CCFF   8   8   JMP $CD8F
```

### 82:CD02

Emit projectile $29 with parameter eight and optionally repeat.

```asm
; Source    M   X   Instruction       Interpretation
82:CD02   8   8   LDA $0F
82:CD04   8   8   AND #$01
82:CD06   8   8   BNE $82:CD0D
82:CD08   8   8   STZ $3A           ; A clear low bit resets the edge latch.
82:CD0A   8   8   JMP $CD86
```

### 82:CD0D

Emit projectile $29 with parameter eight and optionally repeat.

```asm
; Source    M   X   Instruction       Interpretation
82:CD0D   8   8   LDA $3A
82:CD0F   8   8   BEQ $82:CD14      ; Only an unlatched edge can shoot.
82:CD11   8   8   JMP $CD86
```

### 82:CD14

Emit projectile $29 with parameter eight and optionally repeat.

```asm
; Source    M   X   Instruction       Interpretation
82:CD14   8   8   DEC $35
82:CD16   8   8   LDA $35
82:CD18   8   8   BNE $82:CD1D      ; The seventh decrement ends emission before allocation.
82:CD1A   8   8   JMP $CD8F
```

### 82:CD1D

Emit projectile $29 with parameter eight and optionally repeat.

```asm
; Source    M   X   Instruction       Interpretation
82:CD1D   8   8   REP #$10          ; The following path uses 8-bit A and 16-bit indexes.
```

### 82:CD1F

Emit projectile $29 with parameter eight and optionally repeat.

```asm
; Source    M   X   Instruction       Interpretation
82:CD1F   8  16   JSL $828358       ; Try to reserve a projectile.
82:CD23   8  16   BNE $82:CD86      ; Failure still consumes a count and leaves the latch clear.
82:CD25   8  16   INC $3A           ; Latch only a successful allocation.
82:CD27   8  16   INC $0000,X
82:CD2A   8  16   LDA #$08
82:CD2C   8  16   STA $000B,X       ; Parameter eight.
82:CD2F   8  16   LDA #$29
82:CD31   8  16   STA $000A,X       ; ID $29.
82:CD34   8  16   LDA $11
82:CD36   8  16   ORA $34
82:CD38   8  16   STA $0011,X
82:CD3B   8  16   LDA $18
82:CD3D   8  16   STA $0018,X
82:CD40   8  16   LDA $16
82:CD42   8  16   STA $0016,X
82:CD45   8  16   REP #$20
```

### 82:CD47

Emit projectile $29 with parameter eight and optionally repeat.

```asm
; Source    M   X   Instruction       Interpretation
82:CD47  16  16   LDA $11
82:CD49  16  16   AND #$0040
82:CD4C  16  16   BNE $82:CD57      ; Choose negative or positive X offset 23.
82:CD4E  16  16   LDA #$FFE9
82:CD51  16  16   STA $0000
82:CD54  16  16   JMP $CD5D
```

### 82:CD57

Emit projectile $29 with parameter eight and optionally repeat.

```asm
; Source    M   X   Instruction       Interpretation
82:CD57  16  16   LDA #$0017
82:CD5A  16  16   STA $0000
82:CD5D  16  16   LDA #$0010
82:CD60  16  16   STA $0002
82:CD63  16  16   LDA $05
82:CD65  16  16   CLC
82:CD66  16  16   ADC $0000
82:CD69  16  16   STA $0005,X       ; Write child X.
82:CD6C  16  16   LDA $08
82:CD6E  16  16   CLC
82:CD6F  16  16   ADC $0002
82:CD72  16  16   STA $0008,X       ; Write Y plus 16.
82:CD75  16  16   LDA $1A
82:CD77  16  16   STA $001A,X       ; Copy prepared VX.
82:CD7A  16  16   LDA $1C
82:CD7C  16  16   STA $001C,X       ; Copy prepared VY.
82:CD7F  16  16   SEP #$20
```

### 82:CD81

Emit projectile $29 with parameter eight and optionally repeat.

```asm
; Source    M   X   Instruction       Interpretation
82:CD81   8  16   LDA #$40
82:CD83   8  16   STA $001E         ; Give the projectile acceleration $40.
```

### 82:CD86

Emit projectile $29 with parameter eight and optionally repeat.

```asm
; Source    M   X   Instruction       Interpretation
82:CD86   8  16   SEP #$10          ; The following path uses 8-bit A and 8-bit indexes.
```

### 82:CD88

Emit projectile $29 with parameter eight and optionally repeat.

```asm
; Source    M   X   Instruction       Interpretation
82:CD88   8   8   JSL $848EEA
82:CD8C   8   8   JMP $CDB4         ; Transfer to $CDB4 without another return address.
```

### 82:CD8F

Emit projectile $29 with parameter eight and optionally repeat.

```asm
; Source    M   X   Instruction       Interpretation
82:CD8F   8   8   LDA $36
82:CD91   8   8   BEQ $82:CDA4      ; The random repeat flag selects the next path.
82:CD93   8   8   LDA #$28
82:CD95   8   8   STA $35           ; Delay a repeat by 40.
82:CD97   8   8   LDA #$04          ; Select step four.
82:CD99   8   8   STA $03
82:CD9B   8   8   LDA #$00
82:CD9D   8   8   JSL $848F07
82:CDA1   8   8   JMP $CDB4
```

### 82:CDA4

Emit projectile $29 with parameter eight and optionally repeat.

```asm
; Source    M   X   Instruction       Interpretation
82:CDA4   8   8   LDA #$0F
82:CDA6   8   8   STA $35           ; Otherwise wait 15 in the decision action.
82:CDA8   8   8   LDA #$00
82:CDAA   8   8   JSL $848F07
82:CDAE   8   8   LDA #$0A
82:CDB0   8   8   STA $02
82:CDB2   8   8   STZ $03
82:CDB4   8   8   RTS
```

### 82:CDB5

Emit projectile $29 with parameter eight and optionally repeat.

```asm
; Source    M   X   Instruction       Interpretation
82:CDB5   8   8   DEC $35
82:CDB7   8   8   BNE $82:CDD0      ; Wait for repeat countdown expiration.
82:CDB9   8   8   LDA #$07
82:CDBB   8   8   STA $35           ; Refill the attempt counter.
82:CDBD   8   8   STZ $39
82:CDBF   8   8   STZ $3A
82:CDC1   8   8   STZ $36           ; Clear the repeat flag.
82:CDC3   8   8   LDA #$02
82:CDC5   8   8   STA $03           ; Resume step two.
82:CDC7   8   8   LDA #$06
82:CDC9   8   8   JSL $848F07
82:CDCD   8   8   JMP $CDD4
```

### 82:CDD0

Emit projectile $29 with parameter eight and optionally repeat.

```asm
; Source    M   X   Instruction       Interpretation
82:CDD0   8   8   JSL $848EEA
82:CDD4   8   8   RTS               ; Return to the local caller.
```

### 82:CDD5

Dispatch horizontal motion.

```asm
; Source    M   X   Instruction       Interpretation
82:CDD5   8   8   LDX $03
82:CDD7   8   8   JSR ($CDDB,X)     ; Three steps for initialization, animation gate and motion.
82:CDDA   8   8   RTS
```

### 82:CDE1

Move horizontally past the player until the signed threshold or side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CDE1   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:CDE3

Move horizontally past the player until the signed threshold or side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CDE3  16   8   LDA $11
82:CDE5  16   8   AND #$0040
82:CDE8  16   8   BNE $82:CDF2      ; Facing selects VX plus or minus $0260.
82:CDEA  16   8   LDA #$FDA0
82:CDED  16   8   STA $1A
82:CDEF  16   8   JMP $CDF7
```

### 82:CDF2

Move horizontally past the player until the signed threshold or side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CDF2  16   8   LDA #$0260
82:CDF5  16   8   STA $1A
82:CDF7  16   8   STZ $1C           ; Clear VY.
82:CDF9  16   8   LDA #$CD25
82:CDFC  16   8   STA $20           ; Install $CD25.
82:CDFE  16   8   SEP #$20
```

### 82:CE00

Move horizontally past the player until the signed threshold or side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CE00   8   8   LDA #$01
82:CE02   8   8   JSL $848F07
82:CE06   8   8   LDA #$02
82:CE08   8   8   STA $03           ; Enter step two.
82:CE0A   8   8   RTS
```

### 82:CE0B

Move horizontally past the player until the signed threshold or side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CE0B   8   8   LDA $0F
82:CE0D   8   8   BEQ $82:CE16      ; Wait until the full flag byte is zero.
82:CE0F   8   8   JSL $848EEA
82:CE13   8   8   JMP $CE1A
```

### 82:CE16

Move horizontally past the player until the signed threshold or side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CE16   8   8   LDA #$04
82:CE18   8   8   STA $03           ; Select movement step four.
82:CE1A   8   8   RTS
```

### 82:CE1B

Move horizontally past the player until the signed threshold or side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CE1B   8   8   JSL $82823E       ; Integrate VX.
82:CE1F   8   8   JSL $848EEA
82:CE23   8   8   JSL $8491BE       ; Resolve terrain.
82:CE27   8   8   LDA $2B
82:CE29   8   8   AND #$01
82:CE2B   8   8   BNE $82:CE6F
82:CE2D   8   8   LDA $2B
82:CE2F   8   8   AND #$02
82:CE31   8   8   BNE $82:CE6F      ; Either side bit ends the run.
82:CE33   8   8   LDA $11
82:CE35   8   8   AND #$40
82:CE37   8   8   BNE $82:CE47
82:CE39   8   8   REP #$20
```

### 82:CE3B

Move horizontally past the player until the signed threshold or side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CE3B  16   8   LDA $0BAD
82:CE3E  16   8   SEC
82:CE3F  16   8   SBC #$0020
82:CE42  16   8   STA $36           ; Left target equals player X minus 32.
82:CE44  16   8   JMP $CE52
```

### 82:CE47

Move horizontally past the player until the signed threshold or side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CE47   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:CE49

Move horizontally past the player until the signed threshold or side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CE49  16   8   LDA $0BAD
82:CE4C  16   8   CLC
82:CE4D  16   8   ADC #$0020
82:CE50  16   8   STA $36           ; Right target equals player X plus 32.
82:CE52  16   8   LDA $36
82:CE54  16   8   SEC
82:CE55  16   8   SBC $05
82:CE57  16   8   STA $36           ; Store target minus actor X.
82:CE59  16   8   LDA $11
82:CE5B  16   8   AND #$0040
82:CE5E  16   8   BNE $82:CE68
82:CE60  16   8   LDA $36
82:CE62  16   8   EOR #$FFFF
82:CE65  16   8   INC A
82:CE66  16   8   STA $36           ; Negate for leftward travel.
82:CE68  16   8   LDA $36
82:CE6A  16   8   CMP #$0000
82:CE6D  16   8   BPL $82:CE81      ; A nonnegative directed difference continues the run.
82:CE6F  16   8   SEP #$20
```

### 82:CE71

Move horizontally past the player until the signed threshold or side contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CE71   8   8   LDA #$08
82:CE73   8   8   STA $35           ; Otherwise wait eight.
82:CE75   8   8   LDA #$0A
82:CE77   8   8   STA $02           ; Return to decision.
82:CE79   8   8   STZ $03
82:CE7B   8   8   LDA #$00
82:CE7D   8   8   JSL $848F07
82:CE81   8   8   SEP #$20
82:CE83   8   8   RTS
```

### 82:CE84

Route the alternate jump through action zero.

```asm
; Source    M   X   Instruction       Interpretation
82:CE84   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:CE86

Route the alternate jump through action zero.

```asm
; Source    M   X   Instruction       Interpretation
82:CE86  16   8   LDA $11
82:CE88  16   8   AND #$0040
82:CE8B  16   8   BEQ $82:CE95      ; Select signed VX of magnitude $03C0.
82:CE8D  16   8   LDA #$03C0
82:CE90  16   8   STA $1A
82:CE92  16   8   JMP $CE9A
```

### 82:CE95

Route the alternate jump through action zero.

```asm
; Source    M   X   Instruction       Interpretation
82:CE95  16   8   LDA #$FC40
82:CE98  16   8   STA $1A
82:CE9A  16   8   LDA #$048A
82:CE9D  16   8   STA $1C           ; Upward velocity $048A.
82:CE9F  16   8   LDA #$CD1B
82:CEA2  16   8   STA $20           ; Descriptor $CD1B.
82:CEA4  16   8   SEP #$20
```

### 82:CEA6

Route the alternate jump through action zero.

```asm
; Source    M   X   Instruction       Interpretation
82:CEA6   8   8   LDA #$40
82:CEA8   8   8   STA $1E
82:CEAA   8   8   LDA #$00
82:CEAC   8   8   STA $02           ; Set action zero.
82:CEAE   8   8   LDA #$02
82:CEB0   8   8   STA $03           ; Start directly at step two.
82:CEB2   8   8   LDA #$01
82:CEB4   8   8   STA $3A           ; Set the variant flag.
82:CEB6   8   8   LDA #$03
82:CEB8   8   8   STA $39           ; Seed launch count three.
82:CEBA   8   8   LDA #$02
82:CEBC   8   8   JSL $848F07
82:CEC0   8   8   RTS
```

### 82:CEC1

Classify the two integer coordinate distances at the decision point.

```asm
; Source    M   X   Instruction       Interpretation
82:CEC1   8   8   JSL $879ED4       ; Run the shared orientation helper.
82:CEC5   8   8   JSL $8491BE       ; Refresh terrain.
82:CEC9   8   8   LDA $35
82:CECB   8   8   BEQ $82:CED2      ; Only a zero timer at entry permits a draw.
82:CECD   8   8   DEC $35           ; A nonzero timer decrements then jumps to shared cleanup.
82:CECF   8   8   JMP $CFB0
```

### 82:CED2

Classify the two integer coordinate distances at the decision point.

```asm
; Source    M   X   Instruction       Interpretation
82:CED2   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:CED4

Classify the two integer coordinate distances at the decision point.

```asm
; Source    M   X   Instruction       Interpretation
82:CED4  16   8   LDA $0BAD
82:CED7  16   8   SEC
82:CED8  16   8   SBC $05
82:CEDA  16   8   BCS $82:CEE0      ; Use borrow to obtain horizontal magnitude.
82:CEDC  16   8   EOR #$FFFF
82:CEDF  16   8   INC A
82:CEE0  16   8   CMP #$0080
82:CEE3  16   8   BPL $82:CEEE      ; Branch on sign after subtracting $80.
82:CEE5  16   8   SEP #$20
```

### 82:CEE7

Classify the two integer coordinate distances at the decision point.

```asm
; Source    M   X   Instruction       Interpretation
82:CEE7   8   8   LDA #$01
82:CEE9   8   8   STA $39           ; Set +$39 for near X.
82:CEEB   8   8   JMP $CEF2
```

### 82:CEEE

Classify the two integer coordinate distances at the decision point.

```asm
; Source    M   X   Instruction       Interpretation
82:CEEE  16   8   SEP #$20          ; The following path uses 8-bit A and 8-bit indexes.
```

### 82:CEF0

Classify the two integer coordinate distances at the decision point.

```asm
; Source    M   X   Instruction       Interpretation
82:CEF0   8   8   STZ $39           ; Clear for far X.
82:CEF2   8   8   REP #$20
```

### 82:CEF4

Classify the two integer coordinate distances at the decision point.

```asm
; Source    M   X   Instruction       Interpretation
82:CEF4  16   8   LDA $0BB0
82:CEF7  16   8   SEC
82:CEF8  16   8   SBC $08
82:CEFA  16   8   BCS $82:CF00      ; Obtain vertical magnitude.
82:CEFC  16   8   EOR #$FFFF
82:CEFF  16   8   INC A
82:CF00  16   8   CMP #$0080
82:CF03  16   8   BMI $82:CF0E      ; Here the corresponding near case clears +$3A.
82:CF05  16   8   SEP #$20
```

### 82:CF07

Classify the two integer coordinate distances at the decision point.

```asm
; Source    M   X   Instruction       Interpretation
82:CF07   8   8   LDA #$01
82:CF09   8   8   STA $3A           ; Set +$3A for far Y.
82:CF0B   8   8   JMP $CF12
```

### 82:CF0E

Classify the two integer coordinate distances at the decision point.

```asm
; Source    M   X   Instruction       Interpretation
82:CF0E  16   8   SEP #$20          ; The following path uses 8-bit A and 8-bit indexes.
```

### 82:CF10

Classify the two integer coordinate distances at the decision point.

```asm
; Source    M   X   Instruction       Interpretation
82:CF10   8   8   STZ $3A           ; Classify the two integer coordinate distances at the decision point.
```

### 82:CF12

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF12   8   8   JSR $D148         ; Obtain an index from zero through fifteen.
82:CF15   8   8   LDA $3A
82:CF17   8   8   BEQ $82:CF51      ; Near Y uses the lower two branches.
82:CF19   8   8   LDA $39
82:CF1B   8   8   BEQ $82:CF37      ; Far Y, near X maps 0..4 to $04, 5..9 to $06, 10..13 to $00 and 14..15 to $08.
82:CF1D   8   8   LDA $36
82:CF1F   8   8   CMP #$05
82:CF21   8   8   BPL $82:CF26
82:CF23   8   8   JMP $CF97
```

### 82:CF26

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF26   8   8   CMP #$0A
82:CF28   8   8   BPL $82:CF2D
82:CF2A   8   8   JMP $CFA5         ; Transfer to $CFA5 without another return address.
```

### 82:CF2D

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF2D   8   8   CMP #$0E
82:CF2F   8   8   BPL $82:CF34
82:CF31   8   8   JMP $CFAC         ; Transfer to $CFAC without another return address.
```

### 82:CF34

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF34   8   8   JMP $CF90         ; Transfer to $CF90 without another return address.
```

### 82:CF37

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF37   8   8   LDA $36           ; Far Y, far X maps 0..3 to $04, 4..5 to $06, 6..7 to $08 and 8..15 to $00.
82:CF39   8   8   CMP #$04
82:CF3B   8   8   BPL $82:CF40
82:CF3D   8   8   JMP $CF97
```

### 82:CF40

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF40   8   8   CMP #$06
82:CF42   8   8   BPL $82:CF47
82:CF44   8   8   JMP $CFA5         ; Transfer to $CFA5 without another return address.
```

### 82:CF47

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF47   8   8   CMP #$08
82:CF49   8   8   BPL $82:CF4E
82:CF4B   8   8   JMP $CF90         ; Transfer to $CF90 without another return address.
```

### 82:CF4E

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF4E   8   8   JMP $CFAC         ; Transfer to $CFAC without another return address.
```

### 82:CF51

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF51   8   8   LDA $39
82:CF53   8   8   BEQ $82:CF76      ; Near Y, near X maps 0..1 to $02, 2..3 to $04, 4..8 to $06, 9..13 to $08 and 14..15 to $00.
82:CF55   8   8   LDA $36
82:CF57   8   8   CMP #$02
82:CF59   8   8   BPL $82:CF5E
82:CF5B   8   8   JMP $CF9E
```

### 82:CF5E

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF5E   8   8   CMP #$04
82:CF60   8   8   BPL $82:CF65
82:CF62   8   8   JMP $CF97         ; Transfer to $CF97 without another return address.
```

### 82:CF65

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF65   8   8   CMP #$09
82:CF67   8   8   BPL $82:CF6C
82:CF69   8   8   JMP $CFA5         ; Transfer to $CFA5 without another return address.
```

### 82:CF6C

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF6C   8   8   CMP #$0E
82:CF6E   8   8   BPL $82:CF73
82:CF70   8   8   JMP $CF90         ; Transfer to $CF90 without another return address.
```

### 82:CF73

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF73   8   8   JMP $CFAC         ; Transfer to $CFAC without another return address.
```

### 82:CF76

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF76   8   8   LDA $36           ; Near Y, far X maps 0..1 to $02, 2..3 to $04, 4..11 to $06 and 12..15 to $08.
82:CF78   8   8   CMP #$02
82:CF7A   8   8   BPL $82:CF7F
82:CF7C   8   8   JMP $CF9E
```

### 82:CF7F

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF7F   8   8   CMP #$04
82:CF81   8   8   BPL $82:CF86
82:CF83   8   8   JMP $CF97         ; Transfer to $CF97 without another return address.
```

### 82:CF86

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF86   8   8   CMP #$0C
82:CF88   8   8   BPL $82:CF8D
82:CF8A   8   8   JMP $CFA5         ; Transfer to $CFA5 without another return address.
```

### 82:CF8D

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF8D   8   8   JMP $CF90         ; Transfer to $CF90 without another return address.
```

### 82:CF90

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF90   8   8   LDA #$08
82:CF92   8   8   STA $02           ; Alternate jump.
82:CF94   8   8   JMP $CFB0
```

### 82:CF97

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF97   8   8   LDA #$04
82:CF99   8   8   STA $02           ; Second volley.
82:CF9B   8   8   JMP $CFB0
```

### 82:CF9E

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CF9E   8   8   LDA #$02
82:CFA0   8   8   STA $02           ; First volley.
82:CFA2   8   8   JMP $CFB0
```

### 82:CFA5

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CFA5   8   8   LDA #$06
82:CFA7   8   8   STA $02           ; Horizontal run.
82:CFA9   8   8   JMP $CFB0
```

### 82:CFAC

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CFAC   8   8   LDA #$00
82:CFAE   8   8   STA $02           ; Main leap.
82:CFB0   8   8   STZ $3A           ; Clear variant and count even on waiting visits.
82:CFB2   8   8   STZ $39
82:CFB4   8   8   STZ $36
82:CFB6   8   8   STZ $37
82:CFB8   8   8   STZ $3C           ; Rearm the hit reaction.
82:CFBA   8   8   STZ $1F1D         ; Clear the global reaction code.
82:CFBD   8   8   REP #$20
```

### 82:CFBF

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CFBF  16   8   LDA #$CD11
82:CFC2  16   8   STA $20           ; Restore $CD11.
82:CFC4  16   8   SEP #$20
```

### 82:CFC6

Map the random nibble to an action and clear transient attack flags.

```asm
; Source    M   X   Instruction       Interpretation
82:CFC6   8   8   JSL $848EEA
82:CFCA   8   8   RTS               ; Return to the local caller.
```

### 82:CFCB

Dispatch forced reaction.

```asm
; Source    M   X   Instruction       Interpretation
82:CFCB   8   8   LDX $03
82:CFCD   8   8   JSR ($CFD1,X)     ; Three reaction steps.
82:CFD0   8   8   RTS
```

### 82:CFD7

Knock back, redirect at walls and leave on ground contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CFD7   8   8   JSR $D188         ; Call the shared launch routine.
82:CFDA   8   8   LDA #$02
82:CFDC   8   8   STA $03           ; Select step two.
82:CFDE   8   8   RTS
```

### 82:CFDF

Knock back, redirect at walls and leave on ground contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CFDF   8   8   JSL $848EEA
82:CFE3   8   8   JSL $8281E8       ; Integrate with acceleration.
82:CFE7   8   8   JSL $8491BE
82:CFEB   8   8   LDA $2B
82:CFED   8   8   AND #$01
82:CFEF   8   8   BNE $82:D003      ; First wall redirects left.
82:CFF1   8   8   LDA $2B
82:CFF3   8   8   AND #$02
82:CFF5   8   8   BEQ $82:D00C      ; Other wall redirects right.
82:CFF7   8   8   REP #$20
```

### 82:CFF9

Knock back, redirect at walls and leave on ground contact.

```asm
; Source    M   X   Instruction       Interpretation
82:CFF9  16   8   LDA #$0100
82:CFFC  16   8   STA $1A
82:CFFE  16   8   SEP #$20          ; The following path uses 8-bit A and 8-bit indexes.
```

### 82:D000

Knock back, redirect at walls and leave on ground contact.

```asm
; Source    M   X   Instruction       Interpretation
82:D000   8   8   JMP $D00C         ; Transfer to $D00C without another return address.
```

### 82:D003

Knock back, redirect at walls and leave on ground contact.

```asm
; Source    M   X   Instruction       Interpretation
82:D003   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:D005

Knock back, redirect at walls and leave on ground contact.

```asm
; Source    M   X   Instruction       Interpretation
82:D005  16   8   LDA #$FF00
82:D008  16   8   STA $1A
82:D00A  16   8   SEP #$20          ; The following path uses 8-bit A and 8-bit indexes.
```

### 82:D00C

Knock back, redirect at walls and leave on ground contact.

```asm
; Source    M   X   Instruction       Interpretation
82:D00C   8   8   LDA $2B
82:D00E   8   8   AND #$04
82:D010   8   8   BEQ $82:D01C      ; Continue until grounded.
82:D012   8   8   LDA #$0B
82:D014   8   8   JSL $848F07
82:D018   8   8   LDA #$04
82:D01A   8   8   STA $03           ; Select step four.
82:D01C   8   8   RTS
```

### 82:D01D

Knock back, redirect at walls and leave on ground contact.

```asm
; Source    M   X   Instruction       Interpretation
82:D01D   8   8   LDA $0F
82:D01F   8   8   BPL $82:D025      ; Bit 7 changes whether animation advances, not the unconditional return to decision.
82:D021   8   8   JSL $848EEA
82:D025   8   8   LDA #$01
82:D027   8   8   STA $35           ; Wait one.
82:D029   8   8   LDA #$0A
82:D02B   8   8   STA $02           ; Request decision action.
82:D02D   8   8   STZ $03
82:D02F   8   8   LDA #$00
82:D031   8   8   JSL $848F07
82:D035   8   8   RTS
```

### 82:D036

Process defeat and gate visibility.

```asm
; Source    M   X   Instruction       Interpretation
82:D036   8   8   LDX $02
82:D038   8   8   JSR ($D043,X)     ; Two substates use $D043.
82:D03B   8   8   LDA $3B
82:D03D   8   8   BNE $82:D042      ; Nonzero +$3B bypasses visibility.
82:D03F   8   8   JMP $80B4         ; Otherwise tail-call visibility.
```

### 82:D042

Process defeat and gate visibility.

```asm
; Source    M   X   Instruction       Interpretation
82:D042   8   8   RTL               ; Return to the long-call site.
```

### 82:D047

Delay defeat launch for 32 countdown visits.

```asm
; Source    M   X   Instruction       Interpretation
82:D047   8   8   LDA $34
82:D049   8   8   TSB $11           ; Restore saved flags.
82:D04B   8   8   LDA $35
82:D04D   8   8   BEQ $82:D054      ; The launch branch needs zero on entry. The decrement to zero still returns.
82:D04F   8   8   DEC $35
82:D051   8   8   JMP $D06C
```

### 82:D054

Delay defeat launch for 32 countdown visits.

```asm
; Source    M   X   Instruction       Interpretation
82:D054   8   8   STZ $1F13         ; Clear the three restricted update flags.
82:D057   8   8   STZ $1F14
82:D05A   8   8   STZ $1F17
82:D05D   8   8   LDA #$07
82:D05F   8   8   JSL $848F07
82:D063   8   8   JSR $D188         ; Initialize the defeat launch.
82:D066   8   8   LDA #$02
82:D068   8   8   STA $02           ; Select step two.
82:D06A   8   8   STZ $35           ; Clear the clock for airborne processing.
82:D06C   8   8   RTS
```

### 82:D06D

Land, start the terminal effect countdown and signal the parent.

```asm
; Source    M   X   Instruction       Interpretation
82:D06D   8   8   JSL $848EEA
82:D071   8   8   LDA $35
82:D073   8   8   BNE $82:D0AF      ; A running countdown skips movement.
82:D075   8   8   JSL $8281E8       ; Integrate while airborne.
82:D079   8   8   JSL $8491BE
82:D07D   8   8   LDA $2B
82:D07F   8   8   AND #$01
82:D081   8   8   BNE $82:D095      ; Wall bit zero selects -256.
82:D083   8   8   LDA $2B
82:D085   8   8   AND #$02
82:D087   8   8   BEQ $82:D09E      ; Wall bit one selects +256.
82:D089   8   8   REP #$20
```

### 82:D08B

Land, start the terminal effect countdown and signal the parent.

```asm
; Source    M   X   Instruction       Interpretation
82:D08B  16   8   LDA #$0100
82:D08E  16   8   STA $1A
82:D090  16   8   SEP #$20          ; The following path uses 8-bit A and 8-bit indexes.
```

### 82:D092

Land, start the terminal effect countdown and signal the parent.

```asm
; Source    M   X   Instruction       Interpretation
82:D092   8   8   JMP $D09E         ; Transfer to $D09E without another return address.
```

### 82:D095

Land, start the terminal effect countdown and signal the parent.

```asm
; Source    M   X   Instruction       Interpretation
82:D095   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:D097

Land, start the terminal effect countdown and signal the parent.

```asm
; Source    M   X   Instruction       Interpretation
82:D097  16   8   LDA #$FF00
82:D09A  16   8   STA $1A
82:D09C  16   8   SEP #$20          ; The following path uses 8-bit A and 8-bit indexes.
```

### 82:D09E

Land, start the terminal effect countdown and signal the parent.

```asm
; Source    M   X   Instruction       Interpretation
82:D09E   8   8   LDA $2B
82:D0A0   8   8   AND #$04
82:D0A2   8   8   BEQ $82:D0E6      ; Wait for floor bit two.
82:D0A4   8   8   JSR $D151         ; Try the burst once.
82:D0A7   8   8   LDA #$01
82:D0A9   8   8   STA $3B           ; Mark the terminal phase.
82:D0AB   8   8   LDA #$50
82:D0AD   8   8   STA $35           ; Seed 80.
82:D0AF   8   8   REP #$20
```

### 82:D0B1

Land, start the terminal effect countdown and signal the parent.

```asm
; Source    M   X   Instruction       Interpretation
82:D0B1  16   8   LDA #$FFE1
82:D0B4  16   8   STA $0000
82:D0B7  16   8   STA $0002
82:D0BA  16   8   LDA #$001F
82:D0BD  16   8   STA $0004
82:D0C0  16   8   STA $0006
82:D0C3  16   8   LDA #$0003
82:D0C6  16   8   STA $0008
82:D0C9  16   8   SEP #$20          ; The following path uses 8-bit A and 8-bit indexes.
```

### 82:D0CB

Land, start the terminal effect countdown and signal the parent.

```asm
; Source    M   X   Instruction       Interpretation
82:D0CB   8   8   JSL $84A4C6       ; Call the effect service with signed bounds -31 through 31.
82:D0CF   8   8   DEC $35           ; Count the landing visit immediately.
82:D0D1   8   8   BNE $82:D0E6
82:D0D3   8   8   STZ $0BD8         ; Clear the two control flags.
82:D0D6   8   8   STZ $1F0C
82:D0D9   8   8   JSL $849FFE
82:D0DD   8   8   LDA #$00
82:D0DF   8   8   STA $1F3F         ; Clear $1F3F, allowing the waiting Sigma controller to advance.
82:D0E2   8   8   JSL $828398       ; Release the enemy's direct-page record.
82:D0E6   8   8   RTS
```

### 82:D0E7

Prepare a fast crossing, reset a decision or draw an index.

```asm
; Source    M   X   Instruction       Interpretation
82:D0E7   8   8   LDA $11
82:D0E9   8   8   AND #$40
82:D0EB   8   8   BEQ $82:D0FB      ; Facing selects sign of velocity magnitude $0610.
82:D0ED   8   8   REP #$20
```

### 82:D0EF

Prepare a fast crossing, reset a decision or draw an index.

```asm
; Source    M   X   Instruction       Interpretation
82:D0EF  16   8   LDA #$0600
82:D0F2  16   8   CLC
82:D0F3  16   8   ADC #$0010
82:D0F6  16   8   STA $1A
82:D0F8  16   8   JMP $D106         ; Transfer to $D106 without another return address.
```

### 82:D0FB

Prepare a fast crossing, reset a decision or draw an index.

```asm
; Source    M   X   Instruction       Interpretation
82:D0FB   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:D0FD

Prepare a fast crossing, reset a decision or draw an index.

```asm
; Source    M   X   Instruction       Interpretation
82:D0FD  16   8   LDA #$FA00
82:D100  16   8   SEC
82:D101  16   8   SBC #$0010
82:D104  16   8   STA $1A
82:D106  16   8   STZ $1C           ; Clear vertical velocity.
82:D108  16   8   SEP #$20
```

### 82:D10A

Prepare a fast crossing, reset a decision or draw an index.

```asm
; Source    M   X   Instruction       Interpretation
82:D10A   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:D10C

Prepare a fast crossing, reset a decision or draw an index.

```asm
; Source    M   X   Instruction       Interpretation
82:D10C  16   8   LDA $0BAD
82:D10F  16   8   SEC
82:D110  16   8   SBC $05
82:D112  16   8   BCS $82:D118      ; Form absolute horizontal separation.
82:D114  16   8   EOR #$FFFF
82:D117  16   8   INC A
82:D118  16   8   CMP #$0080
82:D11B  16   8   BPL $82:D124      ; Choose acceleration $30 for short range.
82:D11D  16   8   LDX #$30
82:D11F  16   8   STX $1E
82:D121  16   8   JMP $D134
```

### 82:D124

Prepare a fast crossing, reset a decision or draw an index.

```asm
; Source    M   X   Instruction       Interpretation
82:D124  16   8   CMP #$00A0
82:D127  16   8   BPL $82:D130      ; Middle range selects $28. Long range selects $10.
82:D129  16   8   LDX #$28
82:D12B  16   8   STX $1E
82:D12D  16   8   JMP $D134
```

### 82:D130

Prepare a fast crossing, reset a decision or draw an index.

```asm
; Source    M   X   Instruction       Interpretation
82:D130  16   8   LDX #$10
82:D132  16   8   STX $1E
82:D134  16   8   SEP #$20          ; The following path uses 8-bit A and 8-bit indexes.
```

### 82:D136

Prepare a fast crossing, reset a decision or draw an index.

```asm
; Source    M   X   Instruction       Interpretation
82:D136   8   8   RTS               ; Return to the local caller.
```

### 82:D137

Prepare a fast crossing, reset a decision or draw an index.

```asm
; Source    M   X   Instruction       Interpretation
82:D137   8   8   STZ $03
82:D139   8   8   LDA #$0A          ; Request decision action ten.
82:D13B   8   8   STA $02
82:D13D   8   8   LDA #$00
82:D13F   8   8   JSL $848F07
82:D143   8   8   LDA #$08
82:D145   8   8   STA $35           ; Set eight delay visits.
82:D147   8   8   RTS
```

### 82:D148

Prepare a fast crossing, reset a decision or draw an index.

```asm
; Source    M   X   Instruction       Interpretation
82:D148   8   8   JSL $849086       ; Call the generator.
82:D14C   8   8   AND #$0F          ; Retain a four-bit index.
82:D14E   8   8   STA $36
82:D150   8   8   RTS
```

### 82:D151

Allocate up to sixteen terminal effects.

```asm
; Source    M   X   Instruction       Interpretation
82:D151   8   8   REP #$10          ; The following path uses 8-bit A and 16-bit indexes.
```

### 82:D153

Allocate up to sixteen terminal effects.

```asm
; Source    M   X   Instruction       Interpretation
82:D153   8  16   LDY #$0010        ; Start Y at sixteen.
82:D156   8  16   JSL $8282D3       ; Try the small-record allocator with 16-bit Y.
82:D15A   8  16   BNE $82:D185      ; Stop at the first allocation failure.
82:D15C   8  16   INC $0000,X
82:D15F   8  16   LDA #$2B
82:D161   8  16   STA $000A,X       ; Set pool-local ID $2B.
82:D164   8  16   REP #$20
```

### 82:D166

Allocate up to sixteen terminal effects.

```asm
; Source    M   X   Instruction       Interpretation
82:D166  16  16   LDA $05
82:D168  16  16   STA $0005,X
82:D16B  16  16   LDA $08
82:D16D  16  16   STA $0008,X       ; Copy actor integer coordinates.
82:D170  16  16   STZ $000C,X       ; Clear the child reservation word.
82:D173  16  16   SEP #$20
```

### 82:D175

Allocate up to sixteen terminal effects.

```asm
; Source    M   X   Instruction       Interpretation
82:D175   8  16   LDA $CD37,Y       ; Read DB:$CD37 plus Y. Descending Y=16..1 consumes $CD47 through $CD38.
82:D178   8  16   STA $000B,X       ; Store that byte as the effect parameter.
82:D17B   8  16   LDA $11
82:D17D   8  16   ORA $34
82:D17F   8  16   STA $0011,X       ; Merge the saved flag mask.
82:D182   8  16   DEY
82:D183   8  16   BNE $82:D156      ; Stop before index zero.
82:D185   8  16   SEP #$10
```

### 82:D187

Allocate up to sixteen terminal effects.

```asm
; Source    M   X   Instruction       Interpretation
82:D187   8   8   RTS               ; Return to the local caller.
```

### 82:D188

Launch away from the player for reaction or defeat.

```asm
; Source    M   X   Instruction       Interpretation
82:D188   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:D18A

Launch away from the player for reaction or defeat.

```asm
; Source    M   X   Instruction       Interpretation
82:D18A  16   8   LDA $0BAD
82:D18D  16   8   SEC
82:D18E  16   8   SBC $05
82:D190  16   8   BCS $82:D1AD      ; No borrow places the player at or to the right and selects negative VX.
82:D192  16   8   LDA $02
82:D194  16   8   CMP #$000C        ; The comparison reads the word spanning +$02 and +$03.
82:D197  16   8   BEQ $82:D1A3
82:D199  16   8   REP #$20
82:D19B  16   8   LDA #$0280
82:D19E  16   8   STA $1A           ; Store +640.
82:D1A0  16   8   JMP $D1CD
```

### 82:D1A3

Launch away from the player for reaction or defeat.

```asm
; Source    M   X   Instruction       Interpretation
82:D1A3  16   8   REP #$20
82:D1A5  16   8   LDA #$0280
82:D1A8  16   8   STA $1A
82:D1AA  16   8   JMP $D1C5         ; Transfer to $D1C5 without another return address.
```

### 82:D1AD

Launch away from the player for reaction or defeat.

```asm
; Source    M   X   Instruction       Interpretation
82:D1AD  16   8   LDA $02
82:D1AF  16   8   CMP #$000C
82:D1B2  16   8   BEQ $82:D1BE
82:D1B4  16   8   REP #$20
82:D1B6  16   8   LDA #$FD80
82:D1B9  16   8   STA $1A           ; Store -640.
82:D1BB  16   8   JMP $D1CD
```

### 82:D1BE

Launch away from the player for reaction or defeat.

```asm
; Source    M   X   Instruction       Interpretation
82:D1BE  16   8   REP #$20
82:D1C0  16   8   LDA #$FD80
82:D1C3  16   8   STA $1A
82:D1C5  16   8   LDA #$0280
82:D1C8  16   8   STA $1C           ; The exact word $000C selects +640 vertical velocity.
82:D1CA  16   8   JMP $D1D2
```

### 82:D1CD

Launch away from the player for reaction or defeat.

```asm
; Source    M   X   Instruction       Interpretation
82:D1CD  16   8   LDA #$0480
82:D1D0  16   8   STA $1C           ; Otherwise use +1152.
82:D1D2  16   8   LDA #$CD1B
82:D1D5  16   8   STA $20           ; Set descriptor $CD1B.
82:D1D7  16   8   SEP #$20
```

### 82:D1D9

Launch away from the player for reaction or defeat.

```asm
; Source    M   X   Instruction       Interpretation
82:D1D9   8   8   LDA #$40
82:D1DB   8   8   STA $1E           ; Use acceleration 64.
82:D1DD   8   8   RTS
```

### 82:8398

Retire the direct page.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20          ; The following path uses 16-bit A and 8-bit indexes.
```

### 82:839A

Retire the direct page.

```asm
; Source    M   X   Instruction       Interpretation
82:839A  16   8   STZ $00           ; Clear words at offsets zero, two and fourteen.
82:839C  16   8   STZ $02
82:839E  16   8   STZ $0E
82:83A0  16   8   SEP #$20          ; Restore byte A.
```

### 82:83A2

Retire the direct page.

```asm
; Source    M   X   Instruction       Interpretation
82:83A2   8   8   RTL               ; Return to the long-call site.
```

### 82:82D3

Small record allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30          ; The following path uses 16-bit A and 16-bit indexes.
```

### 82:82D5

Small record allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:82D5  16  16   LDX #$1928        ; Start at $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; Branch to common zero exit on success.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Stride 32 over 31 entries.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Stop before $1D08.
82:82E8  16  16   SEP #$20
```

### 82:82EA

Small record allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:82EA   8  16   LDA #$01
82:82EC   8  16   RTL               ; Return to the long-call site.
```

### 82:8358

Projectile allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8  16   REP #$30          ; The following path uses 16-bit A and 16-bit indexes.
```

### 82:835A

Projectile allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:835A  16  16   LDX #$1428        ; Start at $1428.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; Free word returns Z set.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Stride 64 over eight entries.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Stop before $1628.
82:836D  16  16   SEP #$20
```

### 82:836F

Projectile allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:836F   8  16   LDA #$01
82:8371   8  16   RTL               ; Return to the long-call site.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/Data/catalog.json`
- `docs/bosses/X1.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/12.xlevel`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Velguarder/Velguarder.cs`

## Open questions

- Static analysis only. The stage tuple, two dispatch levels and flag handshake establish a route, not a played encounter or a visual identification. The checked Velguarder class is empty and BaseEngine routes $65 to JediSigma. The project boss review leaves the child factory open. No live boss or campaign parity claim.
- The search for direct writes of ID $26 found other banks at $82:D8F0 and $88:B18A. They follow $82:82D3 and $82:8358, so neither creates this enemy. The scan cannot rule out computed IDs or additional parent paths.
- The replay consequences of slot ordering, simultaneous player defeat, animation flags, exceptional damage responses and stage resets remain open. Contact and terrain calls are interpreted at their interfaces. No animation or sound assets were examined.
- Direction and distance decisions use the exact flag tests shown. The near/far descriptions assume ordinary stage coordinates where the 16-bit magnitude minus threshold does not wrap into a misleading sign. Timing counts are visits, not video frames.
- The first projectile sequence starts with an even index and subtracts two. Its comparison to $FF cannot by itself bound that even progression. Animation events can end the sequence. The four verified speed words do not establish a safe bound on every possible dynamic index.
