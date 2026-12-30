# X2 — B59. Beetron deck, weapon priorities, player hurt and recoil

Entry $07:D6B6 at file $03D6B6. Stage 04, D=$0D18, DBR=$06, M8/X8. The active visit resolves the deck before movement, carries a rider after movement, checks weapon slots and finally tests the player with the surviving descriptor. The horn can reflect a shot without extending the player damage box. A normal shot onto the upper rear target can change the player test on the same visit. The two stage markers and all three B57 approaches use parameter zero.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Beetron | +$2C | 1 | Temporary deck marker $80 plus rider bit zero. | `07:D606`, `08:CCE7`, `07:D222`, `07:D618` |
| Beetron | +$3E | 1 | Mask $02 enables the horn. Mask $04 changes the body. | `07:D6BA`, `07:D6F0`, `07:D45C` |
| Beetron | +$20 | 2 | Current shape offset in bank $06. | `07:D600`, `07:D6C0`, `07:D6D1`, `07:D6FA` |
| Player | +$2C | 1 | Resolved left, right, top or underside bit. Actor carry is a separate flag. | `08:CCD7`, `08:CD29` |
| Beetron | +$28 | 1 | Initially row two. Horn scans temporarily select row zero and end on row three. | `07:D6BC`, `07:D6CD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:D1CD` | `FA D5` | `07` | `07:D5FA` | `07:D1CC` | Temporary support. |
| `07:D1D5` | `11 D6` | `07` | `07:D611` | `07:D1D4` | Rider transport. |
| `07:D1D8` | `B6 D6` | `07` | `07:D6B6` | `07:D1D7` | Scan weapons. |
| `07:D1E3` | `52 D7 08` | encoded | `08:D752` | `07:D1E2` | Test the player. |
| `07:D609` | `7F CC 08` | encoded | `08:CC7F` | `07:D608` | Resolve the deck. |
| `07:D61B` | `2E CD 08` | encoded | `08:CD2E` | `07:D61A` | Carry by integer displacement. |
| `07:D6C8` | `9A D7 08` | encoded | `08:D79A` | `07:D6C7` | Horn. |
| `07:D6D9` | `9A D7 08` | encoded | `08:D79A` | `07:D6D8` | Upper rear. |
| `07:D6E4` | `9A D7 08` | encoded | `08:D79A` | `07:D6E3` | Body. |
| `07:D42B` | `3A D9 00` | encoded | `00:D93A` | `07:D42A` | Rebound motion. |
| `07:D43B` | `90 C6 08` | encoded | `08:C690` | `07:D43A` | Recovery program. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C928` | `034928` | `08:D8D7`, `08:D8A5`, `08:D8B0` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51496. Base body. Signed X and Y followed by radii. |
| `06:C932` | `034932` | `08:D8D7`, `08:D8A5`, `08:D8B0` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51506. Deck. Signed X and Y followed by radii. |
| `06:C93C` | `03493C` | `08:D8D7`, `08:D8A5`, `08:D8B0` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51516. Changed body. Signed X and Y followed by radii. |
| `06:C946` | `034946` | `08:D8D7`, `08:D8A5`, `08:D8B0` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51526. Upper rear. Signed X and Y followed by radii. |
| `06:C950` | `034950` | `08:D8D7`, `08:D8A5`, `08:D8B0` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51536. Horn. Signed X and Y followed by radii. |
| `06:F3A4` | `0373A4` | `08:DAB9` | 1 | 2 | 2 | 2 | Directory words for row zero. |
| `06:F3A8` | `0373A8` | `08:DAB9` | 2 | 2 | 2 | 4 | Operand `06:F3A4`, first byte index 4. Directory words for rows two and three. |
| `06:F4A2` | `0374A2` | `08:DAD4` | 1 | 1 | 1 | 1 | Operand `06:F3A4`, first byte index 254. Row two normal response. |
| `06:F456` | `037456` | `08:DAD4` | 2 | 1 | 1 | 2 | Operand `06:F3A4`, first byte index 178. Normal and intermediate responses. |
| `06:F459` | `037459` | `08:DAD4` | 1 | 1 | 1 | 1 | Operand `06:F3A4`, first byte index 181. Full-charge response. |
| `06:F4C8` | `0374C8` | `08:DAD4` | 2 | 1 | 1 | 2 | Operand `06:F3A4`, first byte index 292. Normal and intermediate responses. |
| `06:F4CB` | `0374CB` | `08:DAD4` | 1 | 1 | 1 | 1 | Operand `06:F3A4`, first byte index 295. Full-charge response. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:D1C8

Order matters when a weapon and the player both overlap.

```asm
; Source    M   X   Instruction       Interpretation
07:D1C8   8   8   LDA $35
07:D1CA   8   8   TSB $11
07:D1CC   8   8   JSR $D5FA         ; Resolve the temporary platform before dispatching the current action.
07:D1CF   8   8   LDX $02
07:D1D1   8   8   JSR ($D216,X)
07:D1D4   8   8   JSR $D611         ; Only a rider takes the displacement.
07:D1D7   8   8   JSR $D6B6         ; Process the current weapon set after movement.
07:D1DA   8   8   BEQ $07:D1E2      ; A zero result continues directly to the player test.
07:D1DC   8   8   BMI $07:D1EE      ; A negative result instead selects timed departure. See B60.
07:D1DE   8   8   LDA #$0E
07:D1E0   8   8   TRB $11
07:D1E2   8   8   JSL $08D752       ; Use the descriptor left by the final eligible weapon probe.
07:D1E6   8   8   JSL $08C673
07:D1EA   8   8   JML $00D859
```

### 07:D5FA

Prepare the deck, leaving only the high marker in +$2C.

```asm
; Source    M   X   Instruction       Interpretation
07:D5FA   8   8   PHP
07:D5FB   8   8   REP #$20
07:D5FD  16   8   LDA #$C932        ; $06:C932, reflected center (+20,-11) with radii 15 and 7.
07:D600  16   8   STA $20
07:D602  16   8   SEP #$20
07:D604   8   8   LDA #$80
07:D606   8   8   STA $2C           ; Store $80 before resolving contact.
07:D608   8   8   JSL $08CC7F       ; Player shape is $A153 or $B045 in the boundary controls.
07:D60C   8   8   JSR $D6E8         ; Return the body to $C928 or $C93C.
07:D60F   8   8   PLP
```

### 08:CCAC

Overlapping deck with at least seven pixels of vertical overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:CCAC  16  16   LDA $0006
08:CCAF  16  16   CMP #$0008        ; The overlap service added one. Values below eight enter the vertical branch.
08:CCB2  16  16   BCC $08:CCDC
08:CCB4  16  16   LDX #$0002
08:CCB7  16  16   LDA $0004
08:CCBA  16  16   CMP #$0008
08:CCBD  16  16   BCC $08:CCC2
08:CCBF  16  16   LDA #$0007        ; Limit displacement to six after DEC.
08:CCC2  16  16   DEC A
08:CCC3  16  16   LDY $0000
08:CCC6  16  16   BPL $08:CCCF      ; At equal horizontal centers use the leftward correction.
08:CCC8  16  16   LDX #$0001
08:CCCB  16  16   EOR #$FFFF
08:CCCE  16  16   INC A
08:CCCF  16  16   CLC
08:CCD0  16  16   ADC $09DD
08:CCD3  16  16   STA $09DD         ; Only change integer player X.
08:CCD6  16  16   TXA
08:CCD7  16  16   TSB $0A04         ; Set the player side flag. Leave the actor carry bit clear.
08:CCDA  16  16   BRA $08:CD2C
```

