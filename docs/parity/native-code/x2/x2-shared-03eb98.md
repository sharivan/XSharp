# X2 — B91. Sole Solar stem and charge through one full height cycle

Entry $03:EB98 at file $01EB98, DBR $06, M8/X8 and D at the active effect. Small ID $10 at $03:EAC3 consumes subtype $09 for the stem and $0A for the charge. Both become mode one, selector offset $0C and a nonzero submit flag. The body keeps both addresses. A later command $1D on the active stem only selects another sequence.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Stage loader | $1F18 | 1 | Resource set selector. | `00:AD48` |
| Upper WRAM | $7F8215 | 1 | Low index for key $15. | `00:AEF4`, `00:DA38`, `03:EADA` |
| Upper WRAM | $7F8315 | 1 | Attribute byte for the same key. | `00:ADAC`, `00:DA3E`, `03:EAEA` |
| Body | +$33 | 4 | Two slot addresses. Stem first, charge second. | `07:AE5D`, `07:AEBE`, `07:AF99`, `07:B1D9`, `07:B35A`, `07:B369` |
| Effect | +$02 | 2 | Dispatch offset and independent submit flag. | `07:AEE2`, `07:AEE5`, `03:EB03`, `03:EBAA` |
| Effect | +$05 | 2 | Integer X. | `07:AEC2`, `07:B366`, `07:B36F` |
| Effect | +$08 | 2 | Integer Y. Only the first link receives the bias. | `07:AECB`, `07:B361`, `07:B374` |
| Effect | +$0B | 1 | Fresh subtype or subsequent command. | `07:AEDA`, `07:AFA5`, `07:B22D`, `03:EAC9`, `03:EB98` |
| Slot | +$0E | 1 | Display eligibility before list capacity. | `00:D87B`, `00:D882` |
| Slot | +$11 | 2 | Flags and submit-list selector. | `07:AE36`, `07:AEEC`, `07:AFAC`, `07:AFF1`, `03:EAF0`, `03:EAF5`, `00:D886` |
| Low WRAM | $00E9 | 3 | List lengths for charge, body and stem. | `00:D8B0`, `00:D8C5`, `00:D8DA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:EB14` | `98 EB` | `03` | `03:EB98` | `03:EB05` | Offset $0C on either small object. |
| `00:D88F` | `B0 D8` | `00` | `00:D8B0` | `00:D88C` | Charge list. |
| `00:D891` | `C5 D8` | `00` | `00:D8C5` | `00:D88C` | Body list. |
| `00:D893` | `DA D8` | `00` | `00:D8DA` | `00:D88C` | Stem list. |
| `07:AE31` | `22 DA 00` | encoded | `00:DA22` | `07:AE30` | Initialize the actor. |
| `07:AEB4` | `97 DA 00` | encoded | `00:DA97` | `07:AEB3` | Request the stem. |
| `07:AF91` | `97 DA 00` | encoded | `00:DA97` | `07:AF90` | Request the charge. |
| `07:AF4C` | `57 B3` | `07` | `07:B357` | `07:AF4B` | Propagate the rise. |
| `07:B20C` | `57 B3` | `07` | `07:B357` | `07:B20B` | Propagate the descent. |
| `03:EB00` | `90 C6 08` | encoded | `08:C690` | `03:EAFF` | First selection. |
| `03:EB9F` | `90 C6 08` | encoded | `08:C690` | `03:EB9E` | Replacement selection. |
| `03:EBB0` | `59 D8 00` | encoded | `00:D859` | `03:EBAF` | Independent display check. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `2A:B2D8` | `1532D8` | `00:AD59` | 1 | 2 | 2 | 2 | Operand `2A:B2D4`, first byte index 4. Stage 02 directory. |
| `2A:B30C` | `15330C` | `00:AD60` | 2 | 2 | 2 | 4 | Operand `2A:B2D4`, first byte index 56. Sets zero and one. |
| `2A:B316` | `153316` | `00:AD60` | 1 | 2 | 2 | 2 | Operand `2A:B2D4`, first byte index 66. Set five. |
| `2A:B653` | `153653` | `00:AD66`, `00:AD79`, `00:AD7E`, `00:AD8A`, `00:AD86`, `00:AD8F` | 4 | 6 | 1 + 1 + 1 + 1 + 1 + 1 | 24 | Operand `2A:B2D4`, first byte index 895. Stage key descriptors through the final complete record. |
| `2A:B66B` | `15366B` | `00:AD66` | 1 | 1 | 1 | 1 | Operand `2A:B2D4`, first byte index 919. Sentinel key only. |
| `2A:B66C` | `15366C` | `00:AD66`, `00:AD79`, `00:AD7E`, `00:AD8A`, `00:AD86`, `00:AD8F` | 4 | 6 | 1 + 1 + 1 + 1 + 1 + 1 | 24 | Operand `2A:B2D4`, first byte index 920. Stage key descriptors through the final complete record. |
| `2A:B684` | `153684` | `00:AD66` | 1 | 1 | 1 | 1 | Operand `2A:B2D4`, first byte index 944. Sentinel key only. |
| `2A:B6D0` | `1536D0` | `00:AD66`, `00:AD79`, `00:AD7E`, `00:AD8A`, `00:AD86`, `00:AD8F` | 3 | 6 | 1 + 1 + 1 + 1 + 1 + 1 | 18 | Operand `2A:B2D4`, first byte index 1020. Stage key descriptors through the final complete record. |
| `2A:B6E2` | `1536E2` | `00:AD66` | 1 | 1 | 1 | 1 | Operand `2A:B2D4`, first byte index 1038. Sentinel key only. |
| `06:A37F` | `03237F` | `00:DA2F`, `00:DA34` | 1 | 2 | 1 + 1 | 2 | Operand `06:A34D`, first byte index 50. Actor ID $1A gives sheet and key $15. |
| `06:E813` | `036813` | `03:EAD0`, `03:EAF7`, `03:EAFC`, `03:EAF2` | 2 | 4 | 1 + 1 + 1 + 1 | 8 | Operand `06:E7EF`, first byte index 36. Fresh subtypes nine and ten. Key, sheet, selector, list. |
| `2F:A03F` | `17A03F` | `08:C6A5`, `08:C6AD` | 1 | 3 | 2 + 1 | 3 | Operand `2F:A000`, first byte index 63. Shared sheet pointer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:AD38

