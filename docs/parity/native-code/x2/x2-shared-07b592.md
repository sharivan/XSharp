# X2 — B74. Crystal Snail landing requests, stored angle and display origin

Entry $07:B592, file $03B592. With DBR $06, word A, byte indexes and D=$0D18, the alignment path clears the angle before its final batch. On the stage-six entrance the three CPU requests all use zero. Publishing the six transfer records precedes the angle update to 504. The CPU reuses the same source addresses while bouncing and changes the terrain descriptor on emergence.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body | +$03 | 1 | Intro phase. | `07:B464`, `07:B56E`, `07:B58A`, `07:B5C0` |
| Body | +$08 | 2 | Whole Y. | `07:B4B6`, `08:D261` |
| Body | +$16 | 1 | Assembly group. | `07:B493`, `07:BE85` |
| Body | +$20 | 2 | Terrain shape pointer. | `07:BE96`, `08:CE59`, `08:CDFB` |
| Body | +$34 | 1 | Bounces remaining. | `07:B58E`, `07:B5BA` |
| Body | +$3B | 2 | Next angle. Later than the completed requests at the same visit. | `07:B592`, `07:BDCA`, `07:BDCF`, `07:BE5D` |
| Body | +$3D | 1 | Current part. | `07:BE25`, `07:BE40`, `07:BE48` |
| Body | +$3E | 2 | Angular step. | `07:B4C5`, `07:B573`, `07:BE58` |
| Command | $7F80 | 24 | Eight parameters at three-byte intervals. | `07:BDCC`, `07:BDD9`, `07:BDE4`, `07:BDEF`, `07:BDFA`, `07:BE05`, `07:BE12`, `07:BE2A` |
| Queue | $0500 | 48 | Six records with source and destination addresses. | `08:E351`, `08:E357`, `08:E375`, `08:E37B` |
| Queue | $00A4 | 1 | Published end cursor. | `08:E30F`, `08:E397` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:B475` | `89 B4` | `07` | `07:B489` | `07:B466` | Intro phase 0. |
| `07:B477` | `CC B4` | `07` | `07:B4CC` | `07:B466` | Intro phase 2. |
| `07:B47F` | `4D B5` | `07` | `07:B54D` | `07:B466` | Intro phase 10. |
| `07:B481` | `59 B5` | `07` | `07:B559` | `07:B466` | Intro phase 12. |
| `07:B483` | `7A B5` | `07` | `07:B57A` | `07:B466` | Intro phase 14. |
| `07:B487` | `AE B5` | `07` | `07:B5AE` | `07:B466` | Intro phase 18. |
| `07:B46E` | `5E CD 08` | encoded | `08:CD5E` | `07:B46D` | Terrain. |
| `07:B4CD` | `C6 BD` | `07` | `07:BDC6` | `07:B4CC` | Falling part. |
| `07:B599` | `C6 BD` | `07` | `07:BDC6` | `07:B598` | First alignment part. |
| `07:B59C` | `C6 BD` | `07` | `07:BDC6` | `07:B59B` | Second alignment part. |
| `07:BE3D` | `9B E3 08` | encoded | `08:E39B` | `07:BE3C` | Device-result selector. |
| `07:BE4D` | `03 E3 08` | encoded | `08:E303` | `07:BE4C` | Commit. |
| `07:B5DB` | `03 E3 08` | encoded | `08:E303` | `07:B5DA` | Repeat. |
| `07:BE8A` | `90 C6 08` | encoded | `08:C690` | `07:BE89` | Exposed program. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C62C` | `03462C` | `07:BE27` | 3 | 1 | 1 | 3 | Three part offsets. |
| `06:B1B8` | `0331B8` | `08:E3A5`, `08:E3A9`, `08:E3AC` | 1 | 6 | 2 + 2 + 2 | 6 | Operand `06:B1A0`, first byte index 24. Address and length metadata for selector 3. |
| `06:B1C0` | `0331C0` | `08:E3A5`, `08:E3A9`, `08:E3AC` | 1 | 6 | 2 + 2 + 2 | 6 | Operand `06:B1A0`, first byte index 32. Address and length metadata for selector 4. |
| `06:B1C8` | `0331C8` | `08:E3A5`, `08:E3A9`, `08:E3AC` | 1 | 6 | 2 + 2 + 2 | 6 | Operand `06:B1A0`, first byte index 40. Address and length metadata for selector 5. |
| `06:B158` | `033158` | `08:E31C`, `08:E322`, `08:E328`, `08:E32E`, `08:E334`, `08:E33A`, `08:E303`, `08:E309` | 1 | 8 | 1 + 1 + 1 + 1 + 1 + 1 + 1 + 1 | 8 | Operand `06:B150`, first byte index 8. Number of records, source, count and stride. |
| `06:C60F` | `03460F` | `08:CE5B`, `08:CE75`, `08:CE6A`, `08:CE85`, `08:CE89` | 1 | 5 | 1 + 1 + 1 + 1 + 1 | 5 | Operand `06:0005`, first byte index 50698. Terrain half of descriptor $C60A. |
| `06:C623` | `034623` | `08:CE5B`, `08:CE75`, `08:CE6A`, `08:CE85`, `08:CE89` | 1 | 5 | 1 + 1 + 1 + 1 + 1 | 5 | Operand `06:0005`, first byte index 50718. Terrain half of descriptor $C61E. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B464