### 08:CCDC

The top branch alone informs the actor that a rider is present.

```asm
; Source    M   X   Instruction       Interpretation
08:CCDC  16  16   LDX #$0008
08:CCDF  16  16   LDY $0002
08:CCE2  16  16   BPL $08:CCFE      ; A player below the deck takes $CCFE instead.
08:CCE4  16  16   LDA #$0001
08:CCE7  16  16   TSB $2C           ; Set actor bit zero even when the top correction is zero.
08:CCE9  16  16   LDX #$0004        ; Contact bit four for the player.
08:CCEC  16  16   LDA $0006
08:CCEF  16  16   CMP #$0004
08:CCF2  16  16   BCC $08:CCF7
08:CCF4  16  16   LDA #$0003
08:CCF7  16  16   DEC A             ; Zero at Y -31, one at -30, two at -29 through -25.
08:CCF8  16  16   EOR #$FFFF
08:CCFB  16  16   INC A
08:CCFC  16  16   BRA $08:CD21
```

### 08:CCFE

Resolve the underside or finish the top correction.

```asm
; Source    M   X   Instruction       Interpretation
08:CCFE  16  16   SEP #$20
08:CD00   8  16   LDA $2C
08:CD02   8  16   BMI $08:CD14      ; The negative marker at +$2C skips the local crush path.
08:CD04   8  16   LDA $0A03
08:CD07   8  16   BIT #$04
08:CD09   8  16   BEQ $08:CD14
08:CD0B   8  16   LDA #$7F
08:CD0D   8  16   STA $09FE
08:CD10   8  16   JSL $08DBE4
08:CD14   8  16   REP #$20
08:CD16  16  16   LDA $0006
08:CD19  16  16   CMP #$0004
08:CD1C  16  16   BCC $08:CD21
08:CD1E  16  16   LDA #$0003        ; Limit downward correction to three pixels.
08:CD21  16  16   CLC
08:CD22  16  16   ADC $09E0
08:CD25  16  16   STA $09E0         ; Leave the fractional Y byte untouched.
08:CD28  16  16   TXA
08:CD29  16  16   TSB $0A04         ; Bit eight below, four above.
08:CD2C  16  16   PLP
```