Stage resource callback. Resolve stage 02 and the selected set with DBR $2A.

```asm
; Source    M   X   Instruction       Interpretation
00:AD38   8   8   REP #$30
00:AD3A  16  16   LDA #$0000
00:AD3D  16  16   TCD
00:AD3E  16  16   PEA $062A
00:AD41  16  16   PLB               ; DBR $2A for the relative offsets and descriptor reads.
00:AD42  16  16   STZ $F9
00:AD44  16  16   STZ $48
00:AD46  16  16   STZ $49
00:AD48  16  16   LDA $1F18
00:AD4B  16  16   AND #$00FF
00:AD4E  16  16   ASL A
00:AD4F  16  16   STA $00
00:AD51  16  16   LDA $1FAD
00:AD54  16  16   AND #$00FF
00:AD57  16  16   ASL A
00:AD58  16  16   TAX
00:AD59  16  16   LDA $B2D4,X       ; X = 4 selects the stage-02 directory.
00:AD5C  16  16   CLC
00:AD5D  16  16   ADC $00
00:AD5F  16  16   TAX
00:AD60  16  16   LDA $B2D4,X       ; X = $38, $3A or $42 selects set 0, 1 or 5.
00:AD63  16  16   TAX
00:AD64  16  16   SEP #$20
00:AD66   8  16   LDA $B2D4,X       ; Six bytes per key until $FF.
00:AD69   8  16   CMP #$FF
00:AD6B   8  16   BEQ $00:ADBC
```

### 00:AD6D

Publish the per-key attribute after the task has progressed.