The entrance phase runs before terrain and display.

```asm
; Source    M   X   Instruction       Interpretation
07:B464   8   8   LDX $03
07:B466   8   8   JSR ($B475,X)     ; Read an even phase in +$03.
07:B469   8   8   LDA $35
07:B46B   8   8   BNE $07:B471
07:B46D   8   8   JSL $08CD5E       ; On 504 this already sees the exposed descriptor.
07:B471   8   8   JML $00D859       ; Submit the corrected integer origin.
```

### 07:B489

Prepare the stage-six body.

```asm
; Source    M   X   Instruction       Interpretation
07:B489   8   8   LDA #$02
07:B48B   8   8   STA $03
07:B48D   8   8   LDA #$1E
07:B48F   8   8   STA $35
07:B491   8   8   LDA #$2F
07:B493   8   8   STA $16           ; Group $2F.
07:B495   8   8   LDA #$02
07:B497   8   8   JSL $08C690       ; Selector two.
07:B49B   8   8   STZ $18
07:B49D   8   8   STZ $2B
07:B49F   8   8   JSL $08C9B8
07:B4A3   8   8   REP #$21
07:B4A5  16   8   LDA $1E5D
07:B4A8  16   8   AND #$1F00
07:B4AB  16   8   ADC #$00D0
07:B4AE  16   8   STA $05           ; X 5584.
07:B4B0  16   8   LDA $1E60
07:B4B3  16   8   AND #$1F00
07:B4B6  16   8   STA $08           ; Y 512.
07:B4B8  16   8   LDA #$F800
07:B4BB  16   8   STA $1C
07:B4BD  16   8   LDA #$0016
07:B4C0  16   8   STA $1E
07:B4C2  16   8   LDA #$002A
07:B4C5  16   8   STA $3E           ; The first three parts keep angle zero before subtracting 42.
07:B4C7  16   8   SEP #$20
07:B4C9   8   8   JMP $BE79
```

### 07:B4CC