### 07:D21E

Select lift from tracking.

```asm
; Source    M   X   Instruction       Interpretation
07:D21E   8   8   SEP #$20
07:D220   8   8   LDA $2C
07:D222   8   8   AND #$7F          ; Ignore the high marker and test only rider flags.
07:D224   8   8   BEQ $07:D233      ; Side and underside continue to target selection.
07:D226   8   8   STZ $1C           ; Cancel incoming vertical speed on the top contact.
07:D228   8   8   STZ $1D
07:D22A   8   8   LDA #$FF
07:D22C   8   8   STA $3A
07:D22E   8   8   LDA #$02
07:D230   8   8   STA $02           ; Enter lift without moving.
07:D232   8   8   RTS
```

### 07:D288

While carrying, compare the direction selector and recheck support.

```asm
; Source    M   X   Instruction       Interpretation
07:D288   8   8   LDA $3A
07:D28A   8   8   STA $3B
07:D28C   8   8   LDX $03
07:D28E   8   8   JSR ($D2C3,X)     ; The first substate climbs. The second adjusts around the stored height.
07:D291   8   8   LDA #$01
07:D293   8   8   STA $2F
07:D295   8   8   JSL $08CD5E       ; Resolve terrain before carrying the player.
07:D299   8   8   LDA $2B
07:D29B   8   8   BIT #$0C
07:D29D   8   8   BEQ $07:D2A3
07:D29F   8   8   STZ $1C
07:D2A1   8   8   STZ $1D
07:D2A3   8   8   LDA $3A
07:D2A5   8   8   CMP $3B
07:D2A7   8   8   BEQ $07:D2B3
07:D2A9   8   8   REP #$10
07:D2AB   8  16   CLC
07:D2AC   8  16   ADC #$0C
07:D2AE   8  16   LDX $38
07:D2B0   8  16   STA $000B,X       ; Switch the jet on direction change.
07:D2B3   8  16   SEP #$10
07:D2B5   8   8   LDA $2C
07:D2B7   8   8   AND #$7F
07:D2B9   8   8   BEQ $07:D2BE      ; The first visit without a rider clears the action after integration.
07:D2BB   8   8   JMP $D5E0
```

### 07:D2BE

Return to alignment on dismount.

```asm
; Source    M   X   Instruction       Interpretation
07:D2BE   8   8   STZ $02           ; Clear action and substate.
07:D2C0   8   8   STZ $03
07:D2C2   8   8   RTS
```

### 07:D2C7

Test the original Y minus 320 before integrating.