```asm
; Source    M   X   Instruction       Interpretation
00:AD6D   8  16   STA $98
00:AD6F   8  16   JSR $B23F
00:AD72   8  16   JSR $ADC9         ; The isolated callback uses the established loader poll control.
00:AD75   8  16   LDA $F5
00:AD77   8  16   BNE $00:AD72
00:AD79   8  16   LDA $B2D5,X
00:AD7C   8  16   STA $48
00:AD7E   8  16   LDA $B2D6,X
00:AD81   8  16   STA $49
00:AD83   8  16   JSR $AE17         ; Transfer setup publishes the low index.
00:AD86   8  16   LDA $B2D8,X
00:AD89   8  16   XBA
00:AD8A   8  16   LDA $B2D7,X
00:AD8D   8  16   TAY
00:AD8E   8  16   PHX
00:AD8F   8  16   LDA $B2D9,X
00:AD92   8  16   TAX
00:AD93   8  16   LSR A
00:AD94   8  16   LSR A
00:AD95   8  16   LSR A
00:AD96   8  16   TSB $4A           ; Merge the field shifted right three places.
00:AD98   8  16   PHB
00:AD99   8  16   LDA #$06
00:AD9B   8  16   PHA
00:AD9C   8  16   PLB
00:AD9D   8  16   JSL $018000
00:ADA1   8  16   PLB
00:ADA2   8  16   LDA #$00
00:ADA4   8  16   XBA
00:ADA5   8  16   LDA $98
00:ADA7   8  16   TAX
00:ADA8   8  16   LDA $4A
00:ADAA   8  16   ORA #$20
00:ADAC   8  16   STA $7F8300,X     ; Key $15 yields $2D in sets 0 and 1 and $29 in set 5. Key $3C yields $2B in all three.
00:ADB0   8  16   PLX
00:ADB1   8  16   INX
00:ADB2   8  16   INX
00:ADB3   8  16   INX
00:ADB4   8  16   INX
00:ADB5   8  16   INX
00:ADB6   8  16   INX               ; Advance six bytes.
00:ADB7   8  16   JSR $ADC9
00:ADBA   8  16   BRA $00:AD66
```

### 00:AEE4

Publish the low index for the key.

```asm
; Source    M   X   Instruction       Interpretation
00:AEE4   8  16   REP #$20
00:AEE6  16  16   LDA $98
00:AEE8  16  16   AND #$00FF
00:AEEB  16  16   TAX
00:AEEC  16  16   LDA $48
00:AEEE  16  16   LSR A
00:AEEF  16  16   LSR A
00:AEF0  16  16   LSR A
00:AEF1  16  16   LSR A
00:AEF2  16  16   SEP #$20
00:AEF4   8  16   STA $7F8200,X     ; Key $15 yields $60 in sets 0 and 1 or zero in set 5.
```

### 00:DA22

Read the actor pair with DBR $06.

```asm
; Source    M   X   Instruction       Interpretation
00:DA22   8   8   LDA #$02
00:DA24   8   8   STA $01
00:DA26   8   8   LDA #$03
00:DA28   8   8   STA $28
00:DA2A   8   8   LDA $0A
00:DA2C   8   8   DEC A
00:DA2D   8   8   ASL A
00:DA2E   8   8   TAX
00:DA2F   8   8   LDA $A34D,X       ; Entry $1A gives sheet $15.
00:DA32   8   8   STA $16
00:DA34   8   8   LDA $A34E,X       ; Key $15 also supplies both small-object descriptors.
00:DA37   8   8   TAX
00:DA38   8   8   LDA $7F8200,X
00:DA3C   8   8   STA $18
00:DA3E   8   8   LDA $7F8300,X
00:DA42   8   8   STA $11           ; The actor gets the full attribute.
```

### 07:AE30

Initialize the body on visit zero.

```asm
; Source    M   X   Instruction       Interpretation
07:AE30   8   8   JSL $00DA22
07:AE34   8   8   LDA #$02
07:AE36   8   8   STA $12           ; Body list selector two.
07:AE38   8   8   LDA $11
07:AE3A   8   8   STA $39           ; Retain the starting flags before facing changes.
07:AE3C   8   8   LDA #$08
07:AE3E   8   8   STA $27
07:AE40   8   8   LDA #$FF
07:AE42   8   8   STA $26
07:AE44   8   8   LDA #$00
07:AE46   8   8   JSL $08C690
07:AE4A   8   8   STZ $3E
07:AE4C   8   8   STZ $3C
07:AE4E   8   8   STZ $1A
07:AE50   8   8   LDA #$AE
07:AE52   8   8   STA $1E
07:AE54   8   8   REP #$20
07:AE56  16   8   LDA #$C525
07:AE59  16   8   STA $20
07:AE5B  16   8   STZ $35           ; No charge.
07:AE5D  16   8   STZ $33           ; No stem yet.
07:AE5F  16   8   LDA $08
07:AE61  16   8   STA $37           ; Save the whole-pixel base height.
07:AE63  16   8   SEP #$20
07:AE65   8   8   RTL
```