One part per falling dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:B4CC   8   8   JSR $BDC6         ; First request on 3, first complete batch on 5.
07:B4CF   8   8   LDA $35
07:B4D1   8   8   BEQ $07:B4D5
07:B4D3   8   8   DEC $35
07:B4D5   8   8   LDA $1D
07:B4D7   8   8   BNE $07:B4DF
07:B4D9   8   8   LDA #$10
07:B4DB   8   8   STA $03
07:B4DD   8   8   STZ $35
07:B4DF   8   8   JSL $00D957       ; The position advances independently of the rotation cursor.
07:B4E3   8   8   JMP $BD8E
```

### 07:B559

Slow the shell according to the low three clock bits.

```asm
; Source    M   X   Instruction       Interpretation
07:B559   8   8   LDA $09CC
07:B55C   8   8   AND #$07
07:B55E   8   8   BNE $07:B577
07:B560   8   8   REP #$21
07:B562  16   8   LDA $3E
07:B564  16   8   ADC #$FFFF
07:B567  16   8   CMP #$0010
07:B56A  16   8   BPL $07:B573
07:B56C  16   8   LDX #$0E
07:B56E  16   8   STX $03           ; Clock-zero entrance reaches alignment at 272.
07:B570  16   8   LDA #$0008
07:B573  16   8   STA $3E           ; Final step eight.
07:B575  16   8   SEP #$20
07:B577   8   8   JMP $BDC6         ; This transition still processes one part.
```

### 07:B57A

Alignment and final batch.

```asm
; Source    M   X   Instruction       Interpretation
07:B57A   8   8   REP #$21
07:B57C  16   8   LDA $3B           ; Angle six at the start of 370.
07:B57E  16   8   ADC #$0004
07:B581  16   8   CMP #$0010        ; No nine-bit reduction after adding four.
07:B584  16   8   SEP #$20
07:B586   8   8   BCS $07:B59E      ; Twelve and larger repeat the one-part path.
07:B588   8   8   LDA #$12
07:B58A   8   8   STA $03
07:B58C   8   8   LDA #$05
07:B58E   8   8   STA $34           ; Five floor responses.
07:B590   8   8   REP #$20
07:B592  16   8   STZ $3B           ; Zero both angle bytes before processing part zero.
07:B594  16   8   STZ $1C           ; Clear upward speed.
07:B596  16   8   SEP #$20
07:B598   8   8   JSR $BDC6         ; First request.
07:B59B   8   8   JSR $BDC6         ; Second request.
07:B59E   8   8   JMP $BDC6         ; Third request on acceptance, sole request on retry.
```

### 07:BDC6

Capture the parameters and distinguish requests from the next angle.

```asm
; Source    M   X   Instruction       Interpretation
07:BDC6   8   8   JSL $08CAC6
07:BDCA   8   8   LDA $3B
07:BDCC   8   8   STA $7F80         ; Current low angle.
07:BDCF   8   8   LDA $3C
07:BDD1   8   8   STA $7F81         ; Current high angle.
07:BDD4   8   8   STZ $7F82
07:BDD7   8   8   LDA #$18
07:BDD9   8   8   STA $7F83         ; Pivot X 24.
07:BDDC   8   8   STZ $7F84
07:BDDF   8   8   STZ $7F85
07:BDE2   8   8   LDA #$18
07:BDE4   8   8   STA $7F86         ; Pivot Y 24.
07:BDE7   8   8   STZ $7F87
07:BDEA   8   8   STZ $7F88
07:BDED   8   8   LDA #$30
07:BDEF   8   8   STA $7F89         ; Width 48.
07:BDF2   8   8   STZ $7F8A
07:BDF5   8   8   STZ $7F8B
07:BDF8   8   8   LDA #$30
07:BDFA   8   8   STA $7F8C         ; Height 48.
07:BDFD   8   8   STZ $7F8D
07:BE00   8   8   STZ $7F8E
07:BE03   8   8   LDA #$00
07:BE05   8   8   STA $7F8F
07:BE08   8   8   LDA #$10
07:BE0A   8   8   STA $7F90
07:BE0D   8   8   STZ $7F91
07:BE10   8   8   LDA #$00
07:BE12   8   8   STA $7F92
07:BE15   8   8   LDA #$10
07:BE17   8   8   STA $7F93
07:BE1A   8   8   STZ $7F94
07:BE1D   8   8   LDA #$10
07:BE1F   8   8   STA $7F96
07:BE22   8   8   STZ $7F97
07:BE25   8   8   LDX $3D
07:BE27   8   8   LDA $C62C,X       ; Part offsets zero, sixteen and thirty-two.
07:BE2A   8   8   STA $7F95
07:BE2D   8   8   LDA #$07
07:BE2F   8   8   LDX #$01
07:BE31   8   8   LDY #$00
07:BE33   8   8   JSL $7E2680       ; Observe the eight parameter fields immediately before this call.
07:BE37   8   8   LDA $3D
07:BE39   8   8   CLC
07:BE3A   8   8   ADC #$03
07:BE3C   8   8   JSL $08E39B       ; Record selector 3, 4 or 5 without reading device output.
07:BE40   8   8   INC $3D
07:BE42   8   8   LDA $3D
07:BE44   8   8   CMP #$03
07:BE46   8   8   BNE $07:BE6E      ; Only part two completes a batch.
07:BE48   8   8   STZ $3D
07:BE4A   8   8   LDX #$08
07:BE4C   8   8   JSL $08E303       ; Publish the six requests with the old angle still live.
07:BE50   8   8   REP #$20
07:BE52  16   8   LDA $3B
07:BE54  16   8   STA $0000
07:BE57  16   8   SEC
07:BE58  16   8   SBC $3E           ; Subtract the rate as a word.
07:BE5A  16   8   AND #$01FF
07:BE5D  16   8   STA $3B           ; The result 504 remains in memory until emergence. The alignment batch already used zero.
07:BE5F  16   8   SEP #$20
07:BE61   8   8   LDA $3C
07:BE63   8   8   CMP $0001
07:BE66   8   8   BEQ $07:BE6E
07:BE68   8   8   LDA #$71
07:BE6A   8   8   JSL $00851E
07:BE6E   8   8   RTS
```

### 08:E39B

Independent metadata check, stopping before the move.

```asm
; Source    M   X   Instruction       Interpretation
08:E39B   8   8   PHB
08:E39C   8   8   REP #$30
08:E39E  16  16   AND #$00FF
08:E3A1  16  16   ASL A
08:E3A2  16  16   ASL A
08:E3A3  16  16   ASL A
08:E3A4  16  16   TAX
08:E3A5  16  16   LDA $B1A0,X       ; Source address only.
08:E3A8  16  16   PHA
08:E3A9  16  16   LDY $B1A2,X       ; The three destinations differ by 512.
08:E3AC  16  16   LDA $B1A4,X       ; Final byte index 511. The last two bytes of each eight-byte row are outside these loads.
08:E3AF  16  16   PLX
```

### 08:E303

Six address records per complete rotation or moving bounce.

```asm
; Source    M   X   Instruction       Interpretation
08:E303   8   8   LDA $B156,X       ; A stride word at the end of the template.
08:E306   8   8   STA $0006
08:E309   8   8   LDA $B157,X
08:E30C   8   8   STA $0007
08:E30F   8   8   LDY $00A4
08:E312   8   8   LDA #$00
08:E314   8   8   STA $0000
08:E317   8   8   LDA #$70
08:E319   8   8   STA $0001
08:E31C   8   8   LDA $B150,X       ; Six iterations.
08:E31F   8   8   STA $0002
08:E322   8   8   LDA $B151,X
08:E325   8   8   STA $0010
08:E328   8   8   LDA $B152,X
08:E32B   8   8   STA $0011
08:E32E   8   8   LDA $B153,X
08:E331   8   8   STA $0012
08:E334   8   8   LDA $B154,X
08:E337   8   8   STA $0004
08:E33A   8   8   LDA $B155,X
08:E33D   8   8   STA $0005
08:E340   8   8   REP #$20
08:E342  16   8   LDA $0004
08:E345  16   8   LSR A
08:E346  16   8   LSR A
08:E347  16   8   LSR A
08:E348  16   8   LSR A
08:E349  16   8   LSR A
08:E34A  16   8   STA $0008
08:E34D  16   8   SEP #$20
08:E34F   8   8   LDA #$80
08:E351   8   8   STA $0500,Y       ; One eight-byte request.
08:E354   8   8   LDA $0010
08:E357   8   8   STA $0505,Y       ; First source offset $C040.
08:E35A   8   8   LDA $0011
08:E35D   8   8   STA $0506,Y
08:E360   8   8   LDA $0012
08:E363   8   8   STA $0507,Y
08:E366   8   8   LDA $1F38
08:E369   8   8   CLC
08:E36A   8   8   ADC $0008
08:E36D   8   8   STA $1F38         ; Six units per request.
08:E370   8   8   REP #$20
08:E372  16   8   LDA $0000
08:E375  16   8   STA $0501,Y       ; First destination $7000.
08:E378  16   8   LDA $0004
08:E37B  16   8   STA $0503,Y       ; 192 bytes per request.
08:E37E  16   8   CLC
08:E37F  16   8   LDA $0010
08:E382  16   8   ADC $0006         ; The next source is 256 bytes later.
08:E385  16   8   STA $0010
08:E388  16   8   SEP #$20
08:E38A   8   8   INC $0001
08:E38D   8   8   TYA
08:E38E   8   8   CLC
08:E38F   8   8   ADC #$08
08:E391   8   8   TAY
08:E392   8   8   DEC $0002
08:E395   8   8   BNE $08:E34F
08:E397   8   8   STY $00A4         ; The cursor reaches 48 before the angle subtraction.
08:E39A   8   8   RTL
```

### 07:B5AE

Read the last contact and pause on the fifth.

```asm
; Source    M   X   Instruction       Interpretation
07:B5AE   8   8   LDA $2B
07:B5B0   8   8   BIT #$04
07:B5B2   8   8   BEQ $07:B5D4      ; The floor response follows the sweep by one visit.
07:B5B4   8   8   LDA #$73
07:B5B6   8   8   JSL $00851E
07:B5BA   8   8   DEC $34           ; Five decrements at 386, 414, 438, 458 and 474.
07:B5BC   8   8   BNE $07:B5C5
07:B5BE   8   8   LDA #$0A
07:B5C0   8   8   STA $03           ; Do not move or publish another repeat on 474.
07:B5C2   8   8   STZ $2F
07:B5C4   8   8   RTS
```

### 07:B5C5

Moving portion of the rebound.

```asm
; Source    M   X   Instruction       Interpretation
07:B5C5   8   8   REP #$21
07:B5C7  16   8   LDA $1C
07:B5C9  16   8   EOR #$FFFF
07:B5CC  16   8   INC A
07:B5CD  16   8   ADC #$FFFD        ; Negated incoming upward speed minus three.
07:B5D0  16   8   STA $1C
07:B5D2  16   8   SEP #$20
07:B5D4   8   8   JSL $00D919       ; Integrate once.
07:B5D8   8   8   LDX #$08
07:B5DA   8   8   JSL $08E303       ; Reference the same six source offsets. No call to $07:BDC6.
07:B5DE   8   8   RTS
```

### 07:B54D

Pause expiry.

```asm
; Source    M   X   Instruction       Interpretation
07:B54D   8   8   DEC $33           ; The timer reaches zero on 504.
07:B54F   8   8   BNE $07:B558
07:B551   8   8   LDA #$04
07:B553   8   8   STA $03
07:B555   8   8   JMP $BE83         ; Use the exposed body.
```

### 07:BE83

Restore the exposed group and terrain box.

```asm
; Source    M   X   Instruction       Interpretation
07:BE83   8   8   LDA #$2E
07:BE85   8   8   STA $16           ; Switch group $2F to $2E.
07:BE87   8   8   LDA #$08
07:BE89   8   8   JSL $08C690       ; Script eight.
07:BE8D   8   8   LDA $36
07:BE8F   8   8   STA $18
07:BE91   8   8   REP #$20
07:BE93  16   8   LDA #$C61E
07:BE96  16   8   STA $20           ; Descriptor $C61E changes the lower extent.
07:BE98  16   8   SEP #$20
07:BE9A   8   8   RTS
```

### 08:CE59

Read the horizontal extent on a one-pixel displacement control.

```asm
; Source    M   X   Instruction       Interpretation
08:CE59   8  16   LDY $20,X
08:CE5B   8  16   LDA $0005,Y       ; The horizontal offset is zero on both descriptors.
08:CE5E   8  16   BIT $11,X
08:CE60   8  16   BVC $08:CE65
08:CE62   8  16   EOR #$FF
08:CE64   8  16   INC A
08:CE65   8  16   BIT $00
08:CE67   8  16   BPL $08:CE6F
08:CE69   8  16   SEC
08:CE6A   8  16   SBC $0007,Y       ; Leading radius 18.
08:CE6D   8  16   BRA $08:CE73
```

### 08:CE73

Read the remaining terrain shape bytes.

```asm
; Source    M   X   Instruction       Interpretation
08:CE73   8  16   STA $29,X
08:CE75   8  16   LDA $0006,Y       ; Y offset zero.
08:CE78   8  16   STA $2A,X
08:CE7A   8  16   JSR $CEB5
08:CE7D   8  16   BNE $08:CEA5
08:CE7F   8  16   LDY $20,X
08:CE81   8  16   LDA $0006,Y
08:CE84   8  16   SEC
08:CE85   8  16   SBC $0008,Y       ; Half-height 17 or 22.
08:CE88   8  16   CLC
08:CE89   8  16   ADC $0009,Y       ; Side inset five.
```

### 08:CDF6

Compute the lower sample after the descriptor has changed.

```asm
; Source    M   X   Instruction       Interpretation
08:CDF6   8  16   TYA
08:CDF7   8  16   ORA #$80
08:CDF9   8  16   STA $08
08:CDFB   8  16   LDY $20,X
08:CDFD   8  16   LDA $0006,Y       ; Vertical offset.
08:CE00   8  16   CLC
08:CE01   8  16   ADC $0008,Y       ; Add the lower extent.
08:CE04   8  16   STA $2A,X
08:CE06   8  16   LDA $0005,Y
08:CE09   8  16   BIT $11,X
08:CE0B   8  16   BVC $08:CE10
08:CE0D   8  16   EOR #$FF
08:CE0F   8  16   INC A
08:CE10   8  16   STA $29,X
08:CE12   8  16   JSR $D14E         ; Test the resulting point on the stage-six floor.
```

### 08:D256

Correct only the integer Y.

```asm
; Source    M   X   Instruction       Interpretation
08:D256  16  16   LDA $08
08:D258  16  16   AND #$007F
08:D25B  16  16   CLC
08:D25C  16  16   ADC $08,X
08:D25E  16  16   SEC
08:D25F  16  16   SBC $00
08:D261  16  16   STA $08,X         ; Y 686 for $C60A or 681 for $C61E, retaining 76/256 in the control.
08:D263  16  16   SEP #$20
08:D265   8  16   STZ $2F,X         ; Clear the flight flag on contact.
08:D267   8  16   LDA #$01
08:D269   8  16   RTS
```

## Sources

- `docs/parity/native-snail-shell/README.md`
- `docs/parity/native-code/x2/x2-shared-07b455.md`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`
- `docs/parity/native-code/x2/x2-shared-07be83.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailAnimation.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `tools/parity/test_x2_snail_alignment.py`

## Open questions

- Stage-six marker 125, actor wrapper, fixed camera at (5376,512) and the room wait cleared at visit one. The first completed requests at 5 have angle zero and the next accumulator is 470. With clock residue zero, the last ordinary queue is 369, angle 14. On 370 alignment resets six to zero before preparing each of the three parts.
- The CPU probe records the three-byte parameter writes before the relocated command and substitutes the result-copy callback. Independent entries at $08:E39B stop after the source, destination and size reads. No device results or queued payloads are inspected. The pivot inputs (24,24) and 48 by 48 dimensions do not establish final screen coordinates or rotation precision.
- The visit-370 control repeats the floor sequence on both display facings. The fifth response at 474 skips the motion queue. The body retains Y 686 plus 76/256 until the exposed descriptor changes the bottom extent from 17 to 22 on 504, yielding Y 681 with the same fraction.
- Forced nonzero part cursors demonstrate a different order of writes around the commit, with one or two later submissions at 504. The eight measured entrance clock residues all select part zero at the start of the last batch.