```asm
; Source    M   X   Instruction       Interpretation
07:D2C7   8   8   LDA #$01
07:D2C9   8   8   STA $3A
07:D2CB   8   8   REP #$20
07:D2CD  16   8   LDA $08
07:D2CF  16   8   CMP $3C           ; Target Y 2336 at the entrance.
07:D2D1  16   8   SEP #$20
07:D2D3   8   8   BCS $07:D2DA      ; Equality still climbs.
07:D2D5   8   8   LDA #$02
07:D2D7   8   8   STA $03           ; At 2335 + 240/256 preserve upward speed 88 for one visit.
07:D2D9   8   8   RTS
```

### 07:D2F0

Select the opposite acceleration above the target.

```asm
; Source    M   X   Instruction       Interpretation
07:D2F0   8   8   SEP #$20
07:D2F2   8   8   STZ $3A
07:D2F4   8   8   REP #$20
07:D2F6  16   8   LDA $08
07:D2F8  16   8   CMP $3C
07:D2FA  16   8   SEP #$20
07:D2FC   8   8   BCC $07:D300      ; Smaller unsigned world Y keeps the selector at zero.
07:D2FE   8   8   INC $3A
07:D300   8   8   LDA $3A
07:D302   8   8   BNE $07:D30A
07:D304   8   8   JSL $00D93A       ; The next upward speed in the crossing control is 80.
07:D308   8   8   BRA $07:D30E
```

### 07:D611

Apply the integer displacement after the action.

```asm
; Source    M   X   Instruction       Interpretation
07:D611   8   8   PHP
07:D612   8   8   SEP #$20
07:D614   8   8   LDA $2C
07:D616   8   8   AND #$7F
07:D618   8   8   BEQ $07:D629      ; A side contact cannot enter the carry helper.
07:D61A   8   8   JSL $08CD2E       ; Move the rider by the corrected displacement.
07:D61E   8   8   LDA $0A03
07:D621   8   8   BIT #$08
07:D623   8   8   BEQ $07:D629
07:D625   8   8   JSL $08DBE4       ; Only a rider reaches this additional branch when player bit eight is set.
07:D629   8   8   PLP
```

### 07:D6B6

Run the weapon scans in priority order.

```asm
; Source    M   X   Instruction       Interpretation
07:D6B6   8   8   LDA $3E
07:D6B8   8   8   BIT #$02
07:D6BA   8   8   BEQ $07:D6CF      ; Without bit two, retain the prior row and begin at $C946.
07:D6BC   8   8   STZ $28           ; Temporary row zero. A buster can bounce.
07:D6BE   8   8   REP #$20
07:D6C0  16   8   LDA #$C950        ; Horn center (+54,0), radii 5 and 11.
07:D6C3  16   8   STA $20
07:D6C5  16   8   SEP #$20
07:D6C7   8   8   JSL $08D79A
07:D6CB   8   8   LDA #$03
07:D6CD   8   8   STA $28           ; Set row three even on an empty weapon scan.
07:D6CF   8   8   REP #$20
07:D6D1  16   8   LDA #$C946        ; Upper rear center (-12,-20), radii 13 and 9.
07:D6D4  16   8   STA $20
07:D6D6  16   8   SEP #$20
07:D6D8   8   8   JSL $08D79A
07:D6DC   8   8   BNE $07:D6E7      ; On a damaging nonfatal upper hit the same player pass still uses $C946.
07:D6DE   8   8   SEP #$20
07:D6E0   8   8   JSR $D6E8         ; Otherwise select the active body and probe again.
07:D6E3   8   8   JSL $08D79A
07:D6E7   8   8   RTS
```

### 07:D6E8

Select the ordinary body.

```asm
; Source    M   X   Instruction       Interpretation
07:D6E8   8   8   PHP
07:D6E9   8   8   REP #$20
07:D6EB  16   8   LDA $3E
07:D6ED  16   8   BIT #$0004
07:D6F0  16   8   BNE $07:D6F7      ; Use the post-edit descriptor if bit four is set.
07:D6F2  16   8   LDA #$C928        ; Center (+13,0), radii 39 and 11.
07:D6F5  16   8   BRA $07:D6FA
```

### 07:D6F7

Install the selected shape.

```asm
; Source    M   X   Instruction       Interpretation
07:D6F7  16   8   LDA #$C93C        ; Center (0,-2), radii 30 and 15 for contact after editing.
07:D6FA  16   8   STA $20           ; The next $08:D865 comparison reads this offset.
07:D6FC  16   8   PLP
```