### 07:AE77

Restore the original mask and run the current phase before submission.

```asm
; Source    M   X   Instruction       Interpretation
07:AE77   8   8   LDA $39
07:AE79   8   8   TSB $11           ; The odd charge step can clear the mask again.
07:AE7B   8   8   LDX $02
07:AE7D   8   8   JSR ($AEA3,X)
07:AE80   8   8   JSL $08D79A
07:AE84   8   8   BEQ $07:AE8C
07:AE86   8   8   BMI $07:AE94
07:AE88   8   8   LDA #$0E
07:AE8A   8   8   TRB $11
07:AE8C   8   8   JSL $08C673
07:AE90   8   8   JML $00D859       ; The stem uses its own later submission.
```

### 07:AEAF

Request a small slot before the first dormant visit.

```asm
; Source    M   X   Instruction       Interpretation
07:AEAF   8   8   SEP #$20
07:AEB1   8   8   REP #$10
07:AEB3   8  16   JSL $00DA97
07:AEB7   8  16   BEQ $07:AEBC      ; All seven single-column controls find a slot.
```

### 07:AEBC

Give the stem the parent X, a Y bias of 32 and effect subtype nine.

```asm
; Source    M   X   Instruction       Interpretation
07:AEBC   8  16   REP #$20
07:AEBE  16  16   STX $33           ; Save the returned 16-bit address.
07:AEC0  16  16   LDA $05
07:AEC2  16  16   STA $0005,X
07:AEC5  16  16   LDA $08
07:AEC7  16  16   CLC
07:AEC8  16  16   ADC #$0020        ; No fraction copied.
07:AECB  16  16   STA $0008,X
07:AECE  16  16   SEP #$20
07:AED0   8  16   INC $0000,X
07:AED3   8  16   LDA #$10
07:AED5   8  16   STA $000A,X
07:AED8   8  16   LDA #$09
07:AEDA   8  16   STA $000B,X       ; The small-object setup consumes nine later on this visit.
07:AEDD   8  16   STZ $0001,X
07:AEE0   8  16   LDA #$0C
07:AEE2   8  16   STA $0002,X       ; Dispatch via byte offset $0C.
07:AEE5   8  16   STA $0003,X       ; Enable the eventual display call.
07:AEE8   8  16   LDA $11
07:AEEA   8  16   AND #$F1          ; Clear bits one through three before the small slot reads its key.
07:AEEC   8  16   STA $0011,X
07:AEEF   8  16   LDA #$02
07:AEF1   8  16   STA $02           ; Commit the dormant phase only after reservation.
07:AEF3   8  16   STZ $03
07:AEF5   8  16   RTS
```

### 07:AF44

Apply each of the 64 rise deltas before updating the link.

```asm
; Source    M   X   Instruction       Interpretation
07:AF44   8   8   JSR $B3AE
07:AF47   8   8   JSL $00DA02
07:AF4B   8   8   JSR $B357         ; Visits 18 through 81.
07:AF4E   8   8   DEC $3B
07:AF50   8   8   BEQ $07:AF55
07:AF52   8   8   JMP $B3B7
```

### 07:AF86

Turn before reserving the charge at 142.

```asm
; Source    M   X   Instruction       Interpretation
07:AF86   8   8   LDA $1F53
07:AF89   8   8   STA $1F
07:AF8B   8   8   JSR $B398         ; This turn does not rewrite the earlier stem.
07:AF8E   8   8   REP #$10
07:AF90   8  16   JSL $00DA97
07:AF94   8  16   BEQ $07:AF99      ; The available slot is $1838 at marker 11.
```

### 07:AF99

Reserve a second small object at the body coordinates.

```asm
; Source    M   X   Instruction       Interpretation
07:AF99   8  16   STX $35           ; Second saved address.
07:AF9B   8  16   INC $0000,X
07:AF9E   8  16   LDA #$10
07:AFA0   8  16   STA $000A,X
07:AFA3   8  16   LDA #$0A
07:AFA5   8  16   STA $000B,X       ; Subtype ten selects another descriptor.
07:AFA8   8  16   LDA $11
07:AFAA   8  16   AND #$F1          ; The facing bit now comes from the turned body.
07:AFAC   8  16   STA $0011,X
07:AFAF   8  16   STZ $0001,X
07:AFB2   8  16   STZ $0003,X
07:AFB5   8  16   LDA #$0C
07:AFB7   8  16   STA $0002,X
07:AFBA   8  16   STA $0003,X       ; Nonzero submit flag after first clearing it.
07:AFBD   8  16   REP #$20
07:AFBF  16  16   LDA $05
07:AFC1  16  16   STA $0005,X
07:AFC4  16  16   LDA $08
07:AFC6  16  16   STA $0008,X       ; No vertical bias.
07:AFC9  16  16   SEP #$30
07:AFCB   8   8   STZ $3C
07:AFCD   8   8   LDA #$03
07:AFCF   8   8   JSL $08C690
07:AFD3   8   8   LDA #$02
07:AFD5   8   8   STA $03
07:AFD7   8   8   RTS
```

### 07:AFD8

Consult the applied light for cancellation.

```asm
; Source    M   X   Instruction       Interpretation
07:AFD8   8   8   SEP #$20
07:AFDA   8   8   REP #$10
07:AFDC   8  16   JSR $B3C2
07:AFDF   8  16   BCC $07:AFE8
07:AFE1   8  16   LDA #$0A
07:AFE3   8  16   STA $02           ; Visit 151 selects retraction with both links still active.
07:AFE5   8  16   STZ $03
07:AFE7   8  16   RTS
```

### 07:AFE8

Clear only the parent palette mask on odd bright visits.

```asm
; Source    M   X   Instruction       Interpretation
07:AFE8   8  16   LDA $09CC
07:AFEB   8  16   AND #$01
07:AFED   8  16   BEQ $07:AFF3
07:AFEF   8  16   LDA #$0E
07:AFF1   8  16   TRB $11           ; Visits 143, 145, 147 and 149 in the cycle control.
```

### 07:B1CD

Drop the second reservation on entry to retraction.

```asm
; Source    M   X   Instruction       Interpretation
07:B1CD   8   8   REP #$30
07:B1CF  16  16   LDX $35
07:B1D1  16  16   BEQ $07:B1DB
07:B1D3  16  16   STZ $0000,X       ; Clear the charge active and mode bytes.
07:B1D6  16  16   STZ $0002,X
07:B1D9  16  16   STZ $35           ; The stem address remains intact.
07:B1DB  16  16   SEP #$30
07:B1DD   8   8   LDA #$04
07:B1DF   8   8   JSL $08C690
07:B1E3   8   8   LDA #$02
07:B1E5   8   8   STA $03
07:B1E7   8   8   RTS
```

### 07:B1FD

Advance toward the base and copy the new height.

```asm
; Source    M   X   Instruction       Interpretation
07:B1FD   8   8   REP #$20
07:B1FF  16   8   LDA $08
07:B201  16   8   CMP $37
07:B203  16   8   SEP #$20
07:B205   8   8   BCS $07:B20F      ; A separate visit detects the restored height.
07:B207   8   8   JSL $00DA02
07:B20B   8   8   JSR $B357         ; Visits 223 through 286.
07:B20E   8   8   RTS
```

### 07:B225

Alternate route after lethal damage.

```asm
; Source    M   X   Instruction       Interpretation
07:B225   8   8   SEP #$20
07:B227   8   8   REP #$10
07:B229   8  16   LDX $33
07:B22B   8  16   LDA #$1D
07:B22D   8  16   STA $000B,X       ; Command $1D goes to an already active stem.
07:B230   8  16   REP #$20
07:B232  16  16   LDX $35
07:B234  16  16   BEQ $07:B23C
07:B236  16  16   STZ $0000,X
07:B239  16  16   STZ $0002,X       ; Clear both nested charge bytes.
07:B23C  16  16   LDA #$0004
07:B23F  16  16   STA $3B
07:B241  16  16   LDA #$0002
07:B244  16  16   STA $02
07:B246  16  16   RTL
```