### 08:D8A5

Accumulate descriptor radii with word indexes and byte loads.

```asm
; Source    M   X   Instruction       Interpretation
08:D8A5   8  16   LDA $0002,X       ; X holds one of the five actor descriptor offsets.
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; Y holds the player or shot descriptor.
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X       ; Vertical radius at offset three.
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
```

### 08:D8D7

Mirror only the signed X offset here.

```asm
; Source    M   X   Instruction       Interpretation
08:D8D7  16  16   LDA $0000,X       ; Read two bytes then mask to one. The high byte is also the signed Y field.
08:D8DA  16  16   AND #$00FF
08:D8DD  16  16   BIT #$0080
08:D8E0  16  16   BEQ $08:D8E5
08:D8E2  16  16   ORA #$FF00
08:D8E5  16  16   BIT $08
08:D8E7  16  16   BVC $08:D8ED      ; Beetron faces right, so the horn displacement -54 becomes +54.
08:D8E9  16  16   EOR #$FFFF
08:D8EC  16  16   INC A
```

### 08:D925

Read Y only after horizontal overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:D925  16  16   LDA $0001,X       ; Offset one, with the adjacent radius discarded.
08:D928  16  16   AND #$00FF
08:D92B  16  16   BIT #$0080
08:D92E  16  16   BEQ $08:D933
08:D930  16  16   ORA #$FF00        ; Sign-extend a negative displacement.
08:D933  16  16   CLC
```

### 08:DAB9

Separate the response table from ordinary subtraction.

```asm
; Source    M   X   Instruction       Interpretation
08:DAB9  16  16   LDA $F3A4,Y       ; Word at twice the row index.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000
08:DAC0  16  16   TAY               ; Row origin plus weapon selector becomes Y16.
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Read a byte. The normal buster reaches $B2, $FE or $124 relative to $F3A4.
08:DAD7   8  16   BPL $08:DAE7
08:DAD9   8  16   STX $0000
08:DADC   8  16   AND #$7F
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; The horn entry $80 selects response index zero.
08:DAE2   8  16   LDX $0000
08:DAE5   8  16   BRA $08:DB38
```

### 08:D752

Gate player hurt after the weapon result.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; The first activation pass can lack visibility until the presentation tail.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777      ; An already pending player request skips the ordinary comparison.
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777
08:D76B   8  16   LDX #$09D8
08:D76E   8  16   JSL $08D865       ; $C950 is no longer selected here.
08:D772   8  16   BCC $08:D795
08:D774   8  16   JMP $D963         ; Pass the inclusive overlap to the player response.
```

### 08:D963

Ordinary unmounted player contact.

```asm
; Source    M   X   Instruction       Interpretation
08:D963   8  16   LDA $26           ; The Beetron damage byte is four.
08:D965   8  16   BEQ $08:D95E
08:D967   8  16   BMI $08:D95E
08:D969   8  16   INC $0A08
08:D96C   8  16   INC $0A62         ; Prevent another immediate player hit.
08:D96F   8  16   LDA #$8E
08:D971   8  16   STA $0A7B         ; Write the $8E request.
08:D974   8  16   LDA #$80
08:D976   8  16   TRB $0A7D
08:D979   8  16   LDA $26
08:D97B   8  16   STA $0000
08:D97E   8  16   STZ $0001
08:D981   8  16   LDA $1FD0
08:D984   8  16   BIT #$04
08:D986   8  16   BEQ $08:D9CF      ; Without armor bit $04 take all four points.
08:D988   8  16   REP #$20
08:D98A  16  16   TDC
08:D98B  16  16   CMP #$1318
08:D98E  16  16   BCC $08:D9CA      ; At D=$0D18 reduce the request through the ordinary actor path.
```

### 07:D426

Test the sign before each rebound update.

```asm
; Source    M   X   Instruction       Interpretation
07:D426   8   8   LDA $1B
07:D428   8   8   BPL $07:D42F      ; At relative 90 speed is already zero.
07:D42A   8   8   JSL $00D93A       ; Visits 57 through 89 accelerate by 24 and integrate.
07:D42E   8   8   RTS
```