### 07:B357

Propagate integer coordinates to two different anchors.

```asm
; Source    M   X   Instruction       Interpretation
07:B357   8   8   PHP
07:B358   8   8   REP #$31          ; Widen both registers and clear carry. Rise and lowering enter with byte widths.
07:B35A  16  16   LDX $33
07:B35C  16  16   LDA $08
07:B35E  16  16   ADC #$0020
07:B361  16  16   STA $0008,X       ; Write stem Y + 32 relative to the body.
07:B364  16  16   LDA $05
07:B366  16  16   STA $0005,X       ; Write the same integer X.
07:B369  16  16   LDX $35
07:B36B  16  16   BEQ $07:B377      ; A zero second link skips the other pair.
07:B36D  16  16   LDA $05
07:B36F  16  16   STA $0005,X
07:B372  16  16   LDA $08
07:B374  16  16   STA $0008,X       ; Charge follows at body height.
07:B377  16  16   PLP
```

### 03:EAC3

Consume a fresh subtype and resolve the sheet, attributes, list and selector.

```asm
; Source    M   X   Instruction       Interpretation
03:EAC3   8   8   LDA $01
03:EAC5   8   8   BNE $03:EB03      ; Mode one skips descriptor initialization.
03:EAC7   8   8   INC $01
03:EAC9   8   8   LDA $0B
03:EACB   8   8   STZ $0B           ; Clear the request byte before resolving it.
03:EACD   8   8   ASL A
03:EACE   8   8   ASL A
03:EACF   8   8   TAY
03:EAD0   8   8   LDA $E7EF,Y       ; DBR $06. Y = 36 or 40 selects key $15.
03:EAD3   8   8   TAX
03:EAD4   8   8   LDA #$02
03:EAD6   8   8   STA $7F82FE
03:EADA   8   8   LDA $7F8200,X     ; Independent late sample of the low index.
03:EADE   8   8   STA $18
03:EAE0   8   8   LDA $11
03:EAE2   8   8   BIT #$0E
03:EAE4   8   8   BNE $03:EAF2      ; The masked parent flags do not take this branch. A forced bit two does.
03:EAE6   8   8   AND #$70          ; Keep only bits four through six.
03:EAE8   8   8   STA $11
03:EAEA   8   8   LDA $7F8300,X     ; Only the low nibble is merged here.
03:EAEE   8   8   AND #$0F
03:EAF0   8   8   TSB $11
03:EAF2   8   8   LDA $E7F2,Y       ; Four for the stem and zero for the charge.
03:EAF5   8   8   STA $12
03:EAF7   8   8   LDA $E7F0,Y
03:EAFA   8   8   STA $16
03:EAFC   8   8   LDA $E7F1,Y       ; Selector $1B or $1C on the same sheet.
03:EAFF   8   8   JML $08C690       ; First visit selects the pose without list submission.
```

### 03:EB03

Dispatch after setup.

```asm
; Source    M   X   Instruction       Interpretation
03:EB03   8   8   LDX $02
03:EB05   8   8   JMP ($EB08,X)     ; Both links now use offset $0C.
```

### 03:EB98

Change the established selection only when commanded.

```asm
; Source    M   X   Instruction       Interpretation
03:EB98   8   8   LDA $0B
03:EB9A   8   8   BEQ $03:EBA6
03:EB9C   8   8   AND #$7F
03:EB9E   8   8   JSL $08C690       ; At 155 use $1D directly on sheet $15. No subtype lookup.
03:EBA2   8   8   STZ $0B           ; Consume once.
03:EBA4   8   8   BRA $03:EBAA
```

### 03:EBA6

Advance before testing the display byte.

```asm
; Source    M   X   Instruction       Interpretation
03:EBA6   8   8   JSL $08C673
03:EBAA   8   8   LDA $03
03:EBAC   8   8   BNE $03:EBAF      ; Forcing zero suppresses submission without changing the lower dispatch byte.
03:EBAE   8   8   RTL
```

### 03:EBAF

Test this object against its own display window.

```asm
; Source    M   X   Instruction       Interpretation
03:EBAF   8   8   JML $00D859       ; Same test as the parent.
```

### 08:C690

Resolve the shared sheet pointer.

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
08:C6A1  16  16   ADC $000C
08:C6A4  16  16   TAX
08:C6A5  16  16   LDA $2FA000,X     ; Index 63 for sheet $15.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Read the bank of $2F:B01C.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB
```

### 00:D859

Reject individual anchors outside the inner display window.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Accepted relative X from −32 through 287.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Accepted relative Y from −16 through 239.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Clear only this object’s draw marker.
00:D87D   8   8   RTL
```

### 00:D87E

Mark the slot before checking the requested list.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Can still be $81 when the list is full.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Zero, two and four select the three counters.
```

### 00:D8B0

Submit the charge if there is space.

```asm
; Source    M   X   Instruction       Interpretation
00:D8B0   8   8   LDA $00E9
00:D8B3   8   8   CMP #$20
00:D8B5   8   8   BCS $00:D8C4      ; Do not write a 33rd word.
00:D8B7   8   8   ASL A
00:D8B8   8   8   TAX
00:D8B9   8   8   REP #$20
00:D8BB  16   8   TDC
00:D8BC  16   8   STA $0740,X       ; Store this slot address.
00:D8BF  16   8   SEP #$20
00:D8C1   8   8   INC $00E9
00:D8C4   8   8   RTL
```

### 00:D8C5

Submit the body if there is space.

```asm
; Source    M   X   Instruction       Interpretation
00:D8C5   8   8   LDA $00EA
00:D8C8   8   8   CMP #$20
00:D8CA   8   8   BCS $00:D8D9      ; Do not write a 33rd word.
00:D8CC   8   8   ASL A
00:D8CD   8   8   TAX
00:D8CE   8   8   REP #$20
00:D8D0  16   8   TDC
00:D8D1  16   8   STA $0780,X       ; Store this slot address.
00:D8D4  16   8   SEP #$20
00:D8D6   8   8   INC $00EA
00:D8D9   8   8   RTL
```

### 00:D8DA

Submit the stem if there is space.

```asm
; Source    M   X   Instruction       Interpretation
00:D8DA   8   8   LDA $00EB
00:D8DD   8   8   CMP #$20
00:D8DF   8   8   BCS $00:D8EE      ; Do not write a 33rd word.
00:D8E1   8   8   ASL A
00:D8E2   8   8   TAX
00:D8E3   8   8   REP #$20
00:D8E5  16   8   TDC
00:D8E6  16   8   STA $07C0,X       ; Store this slot address.
00:D8E9  16   8   SEP #$20
00:D8EB   8   8   INC $00EB
00:D8EE   8   8   RTL
```

## Sources

- `docs/parity/native-sole-solar/README.md`
- `docs/parity/native-placements/x2.md`
- `docs/parity/native-code/x2/x2-actor-sole-solar.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `XSharp.Enemies.X2/Enemies/Functional/SoleSolar.cs`
- `tools/parity/test_x2_solar_stem.py`
- `tools/parity/test_x2_solar_slots.py`
- `tools/parity/test_x2_solar_descent.py`

## Open questions

- Stage 02 callbacks for sets 0, 1 and 5 are independent from the actor runs. These tests sample resource keys and transfer metadata with no comparison of displayed graphics. Every real column uses the published key pair for its chosen set. The trip through the changing set selectors remains separate.
- At event 86 the earlier ID $21 also takes a small slot on visit zero. This shifts the stem to $1838. At the six other crossings the first link points to $1818. Initialization is visit zero. The stem reserves on one and first submits on two.
- At event 11 a stationary target above and right keeps the open body high. Switching light to two on visit 151 cancels charging. The charge still submits on 151 and is gone on 152. Returning light to zero on 250 permits another rise on 304 with the same stem. Each of the 64 rise and 64 lowering visits copies integer coordinates.
- Visibility tests use a cleared list for each lane. With 32 earlier submissions the stem still sets +$0E while the pointer write is skipped. The list checks establish eligibility and slot identity only. No pixel output or final layer order is inferred.
- A second branch starts with a charged buster at visit 143. At 155 the active stem changes its selector to $1D, bypassing the first-visit descriptor lookup. It still has sheet $15 and lane four when it follows the body down on 157.