### 07:D42F

First recoil gate.

```asm
; Source    M   X   Instruction       Interpretation
07:D42F   8   8   LDA $0F
07:D431   8   8   BMI $07:D434      ; First two stationary checks fail. Visit 92 passes.
07:D433   8   8   RTS
```

### 07:D434

Reverse the partner programs, keeping the horn enabled.

```asm
; Source    M   X   Instruction       Interpretation
07:D434   8   8   LDA #$01
07:D436   8   8   TRB $3E           ; Clear bit one. The remaining mask is $02.
07:D438   8   8   LDA #$04
07:D43A   8   8   JSL $08C690       ; Request body program four.
07:D43E   8   8   REP #$10
07:D440   8  16   LDX $38
07:D442   8  16   LDA #$10
07:D444   8  16   STA $000B,X       ; Jet selector $10.
07:D447   8  16   LDX $36
07:D449   8  16   LDA #$0B
07:D44B   8  16   STA $000B,X       ; Drill selector $0B.
07:D44E   8  16   SEP #$10
07:D450   8   8   LDA #$08
07:D452   8   8   STA $03
07:D454   8   8   RTS
```

### 07:D455

Second recoil gate.

```asm
; Source    M   X   Instruction       Interpretation
07:D455   8   8   LDA $0F
07:D457   8   8   BMI $07:D45A      ; First passes on relative 114.
07:D459   8   8   RTS
```

### 07:D45A

Finish recovery.

```asm
; Source    M   X   Instruction       Interpretation
07:D45A   8   8   LDA #$02
07:D45C   8   8   TRB $3E           ; Clear the remaining mask $02.
07:D45E   8   8   LDA #$00
07:D460   8   8   JSL $08C690       ; Request body program zero.
07:D464   8   8   STZ $1F
07:D466   8   8   LDA #$08
07:D468   8   8   STA $1E
07:D46A   8   8   REP #$20
07:D46C  16   8   STZ $1A           ; Clear both velocity words.
07:D46E  16   8   STZ $1C
07:D470  16   8   SEP #$20
07:D472   8   8   LDA #$FF
07:D474   8   8   STA $3A
07:D476   8   8   STZ $02           ; Return to alignment. The next scan can select a fresh windup.
07:D478   8   8   STZ $03
07:D47A   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-beetron.md`
- `tools/parity/native_notes/x2-shared-07d47b.json`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-service-08ba64.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-beetron/README.md`
- `XSharp.Enemies.X2/Enemies/Functional/Beetron.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharp.Tests/X2BeetronReviewTests.cs`
- `tools/parity/test_x2_beetron_walls.py`
- `tools/parity/test_x2_beetron_contacts.py`

## Open questions

- Coordinates are integer player centers minus Beetron origin. For $A153, deck X is inclusive from -1 to 41. Only Y -31 through -25 sets the carry bit. At (+20,0) the player moves left six and takes four damage while the body enters windup. At (+20,+5) the player moves down three and the body keeps tracking. The conditional in XSharp 999a448e Beetron.cs:104 instead enters Lift on any nonempty side. The dash descriptor $B045 preserves the top interval and shifts the lower boundary.
- The right-facing body $C928 has player contact from X -32 to 58 and Y -24 to 26 before deck correction. Player HP 16 becomes 12 with bit seven set, or 13 with armor mask $04. At (+59,0) X is safe even with the horn active. The profile in Beetron.cs selects contact damage three. Compare the unarmored case separately from the reduction.
- Weapon row zero reflects a rightward normal shot at X 45 through 63 relative to the stationary body. The same shot reaches the vulnerable front at 44. The hit on a vulnerable row sends a normal, intermediate or full shot through damage three, five or eight. These probes publish real buster slots then position them at chosen offsets. They establish collision results without requiring a player firing cadence.
- Count the first aligned visit as zero. The $3B cap control hits at 56. Rebound reaches zero speed on 89 but does not retire the attack flags there. The first animation gate passes on 92 and the second on 114. A fresh alignment occurs on 115. In XSharp 999a448e a nonnegative speed on 90 clears Rebound immediately. Camera, player coordinates and starting height are controlled here. No live rendering or input timing was measured.
